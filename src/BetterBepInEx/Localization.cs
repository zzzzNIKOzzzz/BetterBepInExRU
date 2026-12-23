using System;
using System.Collections.Generic;
using UnityEngine;

namespace BetterBepInExRU
{
    /// <summary>
    /// Локализация BetterBepInExRU от zzzNIKOzzz (ветка spt-5.0, версия 2.0.0).
    /// Строки извлечены из: BetterBepInExPlugin.cs, MenuWindow.cs, MenuWindow.Fields.cs.
    ///
    /// Для строк с {0}/{1} соответствующие места в коде нужно заменить на string.Format:
    ///   MenuWindow.cs:         SetStatus("Undid " + label + ".");
    ///                        → SetStatus(string.Format(Localization.T("Status_Undid"), label));
    ///   MenuWindow.cs:         UndoTip/RedoTip ("Undo " + label + "  (Ctrl+Z)")
    ///   MenuWindow.cs:         SearchSummary (Plural + "... settings in ... mods")
    ///   MenuWindow.cs:         CountedLabel("MODS  ", ...) и т.п. — передавать
    ///                          Localization.T("Sidebar_Mods") как prefix
    ///   MenuWindow.Fields.cs:  SetStatus("Kept " + ...), SetStatus(... + " is now " + ...),
    ///                          SetStatus("\"" + text + "\" is not a valid value for " + row.Name.text + ".")
    /// </summary>
    public static class Localization
    {
        private static string _currentLang = "En";

