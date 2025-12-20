using ScopeMonitorTool.View;
using ScopeMonitorTool.ViewModel;
using YukkuriMovieMaker.Plugin;

namespace ScopeMonitorTool
{
    public class ScopeMonitorToolPlugin : IToolPlugin
    {
        public string Name => "スコープモニター";
        public Type ViewModelType => typeof(ScopeMonitorViewModel);
        public Type ViewType => typeof(ScopeMonitorControl);
    }
}
