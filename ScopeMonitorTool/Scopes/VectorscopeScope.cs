using System.Windows.Media;

namespace ScopeMonitorTool.Scopes
{
    internal sealed class VectorscopeScope() : TraceScope(Texts.Vectorscope, Size, Size, Size * Size, "CountChroma", "DrawVectorscope", [Color.FromRgb(64, 255, 96)])
    {
        private const int Size = 257;
        private const double SkinToneAngle = 123 * Math.PI / 180;

        public IReadOnlyList<VectorscopeTarget> Targets { get; } =
        [
            CreateTarget("R", 255, 0, 0),
            CreateTarget("Yl", 255, 255, 0),
            CreateTarget("G", 0, 255, 0),
            CreateTarget("Cy", 0, 255, 255),
            CreateTarget("B", 0, 0, 255),
            CreateTarget("Mg", 255, 0, 255),
        ];

        public VectorscopeTarget SkinTone { get; } =
            new(Texts.SkinTone, Size / 2.0, Size / 2.0 * Math.Cos(SkinToneAngle), -Size / 2.0 * Math.Sin(SkinToneAngle));

        private static VectorscopeTarget CreateTarget(string name, byte r, byte g, byte b)
        {
            var luma = 0.2126 * r + 0.7152 * g + 0.0722 * b;
            return new VectorscopeTarget(name, Size / 2.0, (b - luma) / 1.8556, (luma - r) / 1.5748);
        }
    }
}
