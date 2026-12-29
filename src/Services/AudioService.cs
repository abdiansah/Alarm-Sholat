using System;
using System.IO;
using System.Media;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using AlarmSholat.Models;

namespace AlarmSholat.Services
{
    public class AudioService : IDisposable
    {
        private const string MciAlias = "alarmsholat_adzan";
        private const string DefaultTakbirResourceName = "AlarmSholat.takbir.mp3";

        [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
        private static extern int mciSendStringW(
            string command,
            StringBuilder returnValue,
            int returnLength,
            IntPtr winHandle);

        private SoundPlayer _soundPlayer;
        private MemoryStream _waveStream;
        private bool _usingMci;
        private bool _playingBuiltIn;
        private DateTime _builtInEndTime;

        public event EventHandler PlaybackStateChanged;

        public AudioService()
        {
            _builtInEndTime = DateTime.MinValue;
        }

        public static byte[] SynthesizeChimeWav(bool isPreReminder, int volumePercent)
        {
            int sampleRate = 44100;
            double vol = Math.Max(0.0, Math.Min(100.0, volumePercent)) / 100.0;

            double[] freqs;
            double[] startTimes;
            double[] durations;
            double totalDuration;

            if (isPreReminder)
            {
                // Soft 2-note chime: G5 -> C6
                freqs = new double[] { 783.99, 1046.50 };
                startTimes = new double[] { 0.0, 0.35 };
                durations = new double[] { 1.1, 1.3 };
                totalDuration = 1.8;
            }
            else
            {
                // Serene 2-phrase harmonic arpeggio: C5-E5-G5-C6, repeated gently
                freqs = new double[] { 523.25, 659.25, 783.99, 1046.50, 523.25, 659.25, 783.99, 1046.50 };
                startTimes = new double[] { 0.00, 0.28, 0.56, 0.84, 2.20, 2.48, 2.76, 3.04 };
                durations = new double[] { 1.25, 1.25, 1.35, 1.80, 1.25, 1.25, 1.35, 2.20 };
                totalDuration = 5.4;
            }

            int numSamples = (int)(sampleRate * totalDuration);
            short[] pcm = new short[numSamples];

            for (int n = 0; n < freqs.Length; n++)
            {
                double f = freqs[n];
                int startIdx = (int)(startTimes[n] * sampleRate);
                int durSamples = (int)(durations[n] * sampleRate);
                int endIdx = Math.Min(numSamples, startIdx + durSamples);

                for (int i = startIdx; i < endIdx; i++)
                {
                    double t = (double)(i - startIdx) / sampleRate;
                    double attack = t < 0.015 ? (t / 0.015) : 1.0;
                    double decay = Math.Exp(-3.2 * t / durations[n]);
                    double env = attack * decay;

                    // Fundamental + warm soft second harmonic + delicate third
                    double sample =
                        Math.Sin(2.0 * Math.PI * f * t) * 0.72 +
                        Math.Sin(2.0 * Math.PI * (f * 2.0) * t) * 0.20 +
                        Math.Sin(2.0 * Math.PI * (f * 3.0) * t) * 0.08;

                    double value = pcm[i] + (sample * env * vol * 16500.0);
                    if (value > 32767.0) value = 32767.0;
                    if (value < -32768.0) value = -32768.0;
                    pcm[i] = (short)value;
                }
            }

            // Build standard RIFF/WAVE 16-bit mono PCM byte array
            using (MemoryStream ms = new MemoryStream(44 + numSamples * 2))
            using (BinaryWriter bw = new BinaryWriter(ms))
            {
                int byteRate = sampleRate * 2;
                int dataSize = numSamples * 2;

                bw.Write(Encoding.ASCII.GetBytes("RIFF"));
                bw.Write(36 + dataSize);
                bw.Write(Encoding.ASCII.GetBytes("WAVE"));

                bw.Write(Encoding.ASCII.GetBytes("fmt "));
                bw.Write(16);          // Subchunk1Size (PCM)
                bw.Write((short)1);    // AudioFormat (PCM)
                bw.Write((short)1);    // NumChannels (Mono)
                bw.Write(sampleRate);  // SampleRate
                bw.Write(byteRate);    // ByteRate
                bw.Write((short)2);    // BlockAlign
                bw.Write((short)16);   // BitsPerSample

                bw.Write(Encoding.ASCII.GetBytes("data"));
                bw.Write(dataSize);

                for (int i = 0; i < numSamples; i++)
                {
                    bw.Write(pcm[i]);
                }

                return ms.ToArray();
            }
        }

        public static string GetDefaultTakbirFilePath()
        {
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string dir = Path.Combine(localAppData, "AlarmSholat");
            return Path.Combine(dir, "takbir.mp3");
        }

        public static string EnsureDefaultTakbirFile()
        {
            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream resStream = asm.GetManifestResourceStream(DefaultTakbirResourceName))
                {
                    if (resStream == null)
                    {
                        return null;
                    }

                    string targetPath = GetDefaultTakbirFilePath();
                    string dir = Path.GetDirectoryName(targetPath);
                    if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    {
                        Directory.CreateDirectory(dir);
                    }

                    if (File.Exists(targetPath))
                    {
                        FileInfo fi = new FileInfo(targetPath);
                        if (fi.Length == resStream.Length)
                        {
                            return targetPath;
                        }
                    }

                    using (FileStream fs = new FileStream(targetPath, FileMode.Create, FileAccess.Write, FileShare.Read))
                    {
                        byte[] buffer = new byte[8192];
                        int read;
                        while ((read = resStream.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            fs.Write(buffer, 0, read);
                        }
                    }

                    return targetPath;
                }
            }
            catch
            {
                return null;
            }
        }

