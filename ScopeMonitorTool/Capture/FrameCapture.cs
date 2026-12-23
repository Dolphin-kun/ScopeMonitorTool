using System.Windows.Media.Imaging;
using ScopeMonitorTool.Rendering;
using ScopeMonitorTool.Scopes;
using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.ItemEditor;
using YukkuriMovieMaker.Player.Video;
using YukkuriMovieMaker.Project;

namespace ScopeMonitorTool.Capture
{
    internal sealed class FrameCapture : IDisposable
    {
        private readonly DisposeCollector disposer = new();
        private readonly Timeline timeline;
        private readonly SceneMirror mirror;
        private readonly TimelineSourceAndDevices source;
        private readonly ScopeRenderer renderer;

        public FrameCapture(Timeline timeline, Scenes scenes)
        {
            this.timeline = timeline;
            mirror = new SceneMirror(timeline, scenes);
            disposer.Collect(mirror);
            try
            {
                source = new TimelineSourceAndDevices(mirror.Scene);
                disposer.Collect(source);
                renderer = new ScopeRenderer(source.Devices.D3D);
                disposer.Collect(renderer);
            }
            catch
            {
                disposer.Dispose();
                throw;
            }
        }

        public BitmapSource Render(IScope scope)
        {
            mirror.Sync();
            source.Update(timeline.VideoInfo.GetTimeFrom(timeline.CurrentFrame), TimelineSourceUsage.Paused);
            using var frame = source.RenderD2D1Bitmap();
            return renderer.Render(scope, frame);
        }

        public void Dispose() => disposer.Dispose();
    }
}
