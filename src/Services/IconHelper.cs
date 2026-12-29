using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace AlarmSholat.Services
{
    public static class IconHelper
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool DestroyIcon(IntPtr handle);

        public static Icon CreateTrayIcon()
        {
            return CreateCrescentIcon(32);
        }

        public static Icon CreateAppIcon()
        {
            return CreateCrescentIcon(64);
        }

        private static Icon CreateCrescentIcon(int size)
        {
            using (Bitmap bmp = new Bitmap(size, size))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.Clear(Color.Transparent);

                    float pad = size * 0.04f;
                    float d = size - pad * 2f;

                    // Dark emerald circular/squircle badge
                    using (GraphicsPath bgPath = CreateRoundedRect(new RectangleF(pad, pad, d, d), size * 0.24f))
                    using (LinearGradientBrush bgBrush = new LinearGradientBrush(
                        new RectangleF(0, 0, size, size),
                        Color.FromArgb(16, 185, 129),   // #10B981
                        Color.FromArgb(6, 78, 59),      // #064E3B
                        LinearGradientMode.ForwardDiagonal))
                    {
                        g.FillPath(bgBrush, bgPath);
                    }

                    // Subtle golden rim
                    using (GraphicsPath borderPath = CreateRoundedRect(new RectangleF(pad + 0.5f, pad + 0.5f, d - 1f, d - 1f), size * 0.23f))
                    using (Pen borderPen = new Pen(Color.FromArgb(110, 245, 158, 11), Math.Max(1f, size * 0.04f)))
                    {
                        g.DrawPath(borderPen, borderPath);
                    }

                    // Crescent moon (golden amber) using Region exclusion
                    float moonSize = size * 0.58f;
                    float moonX = size * 0.19f;
                    float moonY = size * 0.21f;

                    using (GraphicsPath outer = new GraphicsPath())
                    using (GraphicsPath inner = new GraphicsPath())
                    {
                        outer.AddEllipse(moonX, moonY, moonSize, moonSize);
                        inner.AddEllipse(moonX + moonSize * 0.28f, moonY - moonSize * 0.08f, moonSize * 0.88f, moonSize * 0.90f);

                        using (Region moonRegion = new Region(outer))
                        {
                            moonRegion.Exclude(inner);
                            using (SolidBrush goldBrush = new SolidBrush(Color.FromArgb(251, 191, 36))) // #FBBF24
                            {
                                g.FillRegion(goldBrush, moonRegion);
                            }
                        }
                    }

                    // 4-point small star
                    float cx = size * 0.67f;
                    float cy = size * 0.34f;
                    float rOuter = size * 0.12f;
                    float rInner = size * 0.042f;
                    PointF[] starPts = new PointF[8];
                    for (int i = 0; i < 8; i++)
                    {
                        double angle = (i * Math.PI / 4.0) - (Math.PI / 2.0);
                        float r = (i % 2 == 0) ? rOuter : rInner;
                        starPts[i] = new PointF(cx + (float)(Math.Cos(angle) * r), cy + (float)(Math.Sin(angle) * r));
                    }
                    using (SolidBrush starBrush = new SolidBrush(Color.FromArgb(254, 243, 199))) // #FEF3C7
                    {
                        g.FillPolygon(starBrush, starPts);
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
                    DestroyIcon(hIcon);
                }
            }
        }

        public static GraphicsPath CreateRoundedRect(RectangleF bounds, float radius)
        {
            float diameter = radius * 2f;
            GraphicsPath path = new GraphicsPath();
            if (radius <= 0f)
            {
                path.AddRectangle(bounds);
                return path;
            }

            RectangleF arc = new RectangleF(bounds.Location, new SizeF(diameter, diameter));
            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
