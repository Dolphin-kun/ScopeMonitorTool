using System.Diagnostics;
using System.Threading.Channels;
using System.Windows.Media.Imaging;
using ScopeMonitorTool.Scopes;
using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.Project;

namespace ScopeMonitorTool.Capture
{
    internal sealed class ScopeWorker : IDisposable
    {
        private static readonly TimeSpan Interval = TimeSpan.FromMilliseconds(33);

        private readonly Timeline timeline;
        private readonly Scenes scenes;
        private readonly Action<ScopeWorker, IScope, BitmapSource> onRendered;
        private readonly CancellationTokenSource cancellation = new();
        private readonly Channel<bool> requests = Channel.CreateBounded<bool>(new BoundedChannelOptions(1) { FullMode = BoundedChannelFullMode.DropWrite });
        private volatile IScope scope;

        public ScopeWorker(Timeline timeline, Scenes scenes, IScope scope, Action<ScopeWorker, IScope, BitmapSource> onRendered)
        {
            this.timeline = timeline;
            this.scenes = scenes;
            this.scope = scope;
            this.onRendered = onRendered;
            _ = Task.Run(() => RunAsync(cancellation.Token));
            Request();
        }

        public void Request() => requests.Writer.TryWrite(true);

        public void SetScope(IScope value)
        {
            scope = value;
            Request();
        }

        private async Task RunAsync(CancellationToken token)
        {
            FrameCapture? capture = null;
            try
            {
                while (await requests.Reader.WaitToReadAsync(token))
                {
                    requests.Reader.TryRead(out _);
                    var start = Stopwatch.GetTimestamp();
                    try
                    {
                        capture ??= new FrameCapture(timeline, scenes);
                        var current = scope;
                        onRendered(this, current, capture.Render(current));
                    }
                    catch (Exception ex)
                    {
                        Log.Default.Write("ScopeMonitorTool: rendering failed", ex);
                        Release(ref capture);
                    }
                    var elapsed = Stopwatch.GetElapsedTime(start);
                    await Task.Delay(elapsed * 2 > Interval ? elapsed : Interval - elapsed, token);
                }
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                Release(ref capture);
            }
        }

        private static void Release(ref FrameCapture? capture)
        {
            try
            {
                capture?.Dispose();
            }
            catch (Exception ex)
            {
                Log.Default.Write("ScopeMonitorTool: releasing failed", ex);
            }
            capture = null;
        }

        public void Dispose() => _ = cancellation.CancelAsync();
    }
}
