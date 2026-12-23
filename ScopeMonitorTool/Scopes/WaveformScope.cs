using System.Windows.Media;

namespace ScopeMonitorTool.Scopes
{
    internal sealed class WaveformScope : TraceScope
    {
        private const int Levels = 256;
        private const int MaxCode = 1023;

        private WaveformScope(string name, int columns, int panelCount, string countShader, Color[] palette)
            : base(name, columns * panelCount, Levels, columns * Levels * palette.Length, countShader, "DrawWaveform", palette)
        {
            PanelCount = panelCount;
            Separators = [.. Enumerable.Range(1, panelCount - 1).Select(i => (double)i * columns)];
        }

        public override int PanelCount { get; }

        public IReadOnlyList<double> Separators { get; }

        public IReadOnlyList<GridLine> GridLines { get; } =
            [.. Enumerable.Range(0, 9).Select(i => Math.Min(i * 128, MaxCode)).Select(code => new GridLine(Levels - 0.5 - code * (Levels - 1.0) / MaxCode, GetLabel(code)))];

        public static WaveformScope CreateLuma() => new(Texts.Waveform, 512, 1, "CountLuma", [Color.FromRgb(224, 224, 224)]);

        public static WaveformScope CreateRgb() => new(Texts.RgbWaveform, 512, 1, "CountRgb", [Color.FromRgb(255, 64, 64), Color.FromRgb(64, 255, 64), Color.FromRgb(64, 64, 255)]);

        public static WaveformScope CreateParade() => new(Texts.Parade, 256, 3, "CountRgb", [Color.FromRgb(255, 48, 48), Color.FromRgb(48, 255, 48), Color.FromRgb(48, 128, 255)]);

        private static string GetLabel(int code) => code % 256 == 0 || code == MaxCode ? code.ToString() : "";
    }
}
