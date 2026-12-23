using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx;
using SPTushonka.Reflection.Il2Cpp;
using BepInEx.Unity.IL2CPP;
using BepInEx.Configuration;
using BepInEx.Logging;
using ConfigurationManager;
using HarmonyLib;
using UnityEngine;
using StockCM = ConfigurationManager.ConfigurationManager;

namespace BetterBepInExRU
{
    /// <summary>
    /// Replaces the window of the F12 menu (BepInEx Configuration Manager, as SPT ships it) with
    /// a larger one: a sidebar of mods, search across every setting, changed-from-default markers,
    /// undo, and a keybind page that shows collisions.
    ///
    /// The stock plugin keeps running underneath. Its hotkey still opens the menu, its cursor
    /// handling still applies, and its setting list (with every mod's attributes already read) is
    /// what this window shows. Only its OnGUI is skipped. Turning "Use the new menu" off brings the
    /// stock window back at once.
    /// </summary>
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    [BepInDependency(StockCM.GUID)]
    public class BetterBepInExRUPlugin : BasePlugin
    {
        /// <summary>Set when the plugin could not start: its runner then does nothing.</summary>
        internal static bool Disabled;

        public const string PluginGuid = "com.mybutthasarash.BetterBepInExRU";
        public const string PluginName = "BetterBepInExRU";
        public const string PluginTranslator = "zzzNIKOzzz";

        /// <summary>Must match the csproj's Version. Two places, and they have to agree.</summary>
        public const string PluginVersion = "2.0.0";

        private const string GameFontHint = "Bender";

        internal static ManualLogSource Logger;
        internal static BetterBepInExRUPlugin Instance;

        internal ConfigEntry<bool> UseNewMenu;
        internal ConfigEntry<bool> HoldPlayer;
        internal ConfigEntry<bool> DimBackground;
        internal ConfigEntry<bool> ClickOffToPlay;
        internal ConfigEntry<float> BackgroundOpacity;
        internal ConfigEntry<bool> ShowDescriptions;
        internal ConfigEntry<bool> ShowHidden;
        internal ConfigEntry<float> MenuScale;
        internal ConfigEntry<bool> ScaleWithScreen;
        internal ConfigEntry<MenuFont> FontChoice;
        internal ConfigEntry<bool> ResetWindow;
        internal ConfigEntry<string> WindowRect;
        internal ConfigEntry<string> Favorites;
        internal ConfigEntry<string> LastPage;
        internal ConfigEntry<MenuTheme> Theme;
        internal ConfigEntry<Color> AccentColor;
        internal ConfigEntry<Color> HeaderColor;
        internal ConfigEntry<float> TextSize;
        internal ConfigEntry<bool> CompactRows;
        internal ConfigEntry<ModSort> SortMods;
        internal ConfigEntry<string> RecentMods;
        internal ConfigEntry<bool> IgnoreF13;

        private StockManager _stock;
        private SettingsModel _model;
        private MenuWindow _menu;
        private MenuHost _host;
        private readonly InputBlocker _blocker = new InputBlocker();
        private Harmony _harmony;
        private bool _ready;
        private bool _open;

        /// <summary>The <see cref="StockManager.Signature"/> the model was last built at; -1 before the first build.</summary>
        private long _builtSignature = -1;
        private Font _font;
        private bool _fontLoaded;
        private readonly Dictionary<MenuFont, Font> _osFonts = new Dictionary<MenuFont, Font>();

        /// <summary>True when this menu is drawing in place of the stock window.</summary>
        internal static bool Active => Instance != null && Instance._ready && Instance.UseNewMenu.Value;

        private static ConfigDescription LDesc(string sectionKey, string nameKey, string descKey,
    AcceptableValueBase range = null, params object[] extraTags)
        {
            var tags = new List<object>
    {
        new ConfigurationManagerAttributes
        {
            DispName = Localization.T(nameKey),
            Category = Localization.T(sectionKey),
        }
    };
            if (extraTags != null)
            {
                tags.AddRange(extraTags);
            }
            return new ConfigDescription(Localization.T(descKey), range, tags.ToArray());
        }

