using System.Runtime.InteropServices;
using Vortice.Mathematics;

namespace ScopeMonitorTool.Rendering
{
    [StructLayout(LayoutKind.Sequential, Size = 32)]
    internal readonly record struct ScopeConstants(SizeI SourceSize, SizeI OutputSize, int PanelCount);
}
