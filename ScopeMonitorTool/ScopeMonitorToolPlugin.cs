using ScopeMonitorTool.View;
using ScopeMonitorTool.ViewModel;
using YukkuriMovieMaker.Plugin;
using YukkuriMovieMaker.Plugin.Update;

namespace ScopeMonitorTool
{
    public class ScopeMonitorToolPlugin : IToolPlugin
    {
        public string Name => Texts.PluginName;
        public Type ViewModelType => typeof(ScopeMonitorViewModel);
        public Type ViewType => typeof(ScopeMonitorControl);

        public PluginDetailsAttribute Details { get; } = new() { AuthorName = "いるかぁぁ" };
        public IPluginUpdater? Updater { get; } = new GitHubReleasesPluginUpdater<ScopeMonitorToolPlugin>("Dolphin-kun", "ScopeMonitorTool");
    }
}
