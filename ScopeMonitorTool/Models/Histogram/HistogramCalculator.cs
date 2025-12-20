using System.Windows.Media.Imaging;

namespace ScopeMonitorTool.Models.Histogram
{
    internal class HistogramCalculator
    {
        public static void Calculate(BitmapSource bitmap, ref byte[]? buffer, HistogramData data)
        {
            int width = bitmap.PixelWidth;
            int height = bitmap.PixelHeight;
            int stride = width * 4;
            int size = height * stride;

            if (buffer == null || buffer.Length < size)
                buffer = new byte[size];

            bitmap.CopyPixels(buffer, stride, 0);

            data.Clear();

            for (int i = 0; i < size; i += 4)
            {
                if (buffer[i + 3] == 0) continue;

                data.B[buffer[i + 0]]++;
                data.G[buffer[i + 1]]++;
                data.R[buffer[i + 2]]++;
            }
        }
    }
}