        private static readonly Dictionary<string, Dictionary<string, string>> _table =
            new Dictionary<string, Dictionary<string, string>>
            {
                ["En"] = new Dictionary<string, string>
                {
                    // ==================== ОБЩЕЕ ====================
                    ["UI_Title"] = "Mod Settings",
                    ["UI_SearchHint"] = "Search every setting   Ctrl+F",
                    ["UI_ModFilterHint"] = "Filter mods",
                    ["UI_CloseTooltip"] = "Close (F12)",
                    ["UI_ClearTooltip"] = "Clear",
                    ["UI_Undo"] = "Undo",
                    ["UI_Redo"] = "Redo",
                    ["UI_NothingToUndo"] = "Nothing to undo",
                    ["UI_NothingToRedo"] = "Nothing to redo",
                    ["UI_UndoTipFmt"] = "Undo {0}  (Ctrl+Z)",
                    ["UI_RedoTipFmt"] = "Redo {0}  (Ctrl+Y)",
                    ["UI_UndidFmt"] = "Undid {0}.",
                    ["UI_RedidFmt"] = "Redid {0}.",
                    ["UI_ShowAdvanced"] = "Show advanced",
                    ["UI_ShowAdvancedTooltip"] = "List the settings, and the mods, that their authors mark as advanced or hide from the menu. They are tagged where they appear. Search always finds them.",

                    // ==================== БОКОВАЯ ПАНЕЛЬ ====================
                    ["Sidebar_ChangedSettings"] = "Changed settings",
                    ["Sidebar_Keybinds"] = "Keybinds",
                    ["Sidebar_Favorites"] = "FAVORITES",
                    ["Sidebar_ModsPrefix"] = "MODS  ",           // + count
                    ["Sidebar_ChangedOnly"] = "Changed only",
                    ["Sidebar_All"] = "All",
                    ["Sidebar_HideHiddenModsPrefix"] = "Hide hidden mods  ",
                    ["Sidebar_ShowHiddenModsPrefix"] = "Show hidden mods  ",
                    ["Sidebar_NoModChanged"] = "No mod has a changed setting.",
                    ["Sidebar_NoModMatch"] = "No mod matches.",
                    ["Sidebar_OtherAuthor"] = "OTHER",

                    // ==================== СТАТУС-БАР ====================
                    ["Status_ModsPrefix"] = "mods  ",            // + count
                    ["Status_SettingsPrefix"] = "settings  ",    // + count
                    ["Status_ChangedPrefix"] = "changed  ",      // + count

                    // ==================== ПОИСК ====================
                    ["Search_NoMatches"] = "No setting matches.",
                    ["Search_SummaryFmt"] = "{0} {1} in {2} {3}",
                    ["Search_SettingOne"] = "setting",
                    ["Search_SettingMany"] = "settings",
                    ["Search_ModOne"] = "mod",
                    ["Search_ModMany"] = "mods",
                    ["Reset_DoneFmt"] = "Reset {0} {1}. Ctrl+Z undoes it.",

                    // ==================== КЛАВИШИ ====================
                    ["Key_NotBound"] = "Not bound",
                    ["Key_PressKey"] = "Press a key or combination...   Esc cancels",
                    ["Key_ClickToBind"] = "Click, then press the key or combination to bind",
                    ["Key_Unbind"] = "Unbind",
                    ["Key_KeptFmt"] = "Kept {0}.",
                    ["Key_NowFmt"] = "{0} is now {1}.",
                    ["Key_NotAcceptedFmt"] = "{0} is not one of the keys {1} accepts.",

                    // Названия клавиш (возвращает KeyName)
                    ["KeyName_Ctrl"] = "Ctrl",
                    ["KeyName_Shift"] = "Shift",
                    ["KeyName_Alt"] = "Alt",
                    ["KeyName_AltGr"] = "AltGr",
                    ["KeyName_Win"] = "Win",
                    ["KeyName_Enter"] = "Enter",
                    ["KeyName_Esc"] = "Esc",
                    ["KeyName_BackQuote"] = "`",
                    ["KeyName_LeftMouse"] = "Left mouse",
                    ["KeyName_RightMouse"] = "Right mouse",
                    ["KeyName_MiddleMouse"] = "Middle mouse",
                    ["KeyName_Up"] = "Up",
                    ["KeyName_Down"] = "Down",
                    ["KeyName_Left"] = "Left",
                    ["KeyName_Right"] = "Right",
                    ["KeyName_NumFmt"] = "Num {0}",
                    ["KeyName_MouseFmt"] = "Mouse {0}",

                    // ==================== ЦВЕТА ====================
                    ["Color_SwatchOpenTooltip"] = "Click to change the color",
                    ["Color_SwatchCloseTooltip"] = "Click to close",
                    ["Color_Channel_R"] = "R",
                    ["Color_Channel_G"] = "G",
                    ["Color_Channel_B"] = "B",
                    ["Color_Channel_A"] = "A",

                    // ==================== СООБЩЕНИЯ ОБ ОШИБКАХ ====================
                    ["Error_InvalidValueFmt"] = "\"{0}\" is not a valid value for {1}.",

                    // ==================== НАСТРОЙКИ ПЛАГИНА ====================
                    // --- General ---
                    ["Cfg_UseNewMenu_Name"] = "Use the new menu",
                    ["Cfg_UseNewMenu_Desc"] = "Show this menu when F12 is pressed. Off brings back the stock menu straight away.",
                    ["Cfg_HoldPlayer_Name"] = "Hold the player still while open",
                    ["Cfg_HoldPlayer_Desc"] = "In raid, stop the player moving and the camera turning while the menu is open, the way the inventory does. The stock menu lets both through.",
                    ["Cfg_ClickOffToPlay_Name"] = "Click outside to keep playing",
                    ["Cfg_ClickOffToPlay_Desc"] = "Clicking outside the menu fades it and gives the game your mouse and keys back, so you can move around with it open. Click the menu to use it again; F12 still closes it. Off keeps the menu in front until you close it.",
                    ["Cfg_BackgroundOpacity_Name"] = "Opacity in the background",
                    ["Cfg_BackgroundOpacity_Desc"] = "How see-through the menu is after clicking outside it. 1 is solid.",
                    ["Cfg_DimBackground_Name"] = "Dim the game behind the menu",
                    ["Cfg_DimBackground_Desc"] = "Darken the screen behind the menu.",
                    ["Cfg_IgnoreF13_Name"] = "Ignore F13 when binding keys",
                    ["Cfg_IgnoreF13_Desc"] = "Leave F13 out when you set a keybind. Overlays and tools such as NVIDIA FrameView, Steam or Discord can send fake F13 presses, which got bound instead of the key you pressed. Turn off if your keyboard has a real F13 key you want to bind.",
                    ["Cfg_ShowDescriptions_Name"] = "Show descriptions under settings",
                    ["Cfg_ShowDescriptions_Desc"] = "Print each setting's description under its name. Off shows it when you hover the name instead.",
                    ["Cfg_ShowHidden_Name"] = "Show hidden and advanced",
                    ["Cfg_ShowHidden_Desc"] = "Show settings and mods that their authors hide or mark as advanced. Set by the Show advanced button in the menu's title bar. Search always finds advanced settings.",

                    // --- Look ---
                    ["Cfg_Theme_Name"] = "Theme",
                    ["Cfg_Theme_Desc"] = "The menu's colours. Black suits OLED screens; High contrast is easiest to read.",
                    ["Cfg_AccentColor_Name"] = "Accent color",
                    ["Cfg_AccentColor_Desc"] = "The colour of switches, sliders, badges and the selected mod. EFT's tan by default.",
                    ["Cfg_HeaderColor_Name"] = "Category header color",
                    ["Cfg_HeaderColor_Desc"] = "The colour of the headings that divide a mod's settings into categories, so you can tell at a glance which category you are in.",
                    ["Cfg_TextSize_Name"] = "Text size",
                    ["Cfg_TextSize_Desc"] = "Size of the text, on top of Menu scale: bigger text in the same window, or smaller.",
                    ["Cfg_CompactRows_Name"] = "Compact rows",
                    ["Cfg_CompactRows_Desc"] = "Less space around each setting, so more fit on screen.",
                    ["Cfg_MenuScale_Name"] = "Menu scale",
                    ["Cfg_MenuScale_Desc"] = "Size of the menu text and controls. 1 is the normal size for your screen.",
                    ["Cfg_ScaleWithScreen_Name"] = "Scale with screen resolution",
                    ["Cfg_ScaleWithScreen_Desc"] = "Size the menu for your resolution, so it reads the same at 1080p, 1440p, ultrawide and 4K. Off draws it at 1080p size on any screen.",
                    ["Cfg_Font_Name"] = "Font",
                    ["Cfg_Font_Desc"] = "The menu's font. Tarkov is EFT's own, if the game has it loaded; the others come with Windows. A font that can't be found falls back to Default. If the menu text disappears, set this back to Default in BepInEx\\config\\{0}.cfg.",
                    ["Cfg_ResetWindow_Name"] = "Reset window position",
                    ["Cfg_ResetWindow_Desc"] = "Put the menu back in the middle of the screen at its default size.",
                    ["Pages_Screenshot"] = "Screenshot",
                    ["Pages_ScreenshotTooltip"] = "Save an image of this mod's settings, with your changes marked, and copy it to the clipboard",

                    // --- Mods list ---
                    ["Cfg_SortMods_Name"] = "Sort mods by",
                    ["Cfg_SortMods_Desc"] = "The order of the mods list. Recently opened puts the mods you opened last at the top, the next time the menu opens. Author groups each author's mods under their name.",

                    // ==================== ПЕРЕЧИСЛЕНИЯ ====================
                    // MenuFont
                    ["Font_Default"] = "Default",
                    ["Font_Game"] = "Tarkov",
                    ["Font_SegoeUI"] = "Segoe UI",
                    ["Font_Bahnschrift"] = "Bahnschrift",
                    ["Font_Verdana"] = "Verdana",
                    ["Font_Tahoma"] = "Tahoma",
                    ["Font_Calibri"] = "Calibri",
                    ["Font_Consolas"] = "Consolas",
                    ["Font_Arial"] = "Arial",

                    // MenuTheme
                    ["Theme_Dark"] = "Dark",
                    ["Theme_Black"] = "Black",
                    ["Theme_HighContrast"] = "High contrast",
                    ["Theme_Light"] = "Light",
                    ["Theme_Grey"] = "Grey",
                    ["Theme_Tan"] = "Tan",

                    // ModSort
                    ["Sort_Name"] = "Name",
                    ["Sort_MostChanged"] = "Most changed",
                    ["Sort_MostSettings"] = "Most settings",
                    ["Sort_RecentlyOpened"] = "Recently opened",
                    ["Sort_Author"] = "Author",

                    // ==================== ОБЩИЕ ТЕРМИНЫ ====================
                    ["Common_Reset"] = "Reset",
                    ["Common_ResetToDefault"] = "Reset to default",
                    ["Common_Changed"] = "Changed",
                    ["Common_Advanced"] = "Advanced",
                    ["Common_Hidden"] = "Hidden",
                    ["Common_Yes"] = "Yes",
                    ["Common_No"] = "No",
                    ["Common_OK"] = "OK",
                    ["Common_Cancel"] = "Cancel",
                    ["Common_Apply"] = "Apply",
                    // ==================== РАЗДЕЛЫ КОНФИГА МОДА ====================
                    ["Cfg_Section_General"] = "General",
                    ["Cfg_Section_Look"] = "Look",
                    ["Cfg_Section_ModsList"] = "Mods list",
                    ["Cfg_Section_Window"] = "Window",

                    // Скрытые настройки окна
                    ["Cfg_WindowRect_Name"] = "Position",
                    ["Cfg_WindowRect_Desc"] = "Window position and size, as fractions of the screen.",
                    ["Cfg_Favorites_Name"] = "Favorites",
                    ["Cfg_Favorites_Desc"] = "GUIDs of favourite mods.",
                    ["Cfg_LastPage_Name"] = "Last page",
                    ["Cfg_LastPage_Desc"] = "The page open when the menu closed.",
                    ["Cfg_RecentMods_Name"] = "Recent mods",
                    ["Cfg_RecentMods_Desc"] = "GUIDs of mods opened most recently, newest first.",

                    // ==================== СТРАНИЦЫ (MenuWindow.Pages.cs) ====================
                    ["Pages_HiddenTag"] = "HIDDEN",
                    ["Pages_HiddenTagTooltip"] = "The mod's author keeps this setting off the menu, often to work around a conflict or another problem. Change it only if the author tells you to.",
                    ["Pages_HiddenNote"] = "The author keeps these off the menu, often to fix a conflict or another problem. They show here because Show advanced is on. Change one only if the author tells you to.",
                    ["Pages_FilterAll"] = "All",
                    ["Pages_FilterChanged"] = "Changed",
                    ["Pages_Favorite"] = "Favorite",
                    ["Pages_FavoriteTooltip"] = "Listed under Favorites at the top of the mods list. Click to remove it.",
                    ["Pages_AddFavorite"] = "Add to favorites",
                    ["Pages_AddFavoriteTooltip"] = "List this mod under Favorites at the top of the mods list",
                    ["Pages_Website"] = "Website",
                    ["Pages_WebsiteTooltip"] = "Open this mod's website",
                    ["Pages_ModSearchHint"] = "Search this mod",
                    ["Pages_AdvancedSuffix"] = " advanced",
                    ["Pages_AdvancedChipTooltip"] = "Settings this list leaves out. Click to turn on Show advanced.",
                    ["Pages_ResetMod"] = "Reset mod",
                    ["Pages_ResetPrefix"] = "Reset ",
                    ["Pages_ResetUndoModFmt"] = "reset {0}",
                    ["Pages_EmptyNoSettings"] = "This mod has no settings to change. It is listed so you can see everything that is loaded.",
                    ["Pages_EmptyNoModSearch"] = "No setting in this mod matches the search.",
                    ["Pages_EmptyNoFilter"] = "Nothing here matches the filter.",
                    ["Pages_EmptyAllHidden"] = "This mod's author hides all of its settings or marks them advanced. Turn on Show advanced, at the top of the menu, to see them.",
                    ["Pages_SearchResults"] = "Search results",
                    ["Pages_SearchEmpty"] = "Nothing matches. Every word has to appear in a mod's name, a setting's name, its section or its description.",
                    ["Pages_ChangedSubtitle"] = "Every setting that is not at its default, across all mods.",
                    ["Pages_ResetAll"] = "Reset all",
                    ["Pages_ResetAllPrefix"] = "Reset all ",
                    ["Pages_ResetUndoAll"] = "reset every mod",
                    ["Pages_ChangedEmptyNone"] = "Every setting is at its default.",
                    ["Pages_KeybindsSubtitleNoConflicts"] = "Every key bound by a mod. No two settings share a key.",
                    ["Pages_KeybindsSubtitleConflicts"] = "Every key bound by a mod. Keys that more than one setting uses come first; every mod bound to one reacts to it.",
                    ["Pages_ConflictUsedByFmt"] = "{0}   used by {1} settings",
                    ["Pages_KeybindsEmpty"] = "No mod has a keybind setting.",
                    ["Pages_ResetTooltipFmt"] = "Back to {0}",
                    ["Pages_DrawFailed"] = "This setting failed to draw. The BepInEx log has the error.",
                    ["Pages_TagAdvanced"] = "ADVANCED",
                    ["Pages_TagReadOnly"] = "READ ONLY",
                    ["Pages_SameKeyAsFmt"] = "Same key as {0} › {1}",
                    ["Pages_ConflictMoreFmt"] = "  (+{0} more)",
                    ["Pages_OpenKeybindsTooltip"] = "Open the Keybinds page",
                    ["Pages_Nothing"] = "nothing",
                    ["Pages_Empty"] = "empty",
                    ["Common_On"] = "on",
                    ["Common_Off"] = "off",

                    // ==================== СБРОС ====================
                    ["Reset_DoneFmt"] = "Reset {0} {1}. Ctrl+Z undoes it.",
                },

                ["Ru"] = new Dictionary<string, string>
                {
                    // ==================== ОБЩЕЕ ====================
                    ["UI_Title"] = "Настройки модов",
                    ["UI_SearchHint"] = "Поиск по всем настройкам   Ctrl+F",
                    ["UI_ModFilterHint"] = "Фильтр модов",
                    ["UI_CloseTooltip"] = "Закрыть (F12)",
                    ["UI_ClearTooltip"] = "Очистить",
                    ["UI_Undo"] = "Отменить",
                    ["UI_Redo"] = "Повторить",
                    ["UI_NothingToUndo"] = "Нечего отменять",
                    ["UI_NothingToRedo"] = "Нечего повторять",
                    ["UI_UndoTipFmt"] = "Отменить {0}  (Ctrl+Z)",
                    ["UI_RedoTipFmt"] = "Повторить {0}  (Ctrl+Y)",
                    ["UI_UndidFmt"] = "Отменено: {0}.",
                    ["UI_RedidFmt"] = "Повторено: {0}.",
                    ["UI_ShowAdvanced"] = "Показать расширенные",
                    ["UI_ShowAdvancedTooltip"] = "Показывать настройки и моды, которые авторы скрыли или пометили как расширенные. Они помечаются там, где появляются. Поиск всегда находит расширенные настройки.",

                    // ==================== БОКОВАЯ ПАНЕЛЬ ====================
                    ["Sidebar_ChangedSettings"] = "Изменённые настройки",
                    ["Sidebar_Keybinds"] = "Клавиши",
                    ["Sidebar_Favorites"] = "ИЗБРАННЫЕ",
                    ["Sidebar_ModsPrefix"] = "МОДЫ  ",            // + count
                    ["Sidebar_ChangedOnly"] = "Только изменённые",
                    ["Sidebar_All"] = "Все",
                    ["Sidebar_HideHiddenModsPrefix"] = "Скрыть скрытые моды  ",
                    ["Sidebar_ShowHiddenModsPrefix"] = "Показать скрытые моды  ",
                    ["Sidebar_NoModChanged"] = "Нет модов с изменёнными настройками.",
                    ["Sidebar_NoModMatch"] = "Нет подходящих модов.",
                    ["Sidebar_OtherAuthor"] = "ДРУГИЕ",

                    // ==================== СТАТУС-БАР ====================
                    ["Status_ModsPrefix"] = "модов  ",            // + count
                    ["Status_SettingsPrefix"] = "настроек  ",     // + count
                    ["Status_ChangedPrefix"] = "изменено  ",      // + count

                    // ==================== ПОИСК ====================
                    ["Search_NoMatches"] = "Нет подходящих настроек.",
                    ["Search_SummaryFmt"] = "{0} {1} в {2} {3}",
                    ["Search_SettingOne"] = "настройка",
                    ["Search_SettingMany"] = "настроек",
                    ["Search_ModOne"] = "моде",
                    ["Search_ModMany"] = "модах",
                    ["Reset_DoneFmt"] = "Сброшено: {0} {1}. Ctrl+Z отменяет.",

                    // ==================== КЛАВИШИ ====================
                    ["Key_NotBound"] = "Не назначено",
                    ["Key_PressKey"] = "Нажмите клавишу или комбинацию...   Esc — отмена",
                    ["Key_ClickToBind"] = "Кликните, затем нажмите клавишу или комбинацию для назначения",
                    ["Key_Unbind"] = "Снять привязку",
                    ["Key_KeptFmt"] = "Сохранено: {0}.",
                    ["Key_NowFmt"] = "{0} теперь {1}.",
                    ["Key_NotAcceptedFmt"] = "{0} не входит в список клавиш, принимаемых для {1}.",

                    // Названия клавиш (возвращает KeyName)
                    ["KeyName_Ctrl"] = "Ctrl",
                    ["KeyName_Shift"] = "Shift",
                    ["KeyName_Alt"] = "Alt",
                    ["KeyName_AltGr"] = "AltGr",
                    ["KeyName_Win"] = "Win",
                    ["KeyName_Enter"] = "Enter",
                    ["KeyName_Esc"] = "Esc",
                    ["KeyName_BackQuote"] = "`",
                    ["KeyName_LeftMouse"] = "Левая мышь",
                    ["KeyName_RightMouse"] = "Правая мышь",
                    ["KeyName_MiddleMouse"] = "Средняя мышь",
                    ["KeyName_Up"] = "Вверх",
                    ["KeyName_Down"] = "Вниз",
                    ["KeyName_Left"] = "Влево",
                    ["KeyName_Right"] = "Вправо",
                    ["KeyName_NumFmt"] = "Num {0}",
                    ["KeyName_MouseFmt"] = "Мышь {0}",

                    // ==================== ЦВЕТА ====================
                    ["Color_SwatchOpenTooltip"] = "Кликните, чтобы изменить цвет",
                    ["Color_SwatchCloseTooltip"] = "Кликните, чтобы закрыть",
                    ["Color_Channel_R"] = "R",
                    ["Color_Channel_G"] = "G",
                    ["Color_Channel_B"] = "B",
                    ["Color_Channel_A"] = "A",

                    // ==================== СООБЩЕНИЯ ОБ ОШИБКАХ ====================
                    ["Error_InvalidValueFmt"] = "\"{0}\" — недопустимое значение для {1}.",

                    // ==================== НАСТРОЙКИ ПЛАГИНА ====================
                    // --- General ---
                    ["Cfg_UseNewMenu_Name"] = "Использовать новое меню",
                    ["Cfg_UseNewMenu_Desc"] = "Показывать это меню при нажатии F12. Выключение сразу возвращает стандартное меню.",
                    ["Cfg_HoldPlayer_Name"] = "Удерживать игрока на месте при открытом меню",
                    ["Cfg_HoldPlayer_Desc"] = "В рейде не давать игроку двигаться и камере вращаться, пока меню открыто, как в инвентаре. Стандартное меню этого не делает.",
                    ["Cfg_ClickOffToPlay_Name"] = "Клик вне меню для продолжения игры",
                    ["Cfg_ClickOffToPlay_Desc"] = "Клик вне меню делает его полупрозрачным и возвращает игре мышь и клавиши, чтобы можно было двигаться с открытым меню. Кликните по меню, чтобы снова его использовать; F12 по-прежнему закрывает. Выключение оставляет меню на переднем плане, пока вы его не закроете.",
                    ["Cfg_BackgroundOpacity_Name"] = "Прозрачность в фоне",
                    ["Cfg_BackgroundOpacity_Desc"] = "Насколько прозрачно меню после клика вне его. 1 — полностью непрозрачно.",
                    ["Cfg_DimBackground_Name"] = "Затемнять игру за меню",
                    ["Cfg_DimBackground_Desc"] = "Затемнять экран за меню.",
                    ["Cfg_IgnoreF13_Name"] = "Игнорировать F13 при назначении клавиш",
                    ["Cfg_IgnoreF13_Desc"] = "Не учитывать F13 при назначении клавиш. Оверлеи и программы вроде NVIDIA FrameView, Steam или Discord могут посылать ложные нажатия F13, которые назначались вместо нужной клавиши. Отключите, если на клавиатуре есть настоящая клавиша F13, которую вы хотите назначить.",
                    ["Cfg_ShowDescriptions_Name"] = "Показывать описания под настройками",
                    ["Cfg_ShowDescriptions_Desc"] = "Выводить описание каждой настройки под её названием. При выключении описание показывается при наведении на название.",
                    ["Cfg_ShowHidden_Name"] = "Показывать скрытые и расширенные",
                    ["Cfg_ShowHidden_Desc"] = "Показывать настройки и моды, которые авторы скрыли или пометили как расширенные. Управляется кнопкой «Показать расширенные» в заголовке меню. Поиск всегда находит расширенные настройки.",

                    // --- Look ---
                    ["Cfg_Theme_Name"] = "Тема",
                    ["Cfg_Theme_Desc"] = "Цвета меню. Чёрная подходит для OLED-экранов; Высококонтрастная — самая читаемая.",
                    ["Cfg_AccentColor_Name"] = "Акцентный цвет",
                    ["Cfg_AccentColor_Desc"] = "Цвет переключателей, ползунков, значков и выбранного мода. По умолчанию — бежевый цвет EFT.",
                    ["Cfg_HeaderColor_Name"] = "Цвет заголовков категорий",
                    ["Cfg_HeaderColor_Desc"] = "Цвет заголовков, разделяющих настройки мода на категории, чтобы сразу было видно, в какой категории вы находитесь.",
                    ["Cfg_TextSize_Name"] = "Размер текста",
                    ["Cfg_TextSize_Desc"] = "Размер текста поверх масштаба меню: крупнее в том же окне или мельче.",
                    ["Cfg_CompactRows_Name"] = "Компактные строки",
                    ["Cfg_CompactRows_Desc"] = "Меньше места вокруг каждой настройки, чтобы больше помещалось на экране.",
                    ["Cfg_MenuScale_Name"] = "Масштаб меню",
                    ["Cfg_MenuScale_Desc"] = "Размер текста и элементов управления меню. 1 — обычный размер для вашего экрана.",
                    ["Cfg_ScaleWithScreen_Name"] = "Масштабировать под разрешение экрана",
                    ["Cfg_ScaleWithScreen_Desc"] = "Подбирать размер меню под ваше разрешение, чтобы оно одинаково читалось на 1080p, 1440p, ultrawide и 4K. Выключение рисует его в размере 1080p на любом экране.",
                    ["Cfg_Font_Name"] = "Шрифт",
                    ["Cfg_Font_Desc"] = "Шрифт меню. Tarkov — собственный шрифт EFT, если игра его загрузила; остальные входят в Windows. Если шрифт не найден, используется Default. Если текст меню исчез, верните Default в BepInEx\\config\\{0}.cfg.",
                    ["Cfg_ResetWindow_Name"] = "Сбросить позицию окна",
                    ["Cfg_ResetWindow_Desc"] = "Вернуть меню в центр экрана с размером по умолчанию.",
                    ["Pages_Screenshot"] = "Скриншот",
                    ["Pages_ScreenshotTooltip"] = "Сохранить изображение настроек этого мода с отмеченными изменениями и скопировать в буфер обмена",

                    // --- Mods list ---
                    ["Cfg_SortMods_Name"] = "Сортировать моды по",
                    ["Cfg_SortMods_Desc"] = "Порядок списка модов. «Недавно открытые» помещает последние открытые моды наверх при следующем открытии меню. «Автор» группирует моды каждого автора под его именем.",

                    // ==================== ПЕРЕЧИСЛЕНИЯ ====================
                    // MenuFont
                    ["Font_Default"] = "По умолчанию",
                    ["Font_Game"] = "Тарков",
                    ["Font_SegoeUI"] = "Segoe UI",
                    ["Font_Bahnschrift"] = "Bahnschrift",
                    ["Font_Verdana"] = "Verdana",
                    ["Font_Tahoma"] = "Tahoma",
                    ["Font_Calibri"] = "Calibri",
                    ["Font_Consolas"] = "Consolas",
                    ["Font_Arial"] = "Arial",

                    // MenuTheme
                    ["Theme_Dark"] = "Тёмная",
                    ["Theme_Black"] = "Чёрная",
                    ["Theme_HighContrast"] = "Высококонтрастная",
                    ["Theme_Light"] = "Светлая",
                    ["Theme_Grey"] = "Серая",
                    ["Theme_Tan"] = "Бежевая",

                    // ModSort
                    ["Sort_Name"] = "Имя",
                    ["Sort_MostChanged"] = "Больше всего изменений",
                    ["Sort_MostSettings"] = "Больше всего настроек",
                    ["Sort_RecentlyOpened"] = "Недавно открытые",
                    ["Sort_Author"] = "Автор",

                    // ==================== ОБЩИЕ ТЕРМИНЫ ====================
                    ["Common_Reset"] = "Сбросить",
                    ["Common_ResetToDefault"] = "Сбросить до значения по умолчанию",
                    ["Common_Changed"] = "Изменено",
                    ["Common_Advanced"] = "Расширенные",
                    ["Common_Hidden"] = "Скрытые",
                    ["Common_Yes"] = "Да",
                    ["Common_No"] = "Нет",
                    ["Common_OK"] = "ОК",
                    ["Common_Cancel"] = "Отмена",
                    ["Common_Apply"] = "Применить",
                    // ==================== РАЗДЕЛЫ КОНФИГА МОДА ====================
                    ["Cfg_Section_General"] = "Общие",
                    ["Cfg_Section_Look"] = "Внешний вид",
                    ["Cfg_Section_ModsList"] = "Список модов",
                    ["Cfg_Section_Window"] = "Окно",

                    // Скрытые настройки окна
                    ["Cfg_WindowRect_Name"] = "Позиция",
                    ["Cfg_WindowRect_Desc"] = "Позиция и размер окна в долях экрана.",
                    ["Cfg_Favorites_Name"] = "Избранное",
                    ["Cfg_Favorites_Desc"] = "GUID избранных модов.",
                    ["Cfg_LastPage_Name"] = "Последняя страница",
                    ["Cfg_LastPage_Desc"] = "Страница, открытая при закрытии меню.",
                    ["Cfg_RecentMods_Name"] = "Недавние моды",
                    ["Cfg_RecentMods_Desc"] = "GUID недавно открытых модов, сначала новые.",

                    // ==================== СТРАНИЦЫ (MenuWindow.Pages.cs) ====================
                    ["Pages_HiddenTag"] = "СКРЫТО",
                    ["Pages_HiddenTagTooltip"] = "Автор мода скрыл эту настройку из меню, обычно чтобы обойти конфликт или другую проблему. Меняйте её только если автор вам сказал.",
                    ["Pages_HiddenNote"] = "Автор скрыл эти настройки из меню, обычно чтобы исправить конфликт или другую проблему. Они показаны, потому что включено «Показать расширенные». Меняйте их только если автор вам сказал.",
                    ["Pages_FilterAll"] = "Все",
                    ["Pages_FilterChanged"] = "Изменённые",
                    ["Pages_Favorite"] = "В избранном",
                    ["Pages_FavoriteTooltip"] = "Показан в разделе «Избранные» вверху списка модов. Кликните, чтобы убрать.",
                    ["Pages_AddFavorite"] = "В избранное",
                    ["Pages_AddFavoriteTooltip"] = "Показать этот мод в разделе «Избранные» вверху списка модов",
                    ["Pages_Website"] = "Сайт",
                    ["Pages_WebsiteTooltip"] = "Открыть сайт этого мода",
                    ["Pages_ModSearchHint"] = "Поиск в этом моде",
                    ["Pages_AdvancedSuffix"] = " расширенных",
                    ["Pages_AdvancedChipTooltip"] = "Настройки, которые этот список не показывает. Кликните, чтобы включить «Показать расширенные».",
                    ["Pages_ResetMod"] = "Сбросить мод",
                    ["Pages_ResetPrefix"] = "Сбросить ",
                    ["Pages_ResetUndoModFmt"] = "сброс {0}",
                    ["Pages_EmptyNoSettings"] = "У этого мода нет настроек для изменения. Он показан, чтобы вы видели всё загруженное.",
                    ["Pages_EmptyNoModSearch"] = "В этом моде нет настроек, подходящих под поиск.",
                    ["Pages_EmptyNoFilter"] = "Здесь нет ничего, подходящего под фильтр.",
                    ["Pages_EmptyAllHidden"] = "Автор этого мода скрыл все его настройки или пометил их как расширенные. Включите «Показать расширенные» вверху меню, чтобы увидеть их.",
                    ["Pages_SearchResults"] = "Результаты поиска",
                    ["Pages_SearchEmpty"] = "Ничего не найдено. Каждое слово должно встречаться в названии мода, настройки, её раздела или описания.",
                    ["Pages_ChangedSubtitle"] = "Все настройки, отличающиеся от значений по умолчанию, по всем модам.",
                    ["Pages_ResetAll"] = "Сбросить всё",
                    ["Pages_ResetAllPrefix"] = "Сбросить всё ",
                    ["Pages_ResetUndoAll"] = "сброс всех модов",
                    ["Pages_ChangedEmptyNone"] = "Все настройки на значениях по умолчанию.",
                    ["Pages_KeybindsSubtitleNoConflicts"] = "Все клавиши, назначенные модами. Ни одна клавиша не используется дважды.",
                    ["Pages_KeybindsSubtitleConflicts"] = "Все клавиши, назначенные модами. Сначала идут клавиши, используемые несколькими настройками; каждый мод, привязанный к такой клавише, реагирует на неё.",
                    ["Pages_ConflictUsedByFmt"] = "{0}   используется в {1} настройках",
                    ["Pages_KeybindsEmpty"] = "Ни у одного мода нет настроек клавиш.",
                    ["Pages_ResetTooltipFmt"] = "Вернуть к {0}",
                    ["Pages_DrawFailed"] = "Не удалось отрисовать эту настройку. Ошибка в логе BepInEx.",
                    ["Pages_TagAdvanced"] = "РАСШИРЕННОЕ",
                    ["Pages_TagReadOnly"] = "ТОЛЬКО ЧТЕНИЕ",
                    ["Pages_SameKeyAsFmt"] = "Та же клавиша, что в {0} › {1}",
                    ["Pages_ConflictMoreFmt"] = "  (+{0} ещё)",
                    ["Pages_OpenKeybindsTooltip"] = "Открыть страницу «Клавиши»",
                    ["Pages_Nothing"] = "ничего",
                    ["Pages_Empty"] = "пусто",
                    ["Common_On"] = "вкл",
                    ["Common_Off"] = "выкл",

                    // ==================== СБРОС ====================
                    ["Reset_DoneFmt"] = "Сброшено: {0} {1}. Ctrl+Z отменяет.",
                },
            };

