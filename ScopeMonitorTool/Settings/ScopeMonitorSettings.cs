using YukkuriMovieMaker.Plugin;

namespace ScopeMonitorTool.Settings
{
    internal class ScopeMonitorSettings : SettingsBase<ScopeMonitorSettings>
    {
        public override SettingsCategory Category => SettingsCategory.None;
        public override string Name => Texts.PluginName;
        public override bool HasSettingView => false;
        public override object? SettingView => null;

        public string[] HiddenScopes { get; set => Set(ref field, value); } = [];

        public override void Initialize()
        {
        }
    }
}
