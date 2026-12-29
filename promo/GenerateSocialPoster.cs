using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

namespace AlarmSholat.Promo
{
    internal static class GenerateSocialPoster
    {
        private const int CanvasW = 1080;
        private const int CanvasH = 1350;

        private const string BgTajMahal = @"d:\Projects\AlarmSholat\assets\tajmahal_bg.jpg";
        private const string ShotMain = @"C:\Users\abdia\.gemini\antigravity\brain\f7564edb-714e-41ed-bc93-8c5b00de7377\.user_uploaded\media_1797634664729_963c8e9f.jpg";
        private const string OutputPath = @"d:\Projects\AlarmSholat\promo\poster-sosmed-alarm-sholat.png";
        private const string ArtifactOutputPath = @"C:\Users\abdia\.gemini\antigravity\brain\f7564edb-714e-41ed-bc93-8c5b00de7377\poster-sosmed-alarm-sholat.png";
        private const string DownloadUrl = "https://github.com/abdiansah/Alarm-Sholat";

        private static GraphicsPath RoundedRect(RectangleF rect, float radius)
        {
            float d = radius * 2f;
            GraphicsPath path = new GraphicsPath();
            if (radius <= 0f)
            {
                path.AddRectangle(rect);
                return path;
            }
            RectangleF arc = new RectangleF(rect.Location, new SizeF(d, d));
            path.AddArc(arc, 180, 90);
            arc.X = rect.Right - d;
            path.AddArc(arc, 270, 90);
            arc.Y = rect.Bottom - d;
            path.AddArc(arc, 0, 90);
            arc.X = rect.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static void FillRounded(Graphics g, RectangleF rect, float radius, Color fill)
        {
            using (GraphicsPath p = RoundedRect(rect, radius))
            using (SolidBrush br = new SolidBrush(fill))
            {
                g.FillPath(br, p);
            }
        }

        private static void DrawRounded(Graphics g, RectangleF rect, float radius, Color stroke, float width)
        {
            using (GraphicsPath p = RoundedRect(rect, radius))
            using (Pen pen = new Pen(stroke, width))
            {
                g.DrawPath(pen, p);
            }
        }

        private static void DrawShadow(Graphics g, RectangleF rect, float radius, int maxAlpha, int layers)
        {
            for (int i = layers; i >= 1; i--)
            {
                float spread = i * 3.0f;
                float dy = i * 2.4f;
                RectangleF sr = new RectangleF(rect.X - spread * 0.5f, rect.Y + dy, rect.Width + spread, rect.Height + spread * 0.5f);
                int alpha = Math.Max(5, maxAlpha / (i + 1));
                FillRounded(g, sr, radius + spread * 0.35f, Color.FromArgb(alpha, 4, 28, 52));
            }
        }

        private static void DrawCrescentBadge(Graphics g, RectangleF rect)
        {
            using (GraphicsPath bgPath = RoundedRect(rect, rect.Width * 0.24f))
            using (LinearGradientBrush bgBrush = new LinearGradientBrush(
                rect,
                Color.FromArgb(16, 185, 129),
                Color.FromArgb(4, 120, 87),
                LinearGradientMode.ForwardDiagonal))
            {
                g.FillPath(bgBrush, bgPath);
            }
            DrawRounded(g, rect, rect.Width * 0.24f, Color.FromArgb(220, 254, 240, 138), 2.2f);

            float size = rect.Width;
            float moonSize = size * 0.56f;
            float moonX = rect.X + size * 0.20f;
            float moonY = rect.Y + size * 0.22f;

            using (GraphicsPath outer = new GraphicsPath())
            using (GraphicsPath inner = new GraphicsPath())
            {
                outer.AddEllipse(moonX, moonY, moonSize, moonSize);
                inner.AddEllipse(moonX + moonSize * 0.28f, moonY - moonSize * 0.08f, moonSize * 0.88f, moonSize * 0.90f);
                using (Region r = new Region(outer))
                {
                    r.Exclude(inner);
                    using (SolidBrush gold = new SolidBrush(Color.FromArgb(254, 240, 138)))
                    {
                        g.FillRegion(gold, r);
                    }
                }
            }

            float cx = rect.X + size * 0.67f;
            float cy = rect.Y + size * 0.34f;
            float rOuter = size * 0.11f;
            float rInner = size * 0.04f;
            PointF[] pts = new PointF[8];
            for (int i = 0; i < 8; i++)
            {
                double ang = (i * Math.PI / 4.0) - (Math.PI / 2.0);
                float rad = (i % 2 == 0) ? rOuter : rInner;
                pts[i] = new PointF(cx + (float)(Math.Cos(ang) * rad), cy + (float)(Math.Sin(ang) * rad));
            }
            using (SolidBrush star = new SolidBrush(Color.White))
            {
                g.FillPolygon(star, pts);
            }
        }

        private static void DrawCenteredPill(Graphics g, RectangleF rect, string text, Font font, Color bg, Color border, Color fore)
        {
            FillRounded(g, rect, rect.Height / 2f, bg);
            if (border.A > 0) DrawRounded(g, rect, rect.Height / 2f, border, 1.5f);
            StringFormat sf = new StringFormat();
            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Center;
            using (SolidBrush br = new SolidBrush(fore))
            {
                g.DrawString(text, font, br, rect, sf);
            }
            sf.Dispose();
        }

        private static void DrawHighlightCard(Graphics g, RectangleF rect, string num, string title, string desc, Color accent, Font numFont, Font titleFont, Font descFont)
        {
            DrawShadow(g, rect, 18f, 34, 5);
            FillRounded(g, rect, 18f, Color.FromArgb(242, 255, 255, 255));
            DrawRounded(g, rect, 18f, Color.FromArgb(220, 224, 242, 254), 1.6f);

            // Soft left accent pill
            RectangleF bar = new RectangleF(rect.X, rect.Y + 20f, 7f, rect.Height - 40f);
            FillRounded(g, bar, 3.5f, accent);

            // Numbered rounded badge
            RectangleF badge = new RectangleF(rect.X + 22f, rect.Y + (rect.Height - 46f) / 2f, 46f, 46f);
            FillRounded(g, badge, 13f, accent);
            StringFormat sfC = new StringFormat();
            sfC.Alignment = StringAlignment.Center;
            sfC.LineAlignment = StringAlignment.Center;
            using (SolidBrush wb = new SolidBrush(Color.White))
            {
                g.DrawString(num, numFont, wb, badge, sfC);
            }
            sfC.Dispose();

            // Title + concise description
            float textX = rect.X + 84f;
            float textW = rect.Width - 102f;
            RectangleF tRect = new RectangleF(textX, rect.Y + 20f, textW, 34f);
            RectangleF dRect = new RectangleF(textX, rect.Y + 56f, textW, rect.Height - 66f);

            StringFormat sfL = new StringFormat();
            sfL.Alignment = StringAlignment.Near;
            sfL.LineAlignment = StringAlignment.Near;
            using (SolidBrush tb = new SolidBrush(Color.FromArgb(11, 59, 102)))
            {
                g.DrawString(title, titleFont, tb, tRect, sfL);
            }
            using (SolidBrush db = new SolidBrush(Color.FromArgb(51, 65, 85)))
            {
                g.DrawString(desc, descFont, db, dRect, sfL);
            }
            sfL.Dispose();
        }

        private static int Main()
        {
            string outDir = Path.GetDirectoryName(OutputPath);
            if (!Directory.Exists(outDir)) Directory.CreateDirectory(outDir);

            using (Bitmap bmp = new Bitmap(CanvasW, CanvasH, PixelFormat.Format32bppArgb))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                // 1. Rich Sky-Blue -> Ocean-Teal -> Emerald gradient backdrop
                using (LinearGradientBrush bg = new LinearGradientBrush(
                    new Rectangle(0, 0, CanvasW, CanvasH),
                    Color.FromArgb(12, 92, 148),
                    Color.FromArgb(5, 118, 86),
                    LinearGradientMode.ForwardDiagonal))
                {
                    ColorBlend cb = new ColorBlend(3);
                    cb.Colors = new Color[]
                    {
                        Color.FromArgb(12, 92, 148),
                        Color.FromArgb(10, 124, 134),
                        Color.FromArgb(5, 118, 86)
                    };
                    cb.Positions = new float[] { 0.0f, 0.50f, 1.0f };
                    bg.InterpolationColors = cb;
                    g.FillRectangle(bg, 0, 0, CanvasW, CanvasH);
                }

                // Subtle Taj Mahal atmospheric texture
                if (File.Exists(BgTajMahal))
                {
                    using (Image bgImg = Image.FromFile(BgTajMahal))
                    {
                        float sc = Math.Max((float)CanvasW / bgImg.Width, (float)CanvasH / bgImg.Height);
                        float dw = bgImg.Width * sc;
                        float dh = bgImg.Height * sc;
                        float dx = (CanvasW - dw) / 2f;
                        float dy = (CanvasH - dh) / 2f;
                        ColorMatrix cm = new ColorMatrix();
                        cm.Matrix33 = 0.14f;
                        using (ImageAttributes ia = new ImageAttributes())
                        {
                            ia.SetColorMatrix(cm, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                            g.DrawImage(bgImg, new Rectangle((int)dx, (int)dy, (int)dw, (int)dh), 0, 0, bgImg.Width, bgImg.Height, GraphicsUnit.Pixel, ia);
                        }
                    }
                }

                // Soft luminous radial highlight behind the single app screenshot
                using (SolidBrush halo = new SolidBrush(Color.FromArgb(38, 224, 242, 254)))
                {
                    g.FillEllipse(halo, -60, 290, 660, 740);
                }

                using (Font fTopPill = new Font("Segoe UI", 11.2f, FontStyle.Bold, GraphicsUnit.Point))
                using (Font fTitle = new Font("Segoe UI", 39f, FontStyle.Bold, GraphicsUnit.Point))
                using (Font fSub = new Font("Segoe UI", 14.5f, FontStyle.Regular, GraphicsUnit.Point))
                using (Font fNum = new Font("Segoe UI", 13.5f, FontStyle.Bold, GraphicsUnit.Point))
                using (Font fCardTitle = new Font("Segoe UI", 13.5f, FontStyle.Bold, GraphicsUnit.Point))
                using (Font fCardDesc = new Font("Segoe UI", 10.6f, FontStyle.Regular, GraphicsUnit.Point))
                using (Font fCtaHead = new Font("Segoe UI", 13.5f, FontStyle.Bold, GraphicsUnit.Point))
                using (Font fUrl = new Font("Segoe UI", 18.8f, FontStyle.Bold, GraphicsUnit.Point))
                using (Font fCtaSub = new Font("Segoe UI", 10.4f, FontStyle.Regular, GraphicsUnit.Point))
                {
                    StringFormat sfC = new StringFormat();
                    sfC.Alignment = StringAlignment.Center;
                    sfC.LineAlignment = StringAlignment.Center;

                    // 2. HEADER
                    DrawCenteredPill(
                        g,
                        new RectangleF((CanvasW - 392f) / 2f, 44f, 392f, 36f),
                        "GRATIS  \u2022  WINDOWS 11  \u2022  100% OFFLINE",
                        fTopPill,
                        Color.FromArgb(62, 255, 255, 255),
                        Color.FromArgb(165, 209, 250, 229),
                        Color.White);

                    float iconSize = 72f;
                    string titleStr = "ALARM SHOLAT";
                    SizeF tSize = g.MeasureString(titleStr, fTitle);
                    float groupW = iconSize + 18f + tSize.Width;
                    float groupX = (CanvasW - groupW) / 2f;
                    DrawCrescentBadge(g, new RectangleF(groupX, 102f, iconSize, iconSize));

                    using (SolidBrush sh = new SolidBrush(Color.FromArgb(75, 4, 28, 52)))
                    using (SolidBrush wh = new SolidBrush(Color.White))
                    {
                        g.DrawString(titleStr, fTitle, sh, groupX + iconSize + 20f, 103f);
                        g.DrawString(titleStr, fTitle, wh, groupX + iconSize + 18f, 100f);
                    }

                    using (SolidBrush sb = new SolidBrush(Color.FromArgb(224, 242, 254)))
                    {
                        g.DrawString(
                            "Pengingat Waktu Sholat Ringan & Modern di System Tray",
                            fSub,
                            sb,
                            new RectangleF(48, 188, CanvasW - 96, 38),
                            sfC);
                    }

                    // Thin crisp horizontal accent line
                    using (LinearGradientBrush line = new LinearGradientBrush(
                        new Rectangle(300, 238, 480, 3),
                        Color.FromArgb(0, 167, 243, 208),
                        Color.FromArgb(220, 167, 243, 208),
                        LinearGradientMode.Horizontal))
                    {
                        ColorBlend lcb = new ColorBlend(3);
                        lcb.Colors = new Color[]
                        {
                            Color.FromArgb(0, 255, 255, 255),
                            Color.FromArgb(180, 167, 243, 208),
                            Color.FromArgb(0, 255, 255, 255)
                        };
                        lcb.Positions = new float[] { 0.0f, 0.5f, 1.0f };
                        line.InterpolationColors = lcb;
                        g.FillRectangle(line, 300, 238, 480, 3);
                    }

                    // 3. CENTER SPLIT: SINGLE APP SCREENSHOT (LEFT) + 5 CLEAN CARDS (RIGHT)
                    RectangleF leftArea = new RectangleF(48f, 272f, 514f, 768f);
                    if (File.Exists(ShotMain))
                    {
                        using (Image img = Image.FromFile(ShotMain))
                        {
                            float pad = 11f;
                            float sc = Math.Min((leftArea.Width - pad * 2f) / img.Width, (leftArea.Height - pad * 2f) / img.Height);
                            float dw = img.Width * sc;
                            float dh = img.Height * sc;
                            float cx = leftArea.X + (leftArea.Width - (dw + pad * 2f)) / 2f;
                            float cy = leftArea.Y + (leftArea.Height - (dh + pad * 2f)) / 2f;

                            RectangleF frameRect = new RectangleF(cx, cy, dw + pad * 2f, dh + pad * 2f);
                            DrawShadow(g, frameRect, 20f, 70, 7);
                            FillRounded(g, frameRect, 20f, Color.FromArgb(245, 255, 255, 255));
                            DrawRounded(g, frameRect, 20f, Color.FromArgb(220, 186, 230, 253), 2f);

                            RectangleF imgRect = new RectangleF(cx + pad, cy + pad, dw, dh);
                            using (GraphicsPath clip = RoundedRect(imgRect, 12f))
                            {
                                Region prev = g.Clip;
                                g.SetClip(clip, CombineMode.Intersect);
                                g.DrawImage(img, imgRect);
                                g.Clip = prev;
                            }
                        }
                    }

                    // Right column: 5 crisp highlight cards evenly spanning 742px height
                    float rx = 584f;
                    float rw = 448f;
                    float rh = 132f;
                    float rgap = 18f;
                    float ry = 289f;

                    Color cGreen = Color.FromArgb(5, 150, 105);
                    Color cBlue = Color.FromArgb(2, 132, 199);
                    Color cTeal = Color.FromArgb(13, 148, 136);

                    DrawHighlightCard(g, new RectangleF(rx, ry + (rh + rgap) * 0, rw, rh), "01",
                        "Jadwal 100% Offline",
                        "226+ Kab/Kota di 38 provinsi (Kemenag RI, MUIS, JAKIM) + waktu Imsak & Dhuha.",
                        cGreen, fNum, fCardTitle, fCardDesc);

                    DrawHighlightCard(g, new RectangleF(rx, ry + (rh + rgap) * 1, rw, rh), "02",
                        "300+ Ayat, Hadits & Dzikir",
                        "Lengkap teks Arab, transliterasi Latin & terjemahan Indonesia (4 tema pilihan).",
                        cBlue, fNum, fCardTitle, fCardDesc);

                    DrawHighlightCard(g, new RectangleF(rx, ry + (rh + rgap) * 2, rw, rh), "03",
                        "Takbir & Adzan MP3 Kustom",
                        "Suara takbir bawaan tertanam, bisa ganti MP3 adzan sendiri + Snooze 5 Menit.",
                        cTeal, fNum, fCardTitle, fCardDesc);

                    DrawHighlightCard(g, new RectangleF(rx, ry + (rh + rgap) * 3, rw, rh), "04",
                        "Mode Hening & Hari Jumat",
                        "Bisukan 1 jam saat meeting/Zoom + pengingat Sholat Jumat & Surat Al-Kahfi.",
                        cGreen, fNum, fCardTitle, fCardDesc);

                    DrawHighlightCard(g, new RectangleF(rx, ry + (rh + rgap) * 4, rw, rh), "05",
                        "Ringan & Auto-Startup",
                        "Ukuran ~425 KB, bebas iklan, bebas flicker, installer 1 klik tanpa izin Admin.",
                        cBlue, fNum, fCardTitle, fCardDesc);

                    // 4. BOTTOM CTA FOOTER
                    RectangleF ctaCard = new RectangleF(48f, 1084f, CanvasW - 96f, 218f);
                    DrawShadow(g, ctaCard, 22f, 52, 6);
                    FillRounded(g, ctaCard, 22f, Color.FromArgb(46, 4, 34, 58));
                    DrawRounded(g, ctaCard, 22f, Color.FromArgb(145, 167, 243, 208), 1.8f);

                    using (SolidBrush mint = new SolidBrush(Color.FromArgb(209, 250, 229)))
                    {
                        g.DrawString("UNDUH GRATIS SEKARANG DI GITHUB", fCtaHead, mint, new RectangleF(ctaCard.X, ctaCard.Y + 22f, ctaCard.Width, 34f), sfC);
                    }

                    RectangleF urlPill = new RectangleF(ctaCard.X + 54f, ctaCard.Y + 72f, ctaCard.Width - 108f, 76f);
                    DrawShadow(g, urlPill, 38f, 34, 4);
                    FillRounded(g, urlPill, 38f, Color.White);
                    DrawRounded(g, urlPill, 38f, Color.FromArgb(186, 230, 253), 2f);

                    using (SolidBrush urlBr = new SolidBrush(Color.FromArgb(11, 59, 102)))
                    {
                        g.DrawString(DownloadUrl, fUrl, urlBr, urlPill, sfC);
                    }

                    using (SolidBrush footBr = new SolidBrush(Color.FromArgb(224, 242, 254)))
                    {
                        g.DrawString(
                            "Installer (AlarmSholat-Setup.exe) & Portabel (AlarmSholat.exe)  \u2022  Gratis & Open Source  \u2022  Windows 10/11",
                            fCtaSub,
                            footBr,
                            new RectangleF(ctaCard.X + 20f, ctaCard.Y + 162f, ctaCard.Width - 40f, 38f),
                            sfC);
                    }

                    sfC.Dispose();
                }

                bmp.Save(OutputPath, ImageFormat.Png);
                bmp.Save(ArtifactOutputPath, ImageFormat.Png);
            }

            FileInfo fi = new FileInfo(OutputPath);
            Console.WriteLine(string.Format("Social poster saved: {0} ({1}x{2}, {3:F1} KB)", OutputPath, CanvasW, CanvasH, fi.Length / 1024.0));
            return 0;
        }
    }
}
