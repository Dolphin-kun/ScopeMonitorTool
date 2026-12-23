using System.Windows.Media;

namespace ScopeMonitorTool.Scopes
{
    internal sealed record FalseColorZone(byte First, byte Last, Color Color)
    {
        public string Range => $"{Math.Round(First / 2.55)}–{Math.Round(Last / 2.55)}%";
    }
}
