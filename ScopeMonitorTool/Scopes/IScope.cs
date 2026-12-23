using ScopeMonitorTool.Rendering;
using Vortice.Mathematics;
using Color = System.Windows.Media.Color;

namespace ScopeMonitorTool.Scopes
{
    internal interface IScope
    {
        string Name { get; }

        IReadOnlyList<Color> Palette { get; }

        int PanelCount { get; }

        int CountLength { get; }

        SizeI GetOutputSize(SizeI sourceSize);

        void Dispatch(ScopeRenderer renderer);
    }
}
