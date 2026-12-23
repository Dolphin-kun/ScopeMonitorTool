using ScopeMonitorTool.Scopes;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Vortice.Mathematics;
using YukkuriMovieMaker.Commons;

namespace ScopeMonitorTool.Rendering
{
    internal sealed class ScopeResources : IDisposable
    {
        private readonly DisposeCollector disposer = new();

        public IScope Scope { get; }

        public SizeI OutputSize { get; }

        public ID3D11UnorderedAccessView Counts { get; }

        public ID3D11UnorderedAccessView Max { get; }

        public ID3D11ShaderResourceView Palette { get; }

        public ID3D11Texture2D Output { get; }

        public ID3D11UnorderedAccessView OutputView { get; }

        public ID3D11Texture2D Readable { get; }

        public ScopeResources(ID3D11Device device, IScope scope, SizeI outputSize)
        {
            Scope = scope;
            OutputSize = outputSize;
            Counts = CreateCounter(device, Math.Max(scope.CountLength, 1));
            Max = CreateCounter(device, 2);

            uint[] palette = [.. scope.Palette.Select(color => (uint)(color.R << 16 | color.G << 8 | color.B))];
            using var paletteBuffer = device.CreateBuffer(BindFlags.ShaderResource, palette, 0, ResourceUsage.Immutable, CpuAccessFlags.None, ResourceOptionFlags.BufferStructured, sizeof(uint));
            Palette = device.CreateShaderResourceView(paletteBuffer);
            disposer.Collect(Palette);

            Output = device.CreateTexture2D(new Texture2DDescription(Format.R32_UInt, outputSize.Width, outputSize.Height, 1, 1, BindFlags.UnorderedAccess));
            disposer.Collect(Output);
            OutputView = device.CreateUnorderedAccessView(Output);
            disposer.Collect(OutputView);
            Readable = device.CreateTexture2D(new Texture2DDescription(Format.R32_UInt, outputSize.Width, outputSize.Height, 1, 1, BindFlags.None, ResourceUsage.Staging, CpuAccessFlags.Read));
            disposer.Collect(Readable);
        }

        private ID3D11UnorderedAccessView CreateCounter(ID3D11Device device, int length)
        {
            using var buffer = device.CreateBuffer(new BufferDescription(length * sizeof(uint), BindFlags.UnorderedAccess, ResourceUsage.Default, CpuAccessFlags.None, ResourceOptionFlags.BufferStructured, sizeof(uint)));
            var view = device.CreateUnorderedAccessView(buffer);
            disposer.Collect(view);
            return view;
        }

        public void Dispose() => disposer.Dispose();
    }
}
