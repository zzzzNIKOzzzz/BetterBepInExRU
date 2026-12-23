using System;
using BepInEx.Configuration;

namespace BetterBepInExRU
{
    /// <summary>
    /// Класс, определяющий, как настройка отображается в окне Configuration Manager.
    /// Поля заполняются через инициализатор объекта (new ConfigurationManagerAttributes { ... })
    /// и читаются через рефлексию, поэтому часть из них может не присваиваться в коде.
    /// </summary>
    internal sealed class ConfigurationManagerAttributes
    {
#pragma warning disable 0649
        public bool? ShowRangeAsPercent;
        public Action<ConfigEntryBase> CustomDrawer;
        public bool? Browsable;
        public string Category;
        public object DefaultValue;
        public bool? HideDefaultButton;
        public bool? HideSettingName;
        public string Description;
        public string DispName;
        public int? Order;
        public bool? ReadOnly;
        public bool? IsAdvanced;
        public bool? IsHidden;
#pragma warning restore 0649
    }
}