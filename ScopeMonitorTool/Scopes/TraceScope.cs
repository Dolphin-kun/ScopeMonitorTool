using ScopeMonitorTool.Rendering;
using Vortice.Mathematics;
using Color = System.Windows.Media.Color;

namespace ScopeMonitorTool.Scopes
{
    internal abstract class TraceScope(string name, int width, int height, int countLength, string countShader, string drawShader, Color[] palette) : IScope
    {
        public string Name => name;

        public int Width => width;

        public int Height => height;

        public IReadOnlyList<Color> Palette => palette;

        public virtual int PanelCount => 1;

        public int CountLength => countLength;

        public SizeI GetOutputSize(SizeI sourceSize) => new(width, height);

        public void Dispatch(ScopeRenderer renderer)
        {
            renderer.DispatchSource(countShader);
            renderer.DispatchCounts("FindMax");
            renderer.DispatchOutput(drawShader);
        }
    }
}
