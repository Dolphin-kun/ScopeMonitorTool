using System.Windows.Media;

namespace ScopeMonitorTool.Models.Common
{
    internal class DrawingHelper
    {
        public static void DrawLine(byte[] pixels, int width, int height, double x0, double y0, double x1, double y1, Color color)
        {
            bool steep = Math.Abs(y1 - y0) > Math.Abs(x1 - x0);
            if (steep)
            {
                (x0, y0) = (y0, x0);
                (x1, y1) = (y1, x1);
            }
            if (x0 > x1)
            {
                (x0, x1) = (x1, x0);
                (y0, y1) = (y1, y0);
            }

            double dx = x1 - x0;
            double dy = y1 - y0;
            double gradient = dx == 0 ? 1 : dy / dx;

            double y = y0;

            for (int x = (int)Math.Round(x0); x <= (int)Math.Round(x1); x++)
            {
                int yInt = (int)Math.Floor(y);
                double frac = y - yInt;

                Plot(pixels, width, height, steep, x, yInt, color, 1 - frac);
                Plot(pixels, width, height, steep, x, yInt + 1, color, frac);

                y += gradient;
            }
        }

        public static void DrawVerticalLine(byte[] pixels, int width, int height, int x, Color color)
        {
            if (x < 0 || x >= width) return;

            int stride = width * 4;
            float srcA = color.A / 255f;
            float srcR = color.R / 255f;
            float srcG = color.G / 255f;
            float srcB = color.B / 255f;

            for (int y = 0; y < height; y++)
            {
                int index = y * stride + x * 4;
                BlendPixel(pixels, index, srcA, srcR, srcG, srcB);
            }
        }

        public static void DrawHorizontalLine(byte[] pixels, int width, int height, int y, Color color)
        {
            if (y < 0 || y >= height) return;

            int stride = width * 4;
            float srcA = color.A / 255f;
            float srcR = color.R / 255f;
            float srcG = color.G / 255f;
            float srcB = color.B / 255f;

            for (int x = 0; x < width; x++)
            {
                int index = y * stride + x * 4;
                BlendPixel(pixels, index, srcA, srcR, srcG, srcB);
            }
        }

        static void Plot(byte[] pixels, int width, int height, bool steep, int x, int y, Color c, double alpha)
        {
            if (steep) (x, y) = (y, x);
            if (x < 0 || x >= width || y < 0 || y >= height) return;

            int idx = (y * width + x) * 4;
            byte a = (byte)(c.A * alpha);
            BlendPixel(pixels, idx, a / 255f, c.R / 255f, c.G / 255f, c.B / 255f);
        }

        private static void BlendPixel(byte[] pixels, int index, float srcA, float srcR, float srcG, float srcB)
        {
            float dstA = pixels[index + 3] / 255f;
            float dstR = pixels[index + 2] / 255f;
            float dstG = pixels[index + 1] / 255f;
            float dstB = pixels[index + 0] / 255f;

            float outA = srcA + dstA * (1 - srcA);

            if (outA > 0)
            {
                pixels[index + 2] = (byte)((srcR * srcA + dstR * dstA * (1 - srcA)) / outA * 255);
                pixels[index + 1] = (byte)((srcG * srcA + dstG * dstA * (1 - srcA)) / outA * 255);
                pixels[index + 0] = (byte)((srcB * srcA + dstB * dstA * (1 - srcA)) / outA * 255);
                pixels[index + 3] = (byte)(outA * 255);
            }
        }
    }
}
