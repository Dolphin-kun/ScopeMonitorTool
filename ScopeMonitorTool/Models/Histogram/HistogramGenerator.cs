using ScopeMonitorTool.Models.Common;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ScopeMonitorTool.Models.Histogram
{
    internal class HistogramGenerator
    {
        private const int Width = 256;
        private const int Height = 100;
        private readonly long[] rSmooth = new long[256];
        private readonly long[] gSmooth = new long[256];
        private readonly long[] bSmooth = new long[256];
        private readonly byte[] pixels = new byte[Height * Width * 4];

        public WriteableBitmap CreateHistogramBitmap(HistogramData data)
        {
            Smooth5(data.R, rSmooth);
            Smooth5(data.G, gSmooth);
            Smooth5(data.B, bSmooth);

            long maxVal = 1;
            for (int i = 0; i < 256; i++)
            {
                maxVal = Math.Max(maxVal, rSmooth[i]);
                maxVal = Math.Max(maxVal, gSmooth[i]);
                maxVal = Math.Max(maxVal, bSmooth[i]);
            }

            Array.Clear(pixels, 0, pixels.Length);

            var orange = Color.FromArgb(100, 255, 165, 0);
            double step = 255.0 / 10.0;
            for (int i = 0; i <= 10; i++)
            {
                int x = (int)Math.Round(i * step);
                if (x > 255) x = 255;
                DrawingHelper.DrawVerticalLine(pixels, Width, Height, x, orange);
            }

            int stride = Width * 4;
            for (int x = 0; x < 256; x++)
            {
                int rY = (int)(rSmooth[x] * Height / (double)maxVal);
                int gY = (int)(gSmooth[x] * Height / (double)maxVal);
                int bY = (int)(bSmooth[x] * Height / (double)maxVal);

                DrawVerticalLine(pixels, stride, Height, x, rY, Colors.Red);
                DrawVerticalLine(pixels, stride, Height, x, gY, Colors.Lime);
                DrawVerticalLine(pixels, stride, Height, x, bY, Colors.Cyan);
            }

            var wb = new WriteableBitmap(Width, Height, 96, 96, PixelFormats.Bgra32, null);
            wb.WritePixels(new Int32Rect(0, 0, Width, Height), pixels, stride, 0);
            wb.Freeze();
            return wb;
        }

        private static void DrawVerticalLine(byte[] pixels, int stride, int height, int x, int valueHeight, Color color)
        {
            for (int y = 0; y < valueHeight; y++)
            {
                int py = height - 1 - y;
                int index = py * stride + x * 4;

                pixels[index + 0] = (byte)Math.Min(255, pixels[index + 0] + color.B);
                pixels[index + 1] = (byte)Math.Min(255, pixels[index + 1] + color.G);
                pixels[index + 2] = (byte)Math.Min(255, pixels[index + 2] + color.R);
                pixels[index + 3] = 255;
            }
        }

        private static void Smooth5(long[] src, long[] dst)
        {
            int len = src.Length;
            for (int i = 0; i < len; i++)
            {
                long sum = 0;
                int weight = 0;
                if (i > 1) { sum += src[i - 2] * 1; weight += 1; }
                if (i > 0) { sum += src[i - 1] * 2; weight += 2; }
                sum += src[i] * 3; weight += 3;
                if (i < len - 1) { sum += src[i + 1] * 2; weight += 2; }
                if (i < len - 2) { sum += src[i + 2] * 1; weight += 1; }
                dst[i] = sum / weight;
            }
        }
    }
}
