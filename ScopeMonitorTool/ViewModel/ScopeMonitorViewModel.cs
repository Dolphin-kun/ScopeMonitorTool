using System.ComponentModel;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using ScopeMonitorTool.Capture;
using ScopeMonitorTool.Scopes;
using ScopeMonitorTool.Settings;
using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.Plugin;
using YukkuriMovieMaker.Project;

namespace ScopeMonitorTool.ViewModel
{
    internal class ScopeMonitorViewModel : Bindable, ITimelineToolViewModel, IDisposable
    {
        private readonly Dispatcher dispatcher = Dispatcher.CurrentDispatcher;
        private TimelineToolInfo? info;
        private ScopeWorker? worker;
        private ScopeTab selectedTab;
        private BitmapSource? scopeImage;
        private bool isVisible;

        public IReadOnlyList<ScopeTab> Tabs { get; } =
        [
            CreateTab("Histogram", new HistogramScope()),
            CreateTab("Waveform", WaveformScope.CreateLuma()),
            CreateTab("RgbWaveform", WaveformScope.CreateRgb()),
            CreateTab("Parade", WaveformScope.CreateParade()),
            CreateTab("Vectorscope", new VectorscopeScope()),
            CreateTab("FalseColor", new FalseColorScope()),
        ];

        public ScopeTab SelectedTab
        {
            get => selectedTab;
            set
            {
                if (value is null || !Set(ref selectedTab, value))
                    return;
                ScopeImage = null;
                worker?.SetScope(selectedTab.Scope);
            }
        }

        public BitmapSource? ScopeImage
        {
            get => scopeImage;
            private set => Set(ref scopeImage, value);
        }

        public bool IsVisible
        {
            get => isVisible;
            set
            {
                if (Set(ref isVisible, value))
                    Restart();
            }
        }

        public ScopeMonitorViewModel()
        {
            selectedTab = Tabs.First(tab => tab.IsVisible);
            UpdateCanToggle();
            foreach (var tab in Tabs)
                tab.PropertyChanged += Tab_PropertyChanged;
        }

        public void SetTimelineToolInfo(TimelineToolInfo info)
        {
            Stop();
            this.info = info;
            Restart();
        }

        private void Restart()
        {
            Stop();
            if (!IsVisible
                || info is not { Timeline: { } timeline, Scenes: { } scenes, UndoRedoManager: { } undoRedoManager })
            {
                return;
            }

            timeline.PropertyChanged += Timeline_PropertyChanged;
            undoRedoManager.UndoRedoCommandCreated += UndoRedoManager_Changed;
            undoRedoManager.Undoed += UndoRedoManager_Changed;
            undoRedoManager.Redoed += UndoRedoManager_Changed;
            worker = new ScopeWorker(timeline, scenes, selectedTab.Scope, Worker_Rendered);
        }

        private void Stop()
        {
            if (worker is null || info is null)
                return;

            info.Timeline.PropertyChanged -= Timeline_PropertyChanged;
            info.UndoRedoManager.UndoRedoCommandCreated -= UndoRedoManager_Changed;
            info.UndoRedoManager.Undoed -= UndoRedoManager_Changed;
            info.UndoRedoManager.Redoed -= UndoRedoManager_Changed;
            worker.Dispose();
            worker = null;
            ScopeImage = null;
        }

        private static ScopeTab CreateTab(string id, IScope scope) => new(id, scope, !ScopeMonitorSettings.Default.HiddenScopes.Contains(id));

        private void UpdateCanToggle()
        {
            var visibleTabs = Tabs.Where(tab => tab.IsVisible).ToArray();
            foreach (var tab in visibleTabs)
                tab.CanToggle = visibleTabs.Length > 1;
        }

        private void Tab_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != nameof(ScopeTab.IsVisible))
                return;

            UpdateCanToggle();
            if (!SelectedTab.IsVisible)
                SelectedTab = Tabs.First(tab => tab.IsVisible);
            ScopeMonitorSettings.Default.HiddenScopes = [.. Tabs.Where(tab => !tab.IsVisible).Select(tab => tab.Id)];
        }

        private void Timeline_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(Timeline.CurrentFrame))
                worker?.Request();
        }

        private void UndoRedoManager_Changed(object? sender, EventArgs e) => worker?.Request();

        private void Worker_Rendered(ScopeWorker sender, IScope scope, BitmapSource image)
        {
            dispatcher.BeginInvoke(DispatcherPriority.Background, () =>
            {
                if (sender == worker && scope == selectedTab.Scope)
                    ScopeImage = image;
            });
        }

        public void Dispose()
        {
            Stop();
            info = null;
        }
    }
}