        public override void Load()
        {
            Disabled = false;
            Logger = Log;
            Localization.DetectLanguage();

            // BepInEx 6's config system has no Unity types (BepInEx 5's did), so ConfigEntry<Color>
            // throws at Bind. Same text form as BepInEx 5: RRGGBBAA hex.
            if (!TomlTypeConverter.CanConvert(typeof(Color)))
            {
                TomlTypeConverter.AddConverter(typeof(Color), new TypeConverter
                {
                    ConvertToString = (value, type) => ColorUtility.ToHtmlStringRGBA((Color)value),
                    ConvertToObject = (text, type) =>
                        ColorUtility.TryParseHtmlString("#" + text.Trim().TrimStart('#'), out Color color) ? color : UMath.ColorWhite,
                });
            }

            // IL2CPP: BasePlugin is not a MonoBehaviour, so Unity callbacks run on an injected component.
            Il2CppInjection.RegisterAll(typeof(BetterBepInExRUPlugin).Assembly, Log);
            Instance = this;
            AddComponent<BetterBepInExRUPluginRunner>();
            Instance = this;

            UseNewMenu = Config.Bind("General", "Use the new menu", true,
    LDesc("Cfg_Section_General", "Cfg_UseNewMenu_Name", "Cfg_UseNewMenu_Desc"));
            HoldPlayer = Config.Bind("General", "Hold the player still while open", true,
                LDesc("Cfg_Section_General", "Cfg_HoldPlayer_Name", "Cfg_HoldPlayer_Desc"));
            ClickOffToPlay = Config.Bind("General", "Click outside to keep playing", true,
                LDesc("Cfg_Section_General", "Cfg_ClickOffToPlay_Name", "Cfg_ClickOffToPlay_Desc"));
            BackgroundOpacity = Config.Bind("Look", "Opacity in the background", 0.45f,
                LDesc("Cfg_Section_Look", "Cfg_BackgroundOpacity_Name", "Cfg_BackgroundOpacity_Desc",
                    new AcceptableValueRange<float>(0.1f, 1f)));
            DimBackground = Config.Bind("General", "Dim the game behind the menu", true,
                LDesc("Cfg_Section_General", "Cfg_DimBackground_Name", "Cfg_DimBackground_Desc"));
            IgnoreF13 = Config.Bind("General", "Ignore F13 when binding keys", true,
                LDesc("Cfg_Section_General", "Cfg_IgnoreF13_Name", "Cfg_IgnoreF13_Desc"));
            ShowDescriptions = Config.Bind("General", "Show descriptions under settings", true,
                LDesc("Cfg_Section_General", "Cfg_ShowDescriptions_Name", "Cfg_ShowDescriptions_Desc"));
            ShowHidden = Config.Bind("General", "Show hidden and advanced", false,
                LDesc("Cfg_Section_General", "Cfg_ShowHidden_Name", "Cfg_ShowHidden_Desc"));

            Theme = Config.Bind("Look", "Theme", MenuTheme.Dark,
                LDesc("Cfg_Section_Look", "Cfg_Theme_Name", "Cfg_Theme_Desc"));
            AccentColor = Config.Bind("Look", "Accent color", new Color { r = 0.839f, g = 0.718f, b = 0.431f, a = 1f },
                LDesc("Cfg_Section_Look", "Cfg_AccentColor_Name", "Cfg_AccentColor_Desc"));
            HeaderColor = Config.Bind("Look", "Category header color", new Color { r = 0.663f, g = 0.706f, b = 0.91f, a = 1f },
                LDesc("Cfg_Section_Look", "Cfg_HeaderColor_Name", "Cfg_HeaderColor_Desc"));
            TextSize = Config.Bind("Look", "Text size", 1f,
                LDesc("Cfg_Section_Look", "Cfg_TextSize_Name", "Cfg_TextSize_Desc",
                    new AcceptableValueRange<float>(0.8f, 1.5f)));
            CompactRows = Config.Bind("Look", "Compact rows", false,
                LDesc("Cfg_Section_Look", "Cfg_CompactRows_Name", "Cfg_CompactRows_Desc"));
            SortMods = Config.Bind("Mods list", "Sort mods by", ModSort.Name,
                LDesc("Cfg_Section_ModsList", "Cfg_SortMods_Name", "Cfg_SortMods_Desc"));
            MenuScale = Config.Bind("Look", "Menu scale", 1f,
                LDesc("Cfg_Section_Look", "Cfg_MenuScale_Name", "Cfg_MenuScale_Desc",
                    new AcceptableValueRange<float>(0.6f, 2f)));
            ScaleWithScreen = Config.Bind("Look", "Scale with screen resolution", true,
                LDesc("Cfg_Section_Look", "Cfg_ScaleWithScreen_Name", "Cfg_ScaleWithScreen_Desc"));
            FontChoice = Config.Bind("Look", "Font", MenuFont.Default,
                new ConfigDescription(Localization.T("Cfg_Font_Desc", PluginGuid), null,
                    new ConfigurationManagerAttributes
                    {
                        DispName = Localization.T("Cfg_Font_Name"),
                        Category = Localization.T("Cfg_Section_Look"),
                    }));
            CarryOverGameFont();
            ResetWindow = Config.Bind("Look", "Reset window position", false,
                LDesc("Cfg_Section_Look", "Cfg_ResetWindow_Name", "Cfg_ResetWindow_Desc"));
            ResetWindow.SettingChanged += (_, __) =>
                {
                    if (ResetWindow.Value)
                    {
                    ResetWindow.Value = false;
                    _menu?.ResetWindow();
                    }
                };
            FontChoice.SettingChanged += (_, __) => _fontLoaded = false;
            UseNewMenu.SettingChanged += (_, __) =>
                {
                    if (!UseNewMenu.Value && _ready)
                    {
                        _stock.Instance.BuildSettingList();
                    }
                };

            WindowRect = Config.Bind("Window", "Position", string.Empty,
                LDesc("Cfg_Section_Window", "Cfg_WindowRect_Name", "Cfg_WindowRect_Desc", null, "Hidden"));
            Favorites = Config.Bind("Window", "Favorites", string.Empty,
                LDesc("Cfg_Section_Window", "Cfg_Favorites_Name", "Cfg_Favorites_Desc", null, "Hidden"));
            LastPage = Config.Bind("Window", "Last page", string.Empty,
                LDesc("Cfg_Section_Window", "Cfg_LastPage_Name", "Cfg_LastPage_Desc", null, "Hidden"));
            RecentMods = Config.Bind("Window", "Recent mods", string.Empty,
                LDesc("Cfg_Section_Window", "Cfg_RecentMods_Name", "Cfg_RecentMods_Desc", null, "Hidden"));

            _stock = new StockManager();
            if (!_stock.Resolve(Logger))
            {
                return;
            }
            _blocker.Resolve(Logger);

            _model = new SettingsModel(_stock);
            // The menu's own state: set by its title bar and window, never listed (not even with
            // Show advanced), since their raw values mean nothing to a player.
            _model.Unlisted.UnionWith(new ConfigEntryBase[] { ShowHidden, WindowRect, Favorites, LastPage, RecentMods });
            _menu = new MenuWindow(this, _stock, _model);

            _harmony = new Harmony(PluginGuid);
            try
            {
                new SkipStockWindowPatch(AccessTools.Method(typeof(StockCM), "OnGUI")).Enable();
                new InsteadOfStockBuildPatch(AccessTools.Method(typeof(StockCM), nameof(StockCM.BuildSettingList))).Enable();
            }
            catch (Exception e)
            {
                _harmony.UnpatchSelf();
                Logger.LogError("Не удалось внести изменения в стандартный Configuration Manager, поэтому исходное меню оставлено без изменений: " + e);
                return;
            }
            InputBlocker.PatchEscape(_harmony, Logger);

            _host = AddComponent<MenuHost>();
            _host.Menu = _menu;
            _host.enabled = false;

            _ready = true;
            _ready = true;
            Logger.LogInfo(PluginName + " " + PluginVersion + " загружен"
                           + (_blocker.Available ? "." : ", не удерживая игрока в рейде на месте."));
            Logger.LogInfo("Русский перевод от " + PluginTranslator + ".");
        }

