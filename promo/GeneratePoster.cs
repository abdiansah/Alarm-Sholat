using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

namespace AlarmSholat.Promo
{
    internal static class GeneratePoster
    {
        private const int CanvasW = 1600;
        private const int CanvasH = 2200;

        private const string BgTajMahal = @"d:\Projects\AlarmSholat\assets\tajmahal_bg.jpg";
        private const string ShotMain = @"C:\Users\abdia\.gemini\antigravity\brain\f7564edb-714e-41ed-bc93-8c5b00de7377\.user_uploaded\media_1797633826716_b5ac0739.jpg";
        private const string ShotAyat = @"C:\Users\abdia\.gemini\antigravity\brain\f7564edb-714e-41ed-bc93-8c5b00de7377\.user_uploaded\media_1797633906904_6a60fbc8.png";
        private const string ShotLokasi = @"C:\Users\abdia\.gemini\antigravity\brain\f7564edb-714e-41ed-bc93-8c5b00de7377\.user_uploaded\media_1797633854314_44bd0dde.png";
        private const string ShotAlarm = @"C:\Users\abdia\.gemini\antigravity\brain\f7564edb-714e-41ed-bc93-8c5b00de7377\.user_uploaded\media_1797633877221_f9f0bab4.png";
        private const string OutputPath = @"d:\Projects\AlarmSholat\promo\poster-alarm-sholat.png";
        private const string ArtifactOutputPath = @"C:\Users\abdia\.gemini\antigravity\brain\f7564edb-714e-41ed-bc93-8c5b00de7377\poster-alarm-sholat.png";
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
                float dy = i * 2.2f;
                RectangleF sr = new RectangleF(rect.X - spread * 0.5f, rect.Y + dy, rect.Width + spread, rect.Height + spread * 0.5f);
                int alpha = Math.Max(4, maxAlpha / (i + 1));
                FillRounded(g, sr, radius + spread * 0.35f, Color.FromArgb(alpha, 11, 59, 102));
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
            DrawRounded(g, rect, rect.Width * 0.24f, Color.FromArgb(200, 253, 230, 138), 2.5f);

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

        private static void DrawScreenshotCard(Graphics g, string imagePath, RectangleF area, string caption, Font captionFont)
        {
            if (!File.Exists(imagePath))
            {
                FillRounded(g, area, 18f, Color.White);
                return;
            }

            float captionH = 44f;
            float pad = 12f;
            float imgMaxW = area.Width - pad * 2f;
            float imgMaxH = area.Height - captionH - pad * 2f - 6f;

            using (Image img = Image.FromFile(imagePath))
            {
                float scale = Math.Min(imgMaxW / img.Width, imgMaxH / img.Height);
                float drawW = img.Width * scale;
                float drawH = img.Height * scale;

                float cardW = drawW + pad * 2f;
                float cardH = drawH + pad * 2f + captionH;
                float cardX = area.X + (area.Width - cardW) / 2f;
                float cardY = area.Y + (area.Height - cardH) / 2f;

                RectangleF cardRect = new RectangleF(cardX, cardY, cardW, cardH);
                DrawShadow(g, cardRect, 18f, 38, 6);
                FillRounded(g, cardRect, 18f, Color.FromArgb(248, 255, 255, 255));
                DrawRounded(g, cardRect, 18f, Color.FromArgb(190, 186, 230, 253), 1.8f);

                RectangleF imgRect = new RectangleF(cardX + pad, cardY + pad, drawW, drawH);
                using (GraphicsPath clip = RoundedRect(imgRect, 10f))
                {
                    Region prevClip = g.Clip;
                    g.SetClip(clip, CombineMode.Intersect);
                    g.DrawImage(img, imgRect);
                    g.Clip = prevClip;
                }
                DrawRounded(g, imgRect, 10f, Color.FromArgb(110, 148, 163, 184), 1.2f);

                RectangleF capRect = new RectangleF(cardX + pad, cardY + pad + drawH + 4f, drawW, captionH - 4f);
                StringFormat sf = new StringFormat();
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                using (SolidBrush br = new SolidBrush(Color.FromArgb(15, 41, 66)))
                {
                    g.DrawString(caption, captionFont, br, capRect, sf);
                }
                sf.Dispose();
            }
        }

