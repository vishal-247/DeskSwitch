using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace DeskSwitch
{
    internal static class IconFactory
    {
        public static Icon CreateTrayIcon(bool active)
        {
            const int size = 32;
            using (Bitmap bmp = new Bitmap(size, size))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                Color bgStart = active ? Color.FromArgb(0, 120, 212) : Color.FromArgb(95, 102, 112);
                Color bgEnd = active ? Color.FromArgb(0, 90, 180) : Color.FromArgb(68, 74, 82);

                using (GraphicsPath bgPath = CreateRoundedRect(1, 1, 30, 30, 7))
                using (LinearGradientBrush bgBrush = new LinearGradientBrush(
                    new Rectangle(0, 0, size, size), bgStart, bgEnd, LinearGradientMode.ForwardDiagonal))
                {
                    g.FillPath(bgBrush, bgPath);
                }

                // Two side-by-side virtual desktop tiles
                Color leftPane = active ? Color.FromArgb(245, 255, 255, 255) : Color.FromArgb(190, 230, 230, 230);
                Color rightPane = active ? Color.FromArgb(160, 255, 255, 255) : Color.FromArgb(120, 210, 210, 210);

                using (GraphicsPath p1 = CreateRoundedRect(5, 7, 10, 12, 2))
                using (SolidBrush b1 = new SolidBrush(leftPane))
                {
                    g.FillPath(b1, p1);
                }

                using (GraphicsPath p2 = CreateRoundedRect(17, 7, 10, 12, 2))
                using (SolidBrush b2 = new SolidBrush(rightPane))
                {
                    g.FillPath(b2, p2);
                }

                // Bottom swipe arrow (active) or pause bars (paused)
                if (active)
                {
                    using (Pen pen = new Pen(Color.White, 2.2f))
                    {
                        pen.StartCap = LineCap.Round;
                        pen.EndCap = LineCap.Round;
                        pen.LineJoin = LineJoin.Round;

                        g.DrawLine(pen, 8, 24, 24, 24);
                        g.DrawLine(pen, 11, 21, 8, 24);
                        g.DrawLine(pen, 11, 27, 8, 24);
                        g.DrawLine(pen, 21, 21, 24, 24);
                        g.DrawLine(pen, 21, 27, 24, 24);
                    }
                }
                else
                {
                    using (SolidBrush pauseBrush = new SolidBrush(Color.White))
                    {
                        g.FillRectangle(pauseBrush, 12, 21, 3, 6);
                        g.FillRectangle(pauseBrush, 17, 21, 3, 6);
                    }
                }

                IntPtr hIcon = bmp.GetHicon();
                try
                {
                    using (Icon temp = Icon.FromHandle(hIcon))
                    {
                        return (Icon)temp.Clone();
                    }
                }
                finally
                {
                    NativeMethods.DestroyIcon(hIcon);
                }
            }
        }

        private static GraphicsPath CreateRoundedRect(int x, int y, int width, int height, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;
            Rectangle arc = new Rectangle(x, y, diameter, diameter);

            path.AddArc(arc, 180, 90);
            arc.X = x + width - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = y + height - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = x;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();

            return path;
        }
    }
}
