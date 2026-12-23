using ScopeMonitorTool.Scopes;
using YukkuriMovieMaker.Commons;

namespace ScopeMonitorTool.ViewModel
{
    internal sealed class ScopeTab(string id, IScope scope, bool isVisible) : Bindable
    {
        public string Id { get; } = id;

        public IScope Scope { get; } = scope;

        public bool IsVisible { get; set => Set(ref field, value); } = isVisible;

        public bool CanToggle { get; set => Set(ref field, value); } = true;
    }
}
