using System.Windows.Media.Imaging;

namespace ScopeMonitorTool.Models.Parade
{
    internal class ParadeCalculator
    {
        public static void Calculate(BitmapSource bitmap, ref byte[]? buffer, ParadeData data)
        {
            int srcW = bitmap.PixelWidth;
            int srcH = bitmap.PixelHeight;
            int stride = srcW * 4;

            if (buffer == null || buffer.Length < srcH * stride)
                buffer = new byte[srcH * stride];

            bitmap.CopyPixels(buffer, stride, 0);
            data.Clear();

            for (int y = 0; y < srcH; y++)
            {
                int rowOffset = y * stride;
                for (int x = 0; x < srcW; x++)
                {
                    int i = rowOffset + x * 4;
                    if (buffer[i + 3] == 0) continue;

                    int dx = x * ParadeData.ChannelWidth / srcW;

                    data.BDensity[dx, 255 - buffer[i + 0]]++;
                    data.GDensity[dx, 255 - buffer[i + 1]]++;
                    data.RDensity[dx, 255 - buffer[i + 2]]++;
                }
            }
        }
    }
}
