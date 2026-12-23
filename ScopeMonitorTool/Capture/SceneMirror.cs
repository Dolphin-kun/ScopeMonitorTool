using YukkuriMovieMaker.Project;

namespace ScopeMonitorTool.Capture
{
    internal sealed class SceneMirror : IDisposable
    {
        private readonly Timeline original;
        private readonly Scenes originalScenes;
        private readonly Timeline timeline;
        private readonly Scenes scenes = new(isUndoEnabled: false);
        private object? syncedTimelines;

        public Scene Scene { get; }

        public SceneMirror(Timeline original, Scenes originalScenes)
        {
            this.original = original;
            this.originalScenes = originalScenes;

            var info = original.VideoInfo;
            timeline = new Timeline(original.Name, info.Width, info.Height, info.FPS, info.Hz, new TimelineVerticalLine());
            Scene = new Scene(timeline, scenes, []);
            Sync();
        }

        public void Sync()
        {
            var info = original.VideoInfo;
            timeline.VideoInfo.Width = info.Width;
            timeline.VideoInfo.Height = info.Height;
            timeline.VideoInfo.FPS = info.FPS;
            timeline.VideoInfo.Hz = info.Hz;
            timeline.VideoInfo.BackgroundColor = info.BackgroundColor;

            if (!ReferenceEquals(timeline.LayerSettings.Items, original.LayerSettings.Items))
                timeline.LayerSettings.CopyFrom(original.LayerSettings);
            if (!ReferenceEquals(timeline.Items, original.Items))
                timeline.Items = original.Items;
            timeline.RefreshTimelineLengthAndMaxLayer();

            var timelines = originalScenes.Timelines;
            if (!ReferenceEquals(syncedTimelines, timelines))
            {
                syncedTimelines = timelines;
                scenes.Timelines = [timeline, .. timelines];
            }
        }

        public void Dispose() => timeline.Items = [];
    }
}
