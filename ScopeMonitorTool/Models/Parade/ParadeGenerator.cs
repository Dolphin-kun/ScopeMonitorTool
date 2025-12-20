using ScopeMonitorTool.Models.Common;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ScopeMonitorTool.Models.Parade
{
    internal class ParadeGenerator
    {
        private const int TotalWidth = ParadeData.ChannelWidth * 3;
        private readonly byte[] pixels = new byte[TotalWidth * ParadeData.Height * 4];

        public WriteableBitmap CreateParadeBitmap(ParadeData data)
        {
            Array.Clear(pixels, 0, pixels.Length);
            int stride = TotalWidth * 4;

            var orange = Color.FromArgb(100, 255, 165, 0);
            for (int v = 0; v <= 1024; v += 128)
            {
                int y = 255 - (v / 4);
                if (y < 0) y = 0;
                DrawingHelper.DrawHorizontalLine(pixels, ParadeData.ChannelWidth * 3, ParadeData.Height, y, orange);
            }

            DrawChannel(data.RDensity, 0, 255, 0, 0, stride);
            DrawChannel(data.GDensity, ParadeData.ChannelWidth, 0, 255, 0, stride);
            DrawChannel(data.BDensity, ParadeData.ChannelWidth * 2, 0, 128, 255, stride);

            var wb = new WriteableBitmap(TotalWidth, ParadeData.Height, 96, 96, PixelFormats.Bgra32, null);
            wb.WritePixels(new Int32Rect(0, 0, TotalWidth, ParadeData.Height), pixels, stride, 0);
            wb.Freeze();
            return wb;
        }

        private void DrawChannel(int[,] density, int offsetX, byte r, byte g, byte b, int stride)
        {
            int maxDensity = 1;
            foreach (var d in density) if (d > maxDensity) maxDensity = d;

            double logMax = Math.Log(maxDensity + 1);

            for (int x = 0; x < ParadeData.ChannelWidth; x++)
            {
                for (int y = 0; y < ParadeData.Height; y++)
                {
                    int d = density[x, y];
                    if (d == 0) continue;

                    double intensity = Math.Pow(Math.Log(d + 1) / logMax, 0.5);

                    int px = offsetX + x;
                    int index = y * stride + px * 4;

                    pixels[index + 0] = (byte)(b * intensity);
                    pixels[index + 1] = (byte)(g * intensity);
                    pixels[index + 2] = (byte)(r * intensity);
                    pixels[index + 3] = 255;
                }
            }
        }
    }
}
