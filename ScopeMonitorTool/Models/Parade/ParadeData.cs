namespace ScopeMonitorTool.Models.Parade
{
    internal class ParadeData
    {
        public const int ChannelWidth = 256;
        public const int Height = 256;

        public int[,] RDensity { get; } = new int[ChannelWidth, Height];
        public int[,] GDensity { get; } = new int[ChannelWidth, Height];
        public int[,] BDensity { get; } = new int[ChannelWidth, Height];

        public void Clear()
        {
            Array.Clear(RDensity, 0, RDensity.Length);
            Array.Clear(GDensity, 0, GDensity.Length);
            Array.Clear(BDensity, 0, BDensity.Length);
        }
    }
}
