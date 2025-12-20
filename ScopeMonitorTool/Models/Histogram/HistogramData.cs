namespace ScopeMonitorTool.Models.Histogram
{
    internal class HistogramData
    {
        public long[] R { get; } = new long[256];
        public long[] G { get; } = new long[256];
        public long[] B { get; } = new long[256];

        public void Clear()
        {
            Array.Clear(R);
            Array.Clear(G);
            Array.Clear(B);
        }
    }
}