        /// <summary>Перевод по ключу. Если ключ не найден — возвращает сам ключ.</summary>
        public static string T(string key)
        {
            if (_table.TryGetValue(_currentLang, out var lang) && lang.TryGetValue(key, out var value))
                return value;

            if (_table["En"].TryGetValue(key, out var fallback))
                return fallback;

            return key;
        }

        /// <summary>Перевод с подстановкой аргументов (string.Format).</summary>
        public static string T(string key, params object[] args)
        {
            string format = T(key);
            try { return string.Format(format, args); }
            catch { return format; }
        }

        public static void SetLanguage(string lang)
        {
            var normalized = NormalizeLanguage(lang);
            if (!string.IsNullOrEmpty(normalized))
            {
                _currentLang = normalized;
            }
            else
            {
                BetterBepInExRUPlugin.Logger?.LogWarning($"[Localization] SetLanguage: cannot normalize '{lang}', keeping '{_currentLang}'");
            }
        }

        public static string CurrentLanguage => _currentLang;

        public static void DetectLanguage()
        {
            var detected = TryGetSptLanguage();
            if (string.IsNullOrEmpty(detected))
                detected = TryGetUnityLanguage();

            var normalized = NormalizeLanguage(detected);
            _currentLang = !string.IsNullOrEmpty(normalized) ? normalized : "En";
        }

