using ScopeMonitorTool.Models.Common;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ScopeMonitorTool.Models.Vectorscope
{
    internal class VectorscopeGenerator
    {
        private readonly byte[] pixels = new byte[256 * 256 * 4];

        public WriteableBitmap CreateVectorscopeBitmap(VectorscopeData data)
        {
            Array.Clear(pixels, 0, pixels.Length);

            var orange = Color.FromArgb(100, 255, 165, 0);
            DrawGuide(orange);

            int maxDensity = 1;
            foreach (var d in data.Density) if (d > maxDensity) maxDensity = d;
            double logMax = Math.Log(maxDensity + 1);

            float waveR = 0 / 255f;
            float waveG = 150 / 255f;
            float waveB = 0 / 255f;

            for (int x = 0; x < 256; x++)
            {
                for (int y = 0; y < 256; y++)
                {
                    int d = data.Density[x, y];
                    if (d == 0) continue;

                    double intensity = Math.Pow(Math.Log(d + 1) / logMax, 0.5);
                    int index = (y * 256 + x) * 4;

                    float srcA = (float)intensity;
                    float dstB = pixels[index + 0] / 255f;
                    float dstG = pixels[index + 1] / 255f;
                    float dstR = pixels[index + 2] / 255f;
                    float dstA = pixels[index + 3] / 255f;

                    float outA = srcA + dstA * (1 - srcA);

                    if (outA > 0)
                    {
                        float outR = (waveR * srcA + dstR * dstA * (1 - srcA)) / outA;
                        float outG = (waveG * srcA + dstG * dstA * (1 - srcA)) / outA;
                        float outB = (waveB * srcA + dstB * dstA * (1 - srcA)) / outA;

                        pixels[index + 0] = (byte)(outB * 255);
                        pixels[index + 1] = (byte)(outG * 255);
                        pixels[index + 2] = (byte)(outR * 255);
                        pixels[index + 3] = (byte)(outA * 255);
                    }
                }
            }

            var wb = new WriteableBitmap(256, 256, 96, 96, PixelFormats.Bgra32, null);
            wb.WritePixels(new Int32Rect(0, 0, 256, 256), pixels, 256 * 4, 0);
            wb.Freeze();
            return wb;
        }

        private void DrawGuide(Color color)
        {
            const int crossRadius = 120;
            DrawingHelper.DrawLine(pixels, 256, 256, 128 - crossRadius, 128, 128 + crossRadius, 128, color);
            DrawingHelper.DrawLine(pixels, 256, 256, 128, 128 - crossRadius, 128, 128 + crossRadius, color);

            const double targetRadius = 135.0;
            DrawLineToTarget(167, targetRadius, color); // Yl
            DrawLineToTarget(104, targetRadius, color); // R
            DrawLineToTarget(61, targetRadius, color);  // Mg
            DrawLineToTarget(347, targetRadius, color); // B
            DrawLineToTarget(283, targetRadius, color); // Cy
            DrawLineToTarget(241, targetRadius, color); // G
        }

        private void DrawLineToTarget(double degree, double r, Color color)
        {
            double radian = degree * Math.PI / 180.0;
            int endX = 128 + (int)(r * Math.Cos(radian));
            int endY = 128 - (int)(r * Math.Sin(radian));

            DrawingHelper.DrawLine(pixels, 256, 256, 128, 128, endX, endY, color);
        }
    }
}
