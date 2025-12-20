using ScopeMonitorTool.Models.Histogram;
using ScopeMonitorTool.Models.Parade;
using ScopeMonitorTool.Models.Vectorscope;
using System.ComponentModel;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.Player.Video;
using YukkuriMovieMaker.Plugin;
using YukkuriMovieMaker.Project;
using YukkuriMovieMaker.Project.Items;

namespace ScopeMonitorTool.ViewModel
{
    internal class ScopeMonitorViewModel : Bindable, ITimelineToolViewModel, IDisposable
    {
        private Timeline? timeline;
        private Scene? scene;
        private IItem? selectedItem;

        private BitmapSource? previewImage;
        public BitmapSource? PreviewImage { get => previewImage; set => Set(ref previewImage, value); }

        private WriteableBitmap? histogramImage;
        public WriteableBitmap? HistogramImage { get => histogramImage; set => Set(ref histogramImage, value); }

        private WriteableBitmap? paradeImage;
        public WriteableBitmap? ParadeImage { get => paradeImage; set => Set(ref paradeImage, value); }

        private WriteableBitmap? vectorscopeImage;
        public WriteableBitmap? VectorscopeImage { get => vectorscopeImage; set => Set(ref vectorscopeImage, value); }

        private Task? renderTask;
        private CancellationTokenSource? cts;
        private readonly Lock lockObj = new();
        private double requestedFrame = -1;
        private double currentFps = 60;

        private readonly HistogramGenerator histogramGenerator = new();
        private readonly ParadeGenerator paradeGenerator = new();
        private readonly VectorscopeGenerator vectorscopeGenerator = new();
        private readonly HistogramData histogramData = new();
        private readonly ParadeData paradeData = new();
        private readonly VectorscopeData vectorscopeData = new();

        public void SetTimelineToolInfo(TimelineToolInfo info)
        {
            Dispose();

            timeline = info.Timeline;
            scene = info.Scenes.AllScenes.FirstOrDefault(s => s.Timeline == timeline);

            if (timeline != null)
            {
                timeline.PropertyChanged += Timeline_PropertyChanged;
            }

            if (scene != null)
            {
                currentFps = scene.FPS;

                cts = new CancellationTokenSource();
                renderTask = Task.Run(() => RenderWorkerLoop(scene, cts.Token));

                RequestUpdate();
            }
        }

        private void Timeline_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(Timeline.CurrentFrame) || e.PropertyName == nameof(Timeline.Length))
            {
                RequestUpdate();
            }

            if (e.PropertyName == nameof(Timeline.SelectedItem) || e.PropertyName == nameof(Timeline.SelectedItems))
            {
                UpdateSelectedItems();
            }
        }

        private void UpdateSelectedItems()
        {
            if (selectedItem != null)
            {
                selectedItem.UndoRedoCommandCreated -= SelectedItem_UndoRedoCommandCreated;
            }

            selectedItem = timeline?.SelectedItem;

            if (selectedItem != null)
            {
                selectedItem.UndoRedoCommandCreated += SelectedItem_UndoRedoCommandCreated;
            }
        }

        private void SelectedItem_UndoRedoCommandCreated(object? sender, EventArgs e)
        {
            RequestUpdate();
        }

        private void RequestUpdate()
        {
            if (timeline == null) return;

            lock (lockObj)
            {
                requestedFrame = timeline.CurrentFrame;
            }
        }

        private void RenderWorkerLoop(Scene targetScene, CancellationToken token)
        {
            ITimelineSourceAndDevices? source = null;

            byte[]? pixelBuffer = null;
            try
            {
                if (!targetScene.TryCreateVideoSource(out source))
                {
                    return;
                }

                while (!token.IsCancellationRequested)
                {
                    double frameToRender = -1;

                    lock (lockObj)
                    {
                        if (requestedFrame != -1)
                        {
                            frameToRender = requestedFrame;
                            requestedFrame = -1;
                        }
                    }

                    if (frameToRender == -1)
                    {
                        Thread.Sleep(10);
                        continue;
                    }

                    try
                    {
                        var time = TimeSpan.FromSeconds(frameToRender / currentFps);
                        source.Update(time, TimelineSourceUsage.Paused);

                        var bitmap = source.RenderBitmapSource();

                        if (bitmap != null)
                        {
                            bitmap.Freeze();

                            HistogramCalculator.Calculate(bitmap, ref pixelBuffer, histogramData);
                            ParadeCalculator.Calculate(bitmap, ref pixelBuffer, paradeData);
                            VectorscopeCalculator.Calculate(bitmap, ref pixelBuffer, vectorscopeData);

                            var histogramBitmap = histogramGenerator.CreateHistogramBitmap(histogramData);
                            var paradeBitmap = paradeGenerator.CreateParadeBitmap(paradeData);
                            var vectorscopeBitmap = vectorscopeGenerator.CreateVectorscopeBitmap(vectorscopeData);

                            Application.Current.Dispatcher.Invoke(() =>
                            {
                                PreviewImage = bitmap;
                                HistogramImage = histogramBitmap;
                                ParadeImage = paradeBitmap;
                                VectorscopeImage = vectorscopeBitmap;
                            }, DispatcherPriority.Background, token);
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine(ex);
                    }
                }
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                source?.Dispose();
            }
        }

        private void DisposeTimelineEvents()
        {
            if (timeline != null)
            {
                timeline.PropertyChanged -= Timeline_PropertyChanged;
                timeline = null;
            }
        }

        public void Dispose()
        {
            if (cts != null)
            {
                cts.Cancel();
                cts.Dispose();
                cts = null;
            }

            if (selectedItem != null)
            {
                selectedItem.UndoRedoCommandCreated -= SelectedItem_UndoRedoCommandCreated;
                selectedItem = null;
            }

            DisposeTimelineEvents();
        }
    }
}