        private static string TryGetSptLanguage()
        {
            try
            {
                Type helperType = null;
                foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                {
                    var t = asm.GetType("EFT.LocalizedHelper", false)
                         ?? asm.GetType("LocalizedHelper", false);
                    if (t != null) { helperType = t; break; }
                }

                if (helperType == null) return null;

                const System.Reflection.BindingFlags flags =
                    System.Reflection.BindingFlags.Public |
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Static;

                var prop = helperType.GetProperty("CurrentLanguage", flags)
                        ?? helperType.GetProperty("Language", flags);
                if (prop != null)
                {
                    var v = prop.GetValue(null);
                    if (v is string s && !string.IsNullOrEmpty(s)) return s;
                }

                var field = helperType.GetField("CurrentLanguage", flags)
                         ?? helperType.GetField("_currentLanguage", flags)
                         ?? helperType.GetField("Language", flags);
                if (field != null)
                {
                    var v = field.GetValue(null);
                    if (v is string s && !string.IsNullOrEmpty(s)) return s;
                    if (v != null) return v.ToString();
                }
            }
            catch (Exception e)
            {
                BetterBepInExRUPlugin.Logger?.LogWarning($"[Localization] SPT detection failed: {e.Message}");
            }
            return null;
        }

        private static string TryGetUnityLanguage()
        {
            try
            {
                switch (Application.systemLanguage)
                {
                    case SystemLanguage.Russian: return "ru";
                    case SystemLanguage.English: return "en";
                }
            }
            catch { }
            return null;
        }

        private static string NormalizeLanguage(string lang)
        {
            if (string.IsNullOrEmpty(lang)) return null;
            var main = lang.Split('-', '_')[0].Trim().ToLowerInvariant();
            switch (main)
            {
                case "ru": return "Ru";
                case "en": return "En";
                default: return null;
            }
        }
    }
}