        public void PlayAdhan(AppSettings settings, bool isSubuh)
        {
            Stop();

            int vol = settings != null ? settings.Volume : 80;

            if (settings != null && settings.UseCustomAudio)
            {
                string targetPath = "";
                if (isSubuh && !string.IsNullOrEmpty(settings.CustomSubuhAudioPath) && File.Exists(settings.CustomSubuhAudioPath))
                {
                    targetPath = settings.CustomSubuhAudioPath;
                }
                else if (!string.IsNullOrEmpty(settings.CustomAudioPath) && File.Exists(settings.CustomAudioPath))
                {
                    targetPath = settings.CustomAudioPath;
                }

                if (!string.IsNullOrEmpty(targetPath))
                {
                    if (TryPlayMci(targetPath, vol))
                    {
                        RaiseStateChanged();
                        return;
                    }
                }
            }

            // Default alarm audio: embedded takbir.mp3
            string takbirPath = EnsureDefaultTakbirFile();
            if (!string.IsNullOrEmpty(takbirPath) && File.Exists(takbirPath))
            {
                if (TryPlayMci(takbirPath, vol))
                {
                    RaiseStateChanged();
                    return;
                }
            }

            // Safety fallback if takbir.mp3 resource or MCI playback fails
            PlayBuiltInChime(false, vol);
        }

        public void PlayPreReminder(AppSettings settings)
        {
            Stop();
            int vol = settings != null ? settings.Volume : 80;
            PlayBuiltInChime(true, vol);
        }

        public void PlayTest(AppSettings settings)
        {
            PlayAdhan(settings, false);
        }

        private void PlayBuiltInChime(bool isPreReminder, int volumePercent)
        {
            try
            {
                byte[] wavBytes = SynthesizeChimeWav(isPreReminder, volumePercent);
                _waveStream = new MemoryStream(wavBytes);
                _soundPlayer = new SoundPlayer(_waveStream);
                _soundPlayer.Play();
                _playingBuiltIn = true;
                _builtInEndTime = DateTime.Now.AddSeconds(isPreReminder ? 2.0 : 5.6);
                RaiseStateChanged();
            }
            catch
            {
                try { SystemSounds.Asterisk.Play(); } catch { }
                _playingBuiltIn = false;
            }
        }

        private bool TryPlayMci(string filePath, int volumePercent)
        {
            try
            {
                mciSendStringW("close " + MciAlias, null, 0, IntPtr.Zero);

                string safePath = filePath.Replace("\"", "");
                string openCmd = string.Format("open \"{0}\" type mpegvideo alias {1}", safePath, MciAlias);
                int openResult = mciSendStringW(openCmd, null, 0, IntPtr.Zero);
                if (openResult != 0)
                {
                    return false;
                }

                int mciVol = Math.Max(0, Math.Min(100, volumePercent)) * 10;
                mciSendStringW(string.Format("setaudio {0} volume to {1}", MciAlias, mciVol), null, 0, IntPtr.Zero);

                int playResult = mciSendStringW("play " + MciAlias, null, 0, IntPtr.Zero);
                if (playResult != 0)
                {
                    mciSendStringW("close " + MciAlias, null, 0, IntPtr.Zero);
                    return false;
                }

                _usingMci = true;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool IsPlaying()
        {
            if (_usingMci)
            {
                StringBuilder sb = new StringBuilder(64);
                int res = mciSendStringW("status " + MciAlias + " mode", sb, sb.Capacity, IntPtr.Zero);
                if (res == 0)
                {
                    string mode = sb.ToString().Trim().ToLowerInvariant();
                    if (mode == "playing")
                    {
                        return true;
                    }
                }
                // Playback finished naturally
                mciSendStringW("close " + MciAlias, null, 0, IntPtr.Zero);
                _usingMci = false;
                return false;
            }

            if (_playingBuiltIn)
            {
                if (DateTime.Now < _builtInEndTime)
                {
                    return true;
                }
                _playingBuiltIn = false;
                return false;
            }

            return false;
        }

        public void Stop()
        {
            bool wasActive = _usingMci || _playingBuiltIn;

            if (_usingMci)
            {
                try
                {
                    mciSendStringW("stop " + MciAlias, null, 0, IntPtr.Zero);
                    mciSendStringW("close " + MciAlias, null, 0, IntPtr.Zero);
                }
                catch { }
                _usingMci = false;
            }

            if (_soundPlayer != null)
            {
                try { _soundPlayer.Stop(); } catch { }
                try { _soundPlayer.Dispose(); } catch { }
                _soundPlayer = null;
            }

            if (_waveStream != null)
            {
                try { _waveStream.Dispose(); } catch { }
                _waveStream = null;
            }

            _playingBuiltIn = false;
            _builtInEndTime = DateTime.MinValue;

            if (wasActive)
            {
                RaiseStateChanged();
            }
        }

        private void RaiseStateChanged()
        {
            EventHandler handler = PlaybackStateChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        public void Dispose()
        {
            Stop();
        }
    }
}
