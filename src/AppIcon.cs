using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace HappProxyGuard
{
    internal static class AppIcon
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon(IntPtr hIcon);

        public static Icon CreateStatusIcon(Color color)
        {
            using (Bitmap bitmap = new Bitmap(32, 32))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.Clear(Color.Transparent);
                    using (SolidBrush shadow = new SolidBrush(Color.FromArgb(80, 0, 0, 0)))
                    {
                        graphics.FillEllipse(shadow, 2, 3, 28, 28);
                    }
                    using (SolidBrush fill = new SolidBrush(color))
                    {
                        graphics.FillEllipse(fill, 2, 1, 28, 28);
                    }
                    using (Pen ring = new Pen(Color.FromArgb(220, 255, 255, 255), 1.5f))
                    {
                        graphics.DrawEllipse(ring, 4.5f, 3.5f, 23, 23);
                    }
                    using (Font font = new Font("Segoe UI", 16f, FontStyle.Bold, GraphicsUnit.Pixel))
                    using (StringFormat format = new StringFormat())
                    {
                        format.Alignment = StringAlignment.Center;
                        format.LineAlignment = StringAlignment.Center;
                        graphics.DrawString("P", font, Brushes.White, new RectangleF(0, 0, 32, 31), format);
                    }
                }

                IntPtr handle = bitmap.GetHicon();
                try
                {
                    return (Icon)Icon.FromHandle(handle).Clone();
                }
                finally
                {
                    DestroyIcon(handle);
                }
            }
        }
    }
}
