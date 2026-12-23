using ScopeMonitorTool.Rendering;
using Vortice.Mathematics;
using Color = System.Windows.Media.Color;

namespace ScopeMonitorTool.Scopes
{
    internal sealed class FalseColorScope : IScope
    {
        private const double MaxSize = 1280;

        public string Name { get; } = Texts.FalseColor;

        public IReadOnlyList<FalseColorZone> Zones { get; } =
        [
            new(0, 5, Color.FromRgb(144, 32, 208)),
            new(6, 25, Color.FromRgb(32, 80, 255)),
            new(102, 127, Color.FromRgb(48, 192, 64)),
            new(153, 178, Color.FromRgb(255, 144, 176)),
            new(230, 249, Color.FromRgb(255, 224, 0)),
            new(250, 255, Color.FromRgb(255, 32, 32)),
        ];

        public IReadOnlyList<Color> Palette { get; }

        public int PanelCount => 1;

        public int CountLength => 0;

        public FalseColorScope()
        {
            Palette = [.. Enumerable.Range(0, 256).Select(level => Zones.FirstOrDefault(zone => zone.First <= level && level <= zone.Last)?.Color ?? Color.FromRgb((byte)level, (byte)level, (byte)level))];
        }

        public SizeI GetOutputSize(SizeI sourceSize)
        {
            var scale = Math.Min(1, MaxSize / Math.Max(sourceSize.Width, sourceSize.Height));
            return new SizeI((int)Math.Ceiling(sourceSize.Width * scale), (int)Math.Ceiling(sourceSize.Height * scale));
        }

        public void Dispatch(ScopeRenderer renderer) => renderer.DispatchOutput("DrawFalseColor");
    }
}
