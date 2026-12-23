using System.Windows.Media;

namespace ScopeMonitorTool.Scopes
{
    internal sealed class HistogramScope() : TraceScope(Texts.Histogram, Levels, 128, Levels * 3, "CountHistogram", "DrawHistogram", [Color.FromRgb(255, 48, 48), Color.FromRgb(48, 255, 48), Color.FromRgb(48, 96, 255)])
    {
        private const int Levels = 256;

        public IReadOnlyList<GridLine> GridLines { get; } =
            [.. Enumerable.Range(0, 9).Select(i => Math.Min(i * 32, Levels - 1)).Select(level => new GridLine(level + 0.5, GetLabel(level)))];

        private static string GetLabel(int level) => level % 64 == 0 || level == Levels - 1 ? level.ToString() : "";
    }
}