        /// <summary>
        /// Every plugin's Awake has run by now (the chainloader loads them all before the first
        /// frame), so their settings are bound. Indexing them here, behind the game's loading
        /// screen, is what makes the first F12 press instant.
        /// </summary>
        internal void PluginStart()
        {
            if (!_ready)
            {
                return;
            }
            if (UseNewMenu.Value)
            {
                RemoveOtherWindowPatches();
            }
            RebuildModel();
        }

        /// <summary>
        /// Other mods that restyle the stock window (acidphantasm's scale and resize add-on is the
        /// common one) patch its OnGUI. Their prefixes and postfixes still run when the original is
        /// skipped, and would draw a resize grip and eat clicks where the stock window would have
        /// been. This menu replaces that window, so those patches are taken off. Turning the new
        /// menu off later does not put them back until the game restarts.
        /// </summary>
        private void RemoveOtherWindowPatches()
        {
            foreach (string name in new[] { "OnGUI", "SettingsWindow" })
            {
                MethodInfo method = AccessTools.Method(typeof(StockCM), name);
                Patches info = method == null ? null : Harmony.GetPatchInfo(method);
                if (info == null)
                {
                    continue;
                }
                IEnumerable<Patch> all = info.Prefixes.Concat(info.Postfixes).Concat(info.Transpilers).Concat(info.Finalizers);
                foreach (Patch patch in all.Where(p => p.owner != PluginGuid).ToList())
                {
                    _harmony.Unpatch(method, patch.PatchMethod);
                    Logger.LogInfo("Took " + patch.PatchMethod.DeclaringType?.FullName + "." + patch.PatchMethod.Name
                                   + " (" + patch.owner + ") off the stock window's " + name
                                   + "; this menu replaces that window. Restart with the new menu off to get it back.");
                }
            }
        }

