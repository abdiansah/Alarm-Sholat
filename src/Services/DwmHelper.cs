using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace AlarmSholat.Services
{
    public static class DwmHelper
    {
        private const int DWMWA_TRANSITIONS_FORCEDISABLED = 3;
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        private const int DWMWA_CAPTION_COLOR = 35;
        private const int DWMWA_TEXT_COLOR = 36;
        private const int DWMWCP_ROUND = 2;

        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(
            IntPtr hwnd,
            int attr,
            ref int attrValue,
            int attrSize);

        private static int ToColorRef(Color c)
        {
            return (c.B << 16) | (c.G << 8) | c.R;
        }

        public static void ApplyWindows11LightSkyStyle(IntPtr hwnd, Color captionBg, Color captionText)
        {
            if (hwnd == IntPtr.Zero)
            {
                return;
            }

            try
            {
                int useDarkMode = 0;
                DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref useDarkMode, sizeof(int));
            }
            catch { }

            try
            {
                int roundCorners = DWMWCP_ROUND;
                DwmSetWindowAttribute(hwnd, DWMWA_WINDOW_CORNER_PREFERENCE, ref roundCorners, sizeof(int));
            }
            catch { }

            try
            {
                int cap = ToColorRef(captionBg);
                DwmSetWindowAttribute(hwnd, DWMWA_CAPTION_COLOR, ref cap, sizeof(int));
            }
            catch { }

            try
            {
                int txt = ToColorRef(captionText);
                DwmSetWindowAttribute(hwnd, DWMWA_TEXT_COLOR, ref txt, sizeof(int));
            }
            catch { }
        }

        public static void ApplyWindows11DarkStyle(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero)
            {
                return;
            }

            try
            {
                int useDarkMode = 1;
                DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref useDarkMode, sizeof(int));
            }
            catch { }

            try
            {
                int roundCorners = DWMWCP_ROUND;
                DwmSetWindowAttribute(hwnd, DWMWA_WINDOW_CORNER_PREFERENCE, ref roundCorners, sizeof(int));
            }
            catch { }
        }

        public static void SetTransitionsDisabled(IntPtr hwnd, bool disabled)
        {
            if (hwnd == IntPtr.Zero)
            {
                return;
            }

            try
            {
                int val = disabled ? 1 : 0;
                DwmSetWindowAttribute(hwnd, DWMWA_TRANSITIONS_FORCEDISABLED, ref val, sizeof(int));
            }
            catch { }
        }
    }
}