        private static void DrawFeatureCard(Graphics g, RectangleF rect, string num, string title, string desc, Color accent, Font numFont, Font titleFont, Font descFont)
        {
            DrawShadow(g, rect, 18f, 24, 5);
            FillRounded(g, rect, 18f, Color.White);
            DrawRounded(g, rect, 18f, Color.FromArgb(205, 186, 230, 253), 1.6f);

            // Top accent pill bar on left edge
            RectangleF barRect = new RectangleF(rect.X, rect.Y + 22f, 7f, rect.Height - 44f);
            FillRounded(g, barRect, 3.5f, accent);

            // Numbered badge circle/squircle
            RectangleF badgeRect = new RectangleF(rect.X + 26f, rect.Y + 26f, 58f, 58f);
            Color softBg = Color.FromArgb(28, accent.R, accent.G, accent.B);
            FillRounded(g, badgeRect, 14f, softBg);
            DrawRounded(g, badgeRect, 14f, Color.FromArgb(80, accent.R, accent.G, accent.B), 1.5f);

            StringFormat sfCenter = new StringFormat();
            sfCenter.Alignment = StringAlignment.Center;
            sfCenter.LineAlignment = StringAlignment.Center;
            using (SolidBrush nb = new SolidBrush(accent))
            {
                g.DrawString(num, numFont, nb, badgeRect, sfCenter);
            }
            sfCenter.Dispose();

            // Title & Description
            RectangleF titleRect = new RectangleF(rect.X + 102f, rect.Y + 22f, rect.Width - 122f, 40f);
            RectangleF descRect = new RectangleF(rect.X + 102f, rect.Y + 66f, rect.Width - 124f, rect.Height - 80f);

            StringFormat sfLeft = new StringFormat();
            sfLeft.Alignment = StringAlignment.Near;
            sfLeft.LineAlignment = StringAlignment.Near;

            using (SolidBrush tb = new SolidBrush(Color.FromArgb(15, 41, 66)))
            {
                g.DrawString(title, titleFont, tb, titleRect, sfLeft);
            }
            using (SolidBrush db = new SolidBrush(Color.FromArgb(71, 85, 105)))
            {
                g.DrawString(desc, descFont, db, descRect, sfLeft);
            }
            sfLeft.Dispose();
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

                // 1. Clean Light Sky -> Mint body backdrop
                using (LinearGradientBrush bodyBg = new LinearGradientBrush(
                    new Rectangle(0, 0, CanvasW, CanvasH),
                    Color.FromArgb(232, 245, 252),
                    Color.FromArgb(240, 252, 246),
                    LinearGradientMode.Vertical))
                {
                    g.FillRectangle(bodyBg, 0, 0, CanvasW, CanvasH);
                }

                // Subtle decorative soft radial glows
                using (SolidBrush glowBlue = new SolidBrush(Color.FromArgb(30, 14, 165, 233)))
                {
                    g.FillEllipse(glowBlue, -180, 420, 620, 620);
                }
                using (SolidBrush glowGreen = new SolidBrush(Color.FromArgb(28, 16, 185, 129)))
                {
                    g.FillEllipse(glowGreen, 1180, 1080, 620, 620);
                }

                // 2. Hero Header Banner with softly blended Taj Mahal background
                RectangleF headerRect = new RectangleF(0, 0, CanvasW, 336f);
                using (LinearGradientBrush headerGrad = new LinearGradientBrush(
                    headerRect,
                    Color.FromArgb(12, 92, 148),
                    Color.FromArgb(5, 122, 85),
                    LinearGradientMode.ForwardDiagonal))
                {
                    g.FillRectangle(headerGrad, headerRect);
                }

                if (File.Exists(BgTajMahal))
                {
                    using (Image bgImg = Image.FromFile(BgTajMahal))
                    {
                        float sc = (float)CanvasW / bgImg.Width;
                        float dw = bgImg.Width * sc;
                        float dh = bgImg.Height * sc;
                        // Position centered on the dome region with low opacity
                        RectangleF dst = new RectangleF(0, -dh * 0.34f, dw, dh);
                        ColorMatrix cm = new ColorMatrix();
                        cm.Matrix33 = 0.22f;
                        using (ImageAttributes ia = new ImageAttributes())
                        {
                            ia.SetColorMatrix(cm, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                            Region prev = g.Clip;
                            g.SetClip(headerRect);
                            g.DrawImage(bgImg, new Rectangle((int)dst.X, (int)dst.Y, (int)dst.Width, (int)dst.Height), 0, 0, bgImg.Width, bgImg.Height, GraphicsUnit.Pixel, ia);
                            g.Clip = prev;
                        }
                    }
                }

                // Bottom accent stripe on header
                using (LinearGradientBrush accentLine = new LinearGradientBrush(
                    new Rectangle(0, 330, CanvasW, 6),
                    Color.FromArgb(56, 189, 248),
                    Color.FromArgb(52, 211, 153),
                    LinearGradientMode.Horizontal))
                {
                    g.FillRectangle(accentLine, 0, 330, CanvasW, 6);
                }

                using (Font fTopPill = new Font("Segoe UI", 12.5f, FontStyle.Bold, GraphicsUnit.Point))
                using (Font fTitle = new Font("Segoe UI", 48f, FontStyle.Bold, GraphicsUnit.Point))
                using (Font fSub = new Font("Segoe UI", 17.5f, FontStyle.Regular, GraphicsUnit.Point))
                using (Font fChip = new Font("Segoe UI", 12f, FontStyle.Bold, GraphicsUnit.Point))
                using (Font fCaption = new Font("Segoe UI", 11.5f, FontStyle.Bold, GraphicsUnit.Point))
                using (Font fSecTitle = new Font("Segoe UI", 22f, FontStyle.Bold, GraphicsUnit.Point))
                using (Font fNum = new Font("Segoe UI", 16f, FontStyle.Bold, GraphicsUnit.Point))
                using (Font fCardTitle = new Font("Segoe UI", 15f, FontStyle.Bold, GraphicsUnit.Point))
                using (Font fCardDesc = new Font("Segoe UI", 11.2f, FontStyle.Regular, GraphicsUnit.Point))
                using (Font fCtaHead = new Font("Segoe UI", 17f, FontStyle.Bold, GraphicsUnit.Point))
                using (Font fUrl = new Font("Segoe UI", 23f, FontStyle.Bold, GraphicsUnit.Point))
                using (Font fCtaSub = new Font("Segoe UI", 12f, FontStyle.Regular, GraphicsUnit.Point))
                {
                    // Header top pill
                    DrawCenteredPill(
                        g,
                        new RectangleF((CanvasW - 440f) / 2f, 30f, 440f, 38f),
                        "GRATIS  \u2022  OPEN SOURCE  \u2022  WINDOWS 11",
                        fTopPill,
                        Color.FromArgb(70, 255, 255, 255),
                        Color.FromArgb(165, 209, 250, 229),
                        Color.White);

                    // Icon badge + Title centered together
                    float iconSize = 86f;
                    string titleStr = "ALARM SHOLAT";
                    SizeF titleSize = g.MeasureString(titleStr, fTitle);
                    float groupW = iconSize + 24f + titleSize.Width;
                    float groupX = (CanvasW - groupW) / 2f;
                    DrawCrescentBadge(g, new RectangleF(groupX, 88f, iconSize, iconSize));

                    using (SolidBrush shadow = new SolidBrush(Color.FromArgb(80, 6, 36, 62)))
                    using (SolidBrush white = new SolidBrush(Color.White))
                    {
                        g.DrawString(titleStr, fTitle, shadow, groupX + iconSize + 26f, 89f);
                        g.DrawString(titleStr, fTitle, white, groupX + iconSize + 24f, 86f);
                    }

                    // Subtitle
                    StringFormat sfC = new StringFormat();
                    sfC.Alignment = StringAlignment.Center;
                    sfC.LineAlignment = StringAlignment.Center;
                    using (SolidBrush subBrush = new SolidBrush(Color.FromArgb(236, 253, 245)))
                    {
                        g.DrawString(
                            "Pengingat Waktu Sholat Ringan & Modern di System Tray Windows 11",
                            fSub,
                            subBrush,
                            new RectangleF(80, 190, CanvasW - 160, 44),
                            sfC);
                    }

                    // 3 highlight chips (clean native symbols, zero missing emoji boxes)
                    string[] chips = new string[] { "\u25CF  Ukuran ~425 KB", "\u25CF  100% Offline & Tanpa Iklan", "\u25CF  Kanvas Halus Bebas Flicker" };
                    float chipW = 310f;
                    float chipGap = 24f;
                    float totalChipW = chips.Length * chipW + (chips.Length - 1) * chipGap;
                    float chipX = (CanvasW - totalChipW) / 2f;
                    for (int i = 0; i < chips.Length; i++)
                    {
                        DrawCenteredPill(
                            g,
                            new RectangleF(chipX + i * (chipW + chipGap), 252f, chipW, 42f),
                            chips[i],
                            fChip,
                            Color.FromArgb(55, 6, 52, 72),
                            Color.FromArgb(145, 224, 242, 254),
                            Color.White);
                    }

                    // 3. REAL SCREENSHOT SHOWCASE (aligned cleanly x: 64..1536, y: 368..1128)
                    DrawScreenshotCard(
                        g,
                        ShotMain,
                        new RectangleF(64f, 368f, 560f, 760f),
                        "Tampilan Utama \u2022 Latar Masjid Taj Mahal",
                        fCaption);

                    DrawScreenshotCard(
                        g,
                        ShotAyat,
                        new RectangleF(654f, 368f, 882f, 360f),
                        "Popup Ayat, Hadits & Dzikir + Transliterasi",
                        fCaption);

                    using (Font fMiniCap = new Font("Segoe UI", 10.5f, FontStyle.Bold, GraphicsUnit.Point))
                    {
                        DrawScreenshotCard(
                            g,
                            ShotLokasi,
                            new RectangleF(654f, 746f, 430f, 382f),
                            "226+ Kab/Kota & Cari Online",
                            fMiniCap);

                        DrawScreenshotCard(
                            g,
                            ShotAlarm,
                            new RectangleF(1106f, 746f, 430f, 382f),
                            "Audio Takbir, MP3 & Filter Tema",
                            fMiniCap);
                    }

                    // 4. FITUR UNGGULAN SECTION (y: 1152..1830)
                    using (SolidBrush secBrush = new SolidBrush(Color.FromArgb(11, 59, 102)))
                    {
                        g.DrawString("FITUR UNGGULAN", fSecTitle, secBrush, new RectangleF(0, 1158f, CanvasW, 46f), sfC);
                    }
                    using (LinearGradientBrush div = new LinearGradientBrush(
                        new Rectangle(CanvasW / 2 - 90, 1210, 180, 5),
                        Color.FromArgb(2, 132, 199),
                        Color.FromArgb(5, 150, 105),
                        LinearGradientMode.Horizontal))
                    {
                        g.FillRectangle(div, CanvasW / 2 - 90, 1210, 180, 5);
                    }

                    Color cBlue = Color.FromArgb(2, 132, 199);
                    Color cGreen = Color.FromArgb(5, 150, 105);
                    Color cTeal = Color.FromArgb(13, 148, 136);

                    float cardW = 720f;
                    float cardH = 184f;
                    float colGap = 32f;
                    float rowGap = 24f;
                    float startX = (CanvasW - (cardW * 2f + colGap)) / 2f;
                    float startY = 1242f;

                    DrawFeatureCard(g, new RectangleF(startX, startY, cardW, cardH), "01",
                        "Jadwal Akurat & 100% Offline",
                        "Mendukung 226+ Kab/Kota di 38 provinsi Indonesia (Kemenag RI, MUIS, JAKIM, MWL), lengkap waktu Imsak, Terbit & Dhuha, serta cari koordinat kecamatan/desa online.",
                        cGreen, fNum, fCardTitle, fCardDesc);

                    DrawFeatureCard(g, new RectangleF(startX + cardW + colGap, startY, cardW, cardH), "02",
                        "300+ Ayat, Hadits & Dzikir",
                        "100 Ayat Al-Qur'an, 100 Hadits Pendek & 100 Dzikir/Doa dengan Arab RTL, transliterasi Latin & terjemahan. Filter 4 tema: Penenang Hati, Syukur, Istighfar & Semangat Beramal.",
                        cBlue, fNum, fCardTitle, fCardDesc);

                    DrawFeatureCard(g, new RectangleF(startX, startY + cardH + rowGap, cardW, cardH), "03",
                        "Suara Takbir & Adzan MP3 Kustom",
                        "Suara takbir bawaan sudah tertanam langsung di aplikasi. Bisa diganti file .mp3/.wav adzan pilihan sendiri (khusus Subuh juga bisa dibedakan) + tombol Snooze 5 Menit.",
                        cTeal, fNum, fCardTitle, fCardDesc);

                    DrawFeatureCard(g, new RectangleF(startX + cardW + colGap, startY + cardH + rowGap, cardW, cardH), "04",
                        "Mode Hening 1 Jam & Jumat",
                        "Sekali klik dari System Tray untuk membisukan suara saat meeting/Zoom sementara popup visual tetap tampil. Dilengkapi pengingat persiapan Sholat Jumat & Al-Kahfi.",
                        cGreen, fNum, fCardTitle, fCardDesc);

                    DrawFeatureCard(g, new RectangleF(startX, startY + (cardH + rowGap) * 2, cardW, cardH), "05",
                        "Mulus, Ringan & Native Windows 11",
                        "Berjalan senyap di System Tray, kanvas double-buffered bebas flicker, animasi fade halus tanpa bayangan, dan otomatis tajam pada skala layar DPI 100%–200%.",
                        cBlue, fNum, fCardTitle, fCardDesc);

                    DrawFeatureCard(g, new RectangleF(startX + cardW + colGap, startY + (cardH + rowGap) * 2, cardW, cardH), "06",
                        "Installer 1 Klik & Auto-Startup",
                        "Tersedia AlarmSholat-Setup.exe tanpa perlu izin Administrator, otomatis aktif di Startup Windows 11, membuat shortcut Desktop/Start Menu, dan mudah di-uninstall.",
                        cTeal, fNum, fCardTitle, fCardDesc);

                    // 5. DOWNLOAD CTA FOOTER BANNER (y: 1882..2146)
                    RectangleF ctaRect = new RectangleF(64f, 1882f, CanvasW - 128f, 260f);
                    DrawShadow(g, ctaRect, 24f, 42, 6);
                    using (GraphicsPath ctaPath = RoundedRect(ctaRect, 24f))
                    using (LinearGradientBrush ctaBrush = new LinearGradientBrush(
                        ctaRect,
                        Color.FromArgb(11, 79, 130),
                        Color.FromArgb(5, 122, 85),
                        LinearGradientMode.Horizontal))
                    {
                        g.FillPath(ctaBrush, ctaPath);
                    }
                    DrawRounded(g, ctaRect, 24f, Color.FromArgb(150, 167, 243, 208), 2f);

                    using (SolidBrush mintBrush = new SolidBrush(Color.FromArgb(209, 250, 229)))
                    {
                        g.DrawString("UNDUH GRATIS SEKARANG DI GITHUB", fCtaHead, mintBrush, new RectangleF(ctaRect.X, ctaRect.Y + 28f, ctaRect.Width, 38f), sfC);
                    }

                    // Prominent URL white pill
                    RectangleF urlPill = new RectangleF(ctaRect.X + 160f, ctaRect.Y + 84f, ctaRect.Width - 320f, 82f);
                    DrawShadow(g, urlPill, 41f, 34, 4);
                    FillRounded(g, urlPill, 41f, Color.White);
                    DrawRounded(g, urlPill, 41f, Color.FromArgb(186, 230, 253), 2f);

                    using (SolidBrush urlBrush = new SolidBrush(Color.FromArgb(11, 59, 102)))
                    {
                        g.DrawString(DownloadUrl, fUrl, urlBrush, urlPill, sfC);
                    }

                    using (SolidBrush footSub = new SolidBrush(Color.FromArgb(224, 242, 254)))
                    {
                        g.DrawString(
                            "Tersedia Installer (AlarmSholat-Setup.exe) & Portabel (AlarmSholat.exe)  \u2022  Windows 10/11  \u2022  Gratis & Open Source",
                            fCtaSub,
                            footSub,
                            new RectangleF(ctaRect.X + 40f, ctaRect.Y + 184f, ctaRect.Width - 80f, 44f),
                            sfC);
                    }

                    sfC.Dispose();
                }

                bmp.Save(OutputPath, ImageFormat.Png);
                bmp.Save(ArtifactOutputPath, ImageFormat.Png);
            }

            FileInfo fi = new FileInfo(OutputPath);
            Console.WriteLine(string.Format("Poster saved: {0} ({1}x{2}, {3:F1} KB)", OutputPath, CanvasW, CanvasH, fi.Length / 1024.0));
            return 0;
        }
    }
}