        private static bool SkipStockWindow() => !Active;

        /// <summary>
        /// The stock plugin rebuilds its whole list on every open: a FindObjectsOfType scan, a
        /// wrapper per setting, and a DLL read per mod. While this menu is on that list is never
        /// shown, so the work is skipped. A mod that calls BuildSettingList because it added
        /// settings still gets them shown: the signature check sees the new count.
        /// </summary>
        private static bool InsteadOfStockBuild()
        {
            if (!Active)
            {
                return true;
            }
            Instance.RebuildIfChanged();
            return false;
        }

        private void RebuildIfChanged()
        {
            if (_stock.Signature() != _builtSignature)
            {
                RebuildModel();
            }
        }

        private void RebuildModel()
        {
            System.Diagnostics.Stopwatch watch = System.Diagnostics.Stopwatch.StartNew();
            long signature = _stock.Signature();
            List<PluginInfo> withoutSettings = new List<PluginInfo>();
            List<SettingEntryBase> settings = _stock.CollectSettings(Logger, withoutSettings);
            // The stock menu hides its own settings, F12 included. Show its hotkey on this page,
            // where someone looking for how to change F12 will look.
            List<SettingEntryBase> extra = new List<SettingEntryBase>();
            if (_stock.Hotkey != null)
            {
                extra.Add(_stock.Wrap(_stock.Hotkey, IL2CPPChainloader.Instance.Plugins[PluginGuid]));
            }
            _model.Build(settings, extra, withoutSettings);
            _builtSignature = signature;
            _menu.OnModelRebuilt();
            Logger.LogInfo("Indexed " + _model.AllRows.Count + " settings from " + _model.Pages.Count
                           + " mods in " + watch.ElapsedMilliseconds + " ms.");
        }

        internal void PluginUpdate()
        {
            if (!_ready)
            {
                return;
            }

            bool open = UseNewMenu.Value && _stock.DisplayingWindow;
            if (open && !_open)
            {
                // Normally already done by the BuildSettingList prefix when the stock plugin
                // opened; this covers switching over from the stock window while it is open.
                RebuildIfChanged();
                _menu.OnOpen();
                _host.enabled = true;
            }
            else if (!open && _open)
            {
                _host.enabled = false;
                _menu.OnClose();
                _blocker.Release();
                _blocker.ReleaseClicks();
            }
            _open = open;

            if (!open)
            {
                return;
            }
            if (HoldPlayer.Value && !_menu.Passive)
            {
                _blocker.Hold();
            }
            else
            {
                _blocker.Release();
            }
            // Esc belongs to the menu while it is up, faded or not; see InputBlocker.SwallowEscape.
            InputBlocker.SwallowEscape(0.1f);
            if (_menu.Passive && _menu.PointerOver)
            {
                // Faded, with the pointer on it: a click here is for the menu, not the trigger.
                _blocker.HoldClicks();
            }
            else
            {
                _blocker.ReleaseClicks();
            }
            _menu.Update();
        }

        internal float EffectiveScale()
        {
            return Core.ScreenScale.Effective(Screen.width, Screen.height, MenuScale.Value, ScaleWithScreen.Value);
        }

        /// <summary>
        /// The chosen font, or null for IMGUI's default. Looked up once per choice: called every event.
        /// </summary>
        internal Font MenuFontAsset()
        {
            if (!_fontLoaded)
            {
                _fontLoaded = true;
                MenuFont choice = FontChoice.Value;
                _font = choice == MenuFont.Default ? null : choice == MenuFont.Game ? FindGameFont() : OsFont(choice);
            }
            return _font;
        }

        /// <summary>
        /// EFT's UI font, if the game has a dynamic Font asset by that name loaded. Most of EFT's
        /// text is TextMeshPro, which IMGUI cannot use, so this may find nothing.
        /// </summary>
        private Font FindGameFont()
        {
            Font font = Resources.FindObjectsOfTypeAll<Font>()
                .FirstOrDefault(f => f != null && f.dynamic && f.name.IndexOf(GameFontHint, StringComparison.OrdinalIgnoreCase) >= 0);
            Logger.LogInfo(font == null
                ? "No dynamic font named like '" + GameFontHint + "' is loaded; using the default font."
                : "Using the game font '" + font.name + "'.");
            return font;
        }

