using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace HappProxyGuard
{
    internal static class Theme
    {
        public static readonly Color BackgroundTop = Color.FromArgb(8, 13, 25);
        public static readonly Color BackgroundBottom = Color.FromArgb(15, 24, 42);
        public static readonly Color Panel = Color.FromArgb(17, 27, 44);
        public static readonly Color PanelAlt = Color.FromArgb(22, 34, 54);
        public static readonly Color Border = Color.FromArgb(33, 48, 72);
        public static readonly Color Text = Color.FromArgb(241, 245, 249);
        public static readonly Color Muted = Color.FromArgb(148, 163, 184);
        public static readonly Color Accent = Color.FromArgb(62, 230, 255);
        public static readonly Color AccentHover = Color.FromArgb(122, 241, 255);
        public static readonly Color AccentPressed = Color.FromArgb(34, 186, 214);
        public static readonly Color Success = Color.FromArgb(34, 197, 94);
        public static readonly Color Warning = Color.FromArgb(245, 158, 11);
        public static readonly Color Danger = Color.FromArgb(239, 68, 68);
        public static readonly Color PrimaryText = Color.FromArgb(6, 18, 30);
        public static readonly Color ButtonDark = Color.FromArgb(25, 38, 60);
        public static readonly Color ButtonDarkHover = Color.FromArgb(35, 53, 82);
        public static readonly Color ButtonDarkPressed = Color.FromArgb(19, 30, 48);

        public static Color ColorForKind(GuardStatusKind kind)
        {
            switch (kind)
            {
                case GuardStatusKind.Ok:
                    return Success;
                case GuardStatusKind.OtherProxy:
                    return Warning;
                case GuardStatusKind.Attention:
                    return Warning;
                default:
                    return Danger;
            }
        }

        public static Font Font(float size, FontStyle style)
        {
            return new Font("Segoe UI", size, style, GraphicsUnit.Point);
        }

        public static Font Font(float size)
        {
            return Font(size, FontStyle.Regular);
        }

        public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (radius <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            int d = radius * 2;
            if (d > bounds.Width) d = bounds.Width;
            if (d > bounds.Height) d = bounds.Height;
            if (d <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
