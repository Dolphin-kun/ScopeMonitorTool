using System.Windows.Media.Imaging;

namespace ScopeMonitorTool.Models.Vectorscope
{
    internal class VectorscopeCalculator
    {
        public static void Calculate(BitmapSource bitmap, ref byte[]? buffer, VectorscopeData data)
        {
            int srcW = bitmap.PixelWidth;
            int srcH = bitmap.PixelHeight;
            int stride = srcW * 4;

            if (buffer == null || buffer.Length < srcH * stride)
                buffer = new byte[srcH * stride];

            bitmap.CopyPixels(buffer, stride, 0);
            data.Clear();

            for (int i = 0; i < buffer.Length; i += 4)
            {
                if (buffer[i + 3] == 0) continue;

                byte b = buffer[i + 0];
                byte g = buffer[i + 1];
                byte r = buffer[i + 2];

                double cb = -0.1687 * r - 0.3313 * g + 0.5000 * b + 128;
                double cr = 0.5000 * r - 0.4187 * g - 0.0813 * b + 128;

                int x = (int)cb;
                int y = (int)(255 - cr);

                if (x >= 0 && x < 256 && y >= 0 && y < 256)
                {
                    data.Density[x, y]++;
                }
            }
        }
    }
}