        /// <summary>
        /// A font installed with Windows, made once and kept: EFT unloads unused assets on scene
        /// changes, which would take it out from under the skin.
        /// </summary>
        private Font OsFont(MenuFont choice)
        {
            if (_osFonts.TryGetValue(choice, out Font cached) && cached != null)
            {
                return cached;
            }
            string family = OsFamily(choice);
            Font font = null;
            try
            {
                if (Font.GetOSInstalledFontNames().Any(n => string.Equals(n, family, StringComparison.OrdinalIgnoreCase)))
                {
                    font = Font.CreateDynamicFontFromOSFont(family, 16);
                    font.hideFlags = HideFlags.HideAndDontSave;
                }
            }
            catch (Exception ex)
            {
                Logger.LogWarning("Could not load the font '" + family + "': " + ex.Message);
            }
            Logger.LogInfo(font == null ? "The font '" + family + "' is not installed; using the default font." : "Using the font '" + family + "'.");
            _osFonts[choice] = font;
            return font;
        }

        private static string OsFamily(MenuFont choice)
        {
            switch (choice)
            {
                case MenuFont.SegoeUI:
                    return "Segoe UI";
                case MenuFont.Bahnschrift:
                    return "Bahnschrift";
                case MenuFont.Verdana:
                    return "Verdana";
                case MenuFont.Tahoma:
                    return "Tahoma";
                case MenuFont.Calibri:
                    return "Calibri";
                case MenuFont.Consolas:
                    return "Consolas";
                default:
                    return "Arial";
            }
        }

        /// <summary>
        /// "Use the game font" was a switch before the font list. Carries an on over to Tarkov and
        /// drops the old line from the .cfg, which BepInEx otherwise keeps writing back.
        /// </summary>
        private void CarryOverGameFont()
        {
            try
            {
                PropertyInfo orphansProperty = AccessTools.Property(typeof(ConfigFile), "OrphanedEntries");
                if (!(orphansProperty?.GetValue(Config, null) is Dictionary<ConfigDefinition, string> orphans))
                {
                    return;
                }
                ConfigDefinition old = new ConfigDefinition("Look", "Use the game font");
                if (!orphans.TryGetValue(old, out string value))
                {
                    return;
                }
                orphans.Remove(old);
                if (string.Equals(value?.Trim(), "true", StringComparison.OrdinalIgnoreCase) && FontChoice.Value == MenuFont.Default)
                {
                    FontChoice.Value = MenuFont.Game;
                }
                Config.Save();
            }
            catch (Exception ex)
            {
                Logger.LogWarning("Could not carry over the old game font setting: " + ex.Message);
            }
        }

        internal void PluginOnDestroy()
        {
            _blocker.Release();
        }

        /// <summary>SPT 5: ModulePatch, one instance per target; forwards to the method that always did this.</summary>
        private sealed class SkipStockWindowPatch : BetterBepInExRUTargetPatch
        {
            internal SkipStockWindowPatch(System.Reflection.MethodBase target) : base(target)
            {
            }

            [HarmonyLib.HarmonyPriority(Priority.First)]
            [SPTushonka.Reflection.Patching.PatchPrefix]
            private static bool Prefix() => SkipStockWindow();
        }

        /// <summary>SPT 5: ModulePatch, one instance per target; forwards to the method that always did this.</summary>
        private sealed class InsteadOfStockBuildPatch : BetterBepInExRUTargetPatch
        {
            internal InsteadOfStockBuildPatch(System.Reflection.MethodBase target) : base(target)
            {
            }

            [SPTushonka.Reflection.Patching.PatchPrefix]
            private static bool Prefix() => InsteadOfStockBuild();
        }
    }

    /// <summary>Runs the plugin's Unity callbacks (BasePlugin itself is not a MonoBehaviour on IL2CPP).</summary>
    public class BetterBepInExRUPluginRunner : UnityEngine.MonoBehaviour
    {
        public BetterBepInExRUPluginRunner(System.IntPtr pointer) : base(pointer) { }

        private void Update()
        {
            if (BetterBepInExRUPlugin.Disabled || BetterBepInExRUPlugin.Instance == null) return;
            BetterBepInExRUPlugin.Instance.PluginUpdate();
        }

        private void OnDestroy()
        {
            if (BetterBepInExRUPlugin.Disabled || BetterBepInExRUPlugin.Instance == null) return;
            BetterBepInExRUPlugin.Instance.PluginOnDestroy();
        }

        private void Start()
        {
            if (BetterBepInExRUPlugin.Disabled || BetterBepInExRUPlugin.Instance == null) return;
            BetterBepInExRUPlugin.Instance.PluginStart();
        }
    }
}
