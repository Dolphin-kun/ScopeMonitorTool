namespace ScopeMonitorTool.Models.Vectorscope
{
    internal class VectorscopeData
    {
        public const int Size = 256;
        public int[,] Density { get; } = new int[Size, Size];

        public void Clear()
        {
            Array.Clear(Density, 0, Density.Length);
        }
    }
}
