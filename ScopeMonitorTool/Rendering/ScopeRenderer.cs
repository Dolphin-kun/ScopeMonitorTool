using System.Windows.Media;
using System.Windows.Media.Imaging;
using ScopeMonitorTool.Scopes;
using Vortice.Direct2D1;
using Vortice.Direct3D11;
using Vortice.Mathematics;
using YukkuriMovieMaker.Commons;

namespace ScopeMonitorTool.Rendering
{
    internal sealed class ScopeRenderer : IDisposable
    {
        private const int SourceTileSize = 64;
        private const int OutputTileSize = 16;
        private const int CountsPerGroup = 256;

        private readonly DisposeCollector disposer = new();
        private readonly Dictionary<string, ID3D11ComputeShader> shaders = [];
        private readonly ID3D11Device device;
        private readonly ID3D11DeviceContext context;
        private readonly ID3D11Buffer constantBuffer;
        private ScopeResources? resources;
        private ScopeConstants constants;

        public ScopeRenderer(D3DDevices devices)
        {
            device = devices.Device;
            context = devices.DeviceContext;
            constantBuffer = device.CreateBuffer(new BufferDescription(32, BindFlags.ConstantBuffer));
            disposer.Collect(constantBuffer);
        }

        public BitmapSource Render(IScope scope, ID2D1Bitmap1 frame)
        {
            var outputSize = scope.GetOutputSize(frame.PixelSize);
            if (resources is null || resources.Scope != scope || resources.OutputSize != outputSize)
            {
                disposer.RemoveAndDispose(ref resources);
                resources = new ScopeResources(device, scope, outputSize);
                disposer.Collect(resources);
            }

            constants = new ScopeConstants(frame.PixelSize, outputSize, scope.PanelCount);
            context.UpdateSubresource(constants, constantBuffer);
            context.ClearUnorderedAccessView(resources.Counts, default(Int4));
            context.ClearUnorderedAccessView(resources.Max, default(Int4));

            using var surface = frame.Surface;
            using var texture = surface.QueryInterface<ID3D11Texture2D>();
            using var source = device.CreateShaderResourceView(texture);
            context.CSSetConstantBuffer(0, constantBuffer);
            context.CSSetShaderResources(0, [source, resources.Palette]);
            context.CSSetUnorderedAccessViews(0, [resources.Counts, resources.Max, resources.OutputView]);
            scope.Dispatch(this);
            context.CSSetShaderResources(0, [null!, null!]);
            context.CSSetUnorderedAccessViews(0, [null!, null!, null!]);

            return Read(resources);
        }

        public void DispatchSource(string shader) => Dispatch(shader, GetGroupCount(constants.SourceSize.Width, SourceTileSize), GetGroupCount(constants.SourceSize.Height, SourceTileSize));

        public void DispatchCounts(string shader) => Dispatch(shader, GetGroupCount(resources!.Scope.CountLength, CountsPerGroup), 1);

        public void DispatchOutput(string shader) => Dispatch(shader, GetGroupCount(constants.OutputSize.Width, OutputTileSize), GetGroupCount(constants.OutputSize.Height, OutputTileSize));

        private void Dispatch(string name, int groupCountX, int groupCountY)
        {
            if (!shaders.TryGetValue(name, out var shader))
            {
                shader = device.CreateComputeShader(ShaderLoader.Load(name));
                disposer.Collect(shader);
                shaders.Add(name, shader);
            }
            context.CSSetShader(shader);
            context.Dispatch(groupCountX, groupCountY, 1);
        }

        private static int GetGroupCount(int length, int groupSize) => (length + groupSize - 1) / groupSize;

        private BitmapSource Read(ScopeResources resources)
        {
            context.CopyResource(resources.Readable, resources.Output);
            var mapped = context.Map(resources.Readable, 0, MapMode.Read);
            try
            {
                var (width, height) = (resources.OutputSize.Width, resources.OutputSize.Height);
                var bitmap = BitmapSource.Create(width, height, 96, 96, PixelFormats.Bgr32, null, mapped.DataPointer, mapped.RowPitch * height, mapped.RowPitch);
                bitmap.Freeze();
                return bitmap;
            }
            finally
            {
                context.Unmap(resources.Readable, 0);
            }
        }

        public void Dispose() => disposer.Dispose();
    }
}
