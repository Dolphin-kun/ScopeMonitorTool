using System.Reflection;
using ScopeMonitorTool.View;
using ScopeMonitorTool.ViewModel;
using YukkuriMovieMaker.Plugin;

namespace ScopeMonitorTool
{
    [PluginDetails(AuthorName = "いるかぁぁ")]
    public class ScopeMonitorToolPlugin : IToolPlugin
    {
        public string Name => Texts.PluginName;
        public Type ViewModelType => typeof(ScopeMonitorViewModel);
        public Type ViewType => typeof(ScopeMonitorControl);

        public PluginDetailsAttribute Details => GetType().GetCustomAttribute<PluginDetailsAttribute>() ?? new();
    }
}
