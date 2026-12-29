using System;
using System.Drawing;
using System.Windows.Forms;

namespace AlarmSholat.UI
{
    public class UiScale
    {
        private readonly float _factor;
        private readonly float _systemDpiFactor;

        public float Factor
        {
            get { return _factor; }
        }

        public float SystemDpiFactor
        {
            get { return _systemDpiFactor; }
        }

        public UiScale(float overrideFactor)
        {
            _systemDpiFactor = MeasureSystemDpiFactor();
            if (overrideFactor > 0f)
            {
                _factor = ClampFactor(overrideFactor);
            }
            else
            {
                _factor = _systemDpiFactor;
            }
        }

        public static UiScale FromControl(Control control)
        {
            float sysFactor = MeasureSystemDpiFactor();
            if (control != null && control.IsHandleCreated)
            {
                try
                {
                    using (Graphics g = control.CreateGraphics())
                    {
                        float f = g.DpiX / 96.0f;
                        if (f > 0.5f)
                        {
                            sysFactor = ClampFactor(f);
                        }
                    }
                }
                catch { }
            }
            return new UiScale(sysFactor, sysFactor);
        }

        private UiScale(float factor, float systemDpiFactor)
        {
            _factor = ClampFactor(factor);
            _systemDpiFactor = ClampFactor(systemDpiFactor);
        }

        private static float MeasureSystemDpiFactor()
        {
            try
            {
                using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
                {
                    float f = g.DpiX / 96.0f;
                    if (f > 0.5f)
                    {
                        return ClampFactor(f);
                    }
                }
            }
            catch { }
            return 1.0f;
        }

        private static float ClampFactor(float f)
        {
            if (f < 1.0f) return 1.0f;
            if (f > 2.5f) return 2.5f;
            return f;
        }

        public int S(int px)
        {
            return (int)Math.Round(px * _factor);
        }

        public float SF(float px)
        {
            return px * _factor;
        }

        public Size Size(int w, int h)
        {
            return new Size(S(w), S(h));
        }

        public Point Point(int x, int y)
        {
            return new Point(S(x), S(y));
        }

        public Padding Padding(int all)
        {
            int s = S(all);
            return new Padding(s);
        }

        public Padding Padding(int left, int top, int right, int bottom)
        {
            return new Padding(S(left), S(top), S(right), S(bottom));
        }

        public Font CreateFont(float pt, FontStyle style)
        {
            // When Factor equals the real monitor DPI, GraphicsUnit.Point already scales
            // accurately with monitor DPI. When simulating another DPI in tests, scale pt.
            float adjustedPt = pt * (_factor / _systemDpiFactor);
            return new Font("Segoe UI", adjustedPt, style, GraphicsUnit.Point);
        }
    }
}
