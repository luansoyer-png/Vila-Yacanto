using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using VilaYacanto.Animals;
using VilaYacanto.NPCs;
using VilaYacanto.SaveSystem;
using VilaYacanto.Time;
using VilaYacanto.World;

namespace VilaYacanto.Audio
{
    public enum AudioCategory
    {
        Music,
        Sfx,
        Animal,
        Nature,
        Ambience,
        UI
    }

    internal class SoundBuffer
    {
        public float[] Samples;
        public int SampleRate;
    }

    internal class ActiveVoice
    {
        public SoundBuffer Buffer;
        public string Key;
        public AudioCategory Category;
        public double Position;
        public float Pitch;
        public float Gain;
        public float TargetGain;
        public float Pan; // -1 = Left, 0 = Center, +1 = Right
        public bool Loop;
        public bool Active;
    }

    /// <summary>
    /// Real-time 16-bit Stereo Multi-Channel Software Audio Mixer using Windows winmm.dll waveOut.
    /// Supports simultaneous ambient loops, crossfades, 6 category volumes, spatial distance & stereo pan,
    /// pitch/volume jitter, and anti-spam cooldowns with zero external dependencies!
    /// </summary>
    public class AudioManager : IDisposable
    {
        private const int SampleRate = 22050;
        private const int Channels = 2;
        private const int BufferFrames = 1024;
        private const int NumBuffers = 3;
        private const int MaxVoices = 24;

        private readonly string _audioRoot;
        private readonly Dictionary<string, SoundBuffer> _cache = new Dictionary<string, SoundBuffer>(StringComparer.OrdinalIgnoreCase);
        private readonly List<ActiveVoice> _voices = new List<ActiveVoice>(MaxVoices);
        private readonly Dictionary<string, DateTime> _cooldowns = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);
        private readonly object _mixLock = new object();
        private readonly Random _rng = new Random();

        // Continuous crossfaded ambient & weather loop voices
        private ActiveVoice _biomeLoopVoice;
        private string _currentBiomeLoopKey = "";
        private ActiveVoice _weatherLoopVoice;
        private string _currentWeatherLoopKey = "";

        // Category live multipliers (0..1)
        private volatile float _volMaster = 0.8f;
        private volatile float _volMusic = 0.7f;
        private volatile float _volSfx = 0.85f;
        private volatile float _volAnimal = 0.85f;
        private volatile float _volNature = 0.80f;
        private volatile float _volAmbience = 0.75f;

        // WinMM WaveOut streaming thread
        private IntPtr _hWaveOut = IntPtr.Zero;
        private Thread _mixThread;
        private volatile bool _running = false;
        private float _natureCueTimer = 3.5f;
        private float _animalCueTimer = 2.8f;
        private float _npcCueTimer = 4.2f;
        private int _lastWalkStepIndex = -1;

        [StructLayout(LayoutKind.Sequential)]
        private struct WAVEFORMATEX
        {
            public ushort wFormatTag;
            public ushort nChannels;
            public uint nSamplesPerSec;
            public uint nAvgBytesPerSec;
            public ushort nBlockAlign;
            public ushort wBitsPerSample;
            public ushort cbSize;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct WAVEHDR
        {
            public IntPtr lpData;
            public uint dwBufferLength;
            public uint dwBytesRecorded;
            public IntPtr dwUser;
            public uint dwFlags;
            public uint dwLoops;
            public IntPtr lpNext;
            public IntPtr reserved;
        }

        // Dedicated BGM MP3 Channel (Windows MCI mpegvideo: continuous loop, smooth crossfade, single-instance!)
        private const string BgmAlias = "VilaYacantoBGM";
        private readonly object _bgmLock = new object();
        public string CurrentMusicTrack { get; private set; }
        public string TargetMusicTrack { get; private set; }
        public float MusicFadeGain { get; private set; }
        public bool IsMusicPlaying { get; private set; }
        public int MusicStartCount { get; private set; }
        private float _musicFadeSpeed = 1.6f;
        private int _lastAppliedMciVolume = -1;

#if ANDROID
        private global::Android.Media.MediaPlayer _androidBgm;
        private global::Android.Media.SoundPool _androidSoundPool;
        private readonly Dictionary<string, int> _androidSoundIds = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
#else
        [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
        private static extern int mciSendStringW(string lpstrCommand, StringBuilder lpstrReturnString, int uReturnLength, IntPtr hwndCallback);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetShortPathNameW(string lpszLongPath, StringBuilder lpszShortPath, int cchBuffer);

        [DllImport("winmm.dll")] private static extern int waveOutOpen(out IntPtr hWaveOut, int uDeviceID, ref WAVEFORMATEX lpFormat, IntPtr dwCallback, IntPtr dwInstance, uint dwFlags);
        [DllImport("winmm.dll")] private static extern int waveOutPrepareHeader(IntPtr hWaveOut, IntPtr lpWaveOutHdr, uint uSize);
        [DllImport("winmm.dll")] private static extern int waveOutWrite(IntPtr hWaveOut, IntPtr lpWaveOutHdr, uint uSize);
        [DllImport("winmm.dll")] private static extern int waveOutUnprepareHeader(IntPtr hWaveOut, IntPtr lpWaveOutHdr, uint uSize);
        [DllImport("winmm.dll")] private static extern int waveOutReset(IntPtr hWaveOut);
        [DllImport("winmm.dll")] private static extern int waveOutClose(IntPtr hWaveOut);
#endif

        public AudioManager(string baseDir)
        {
            _audioRoot = Path.Combine(baseDir, "Assets", "Audio");
            StartMixer();
        }

        private void StartMixer()
        {
#if ANDROID
            try
            {
                global::Android.Media.AudioAttributes attrs = new global::Android.Media.AudioAttributes.Builder()
                    .SetUsage(global::Android.Media.AudioUsageKind.Game)
                    .SetContentType(global::Android.Media.AudioContentType.Sonification)
                    .Build();
                _androidSoundPool = new global::Android.Media.SoundPool.Builder()
                    .SetMaxStreams(12)
                    .SetAudioAttributes(attrs)
                    .Build();
            }
            catch { }
#else
            try
            {
                WAVEFORMATEX fmt = new WAVEFORMATEX
                {
                    wFormatTag = 1, // PCM
                    nChannels = Channels,
                    nSamplesPerSec = SampleRate,
                    wBitsPerSample = 16,
                    nBlockAlign = Channels * 2,
                    nAvgBytesPerSec = SampleRate * Channels * 2,
                    cbSize = 0
                };
                if (waveOutOpen(out _hWaveOut, -1, ref fmt, IntPtr.Zero, IntPtr.Zero, 0) == 0)
                {
                    _running = true;
                    _mixThread = new Thread(MixerLoop) { IsBackground = true, Name = "VilaYacantoAudioMixer" };
                    _mixThread.Start();
                }
            }
            catch { }
#endif
        }

#if !ANDROID
        private void MixerLoop()
        {
            int bytesPerBuf = BufferFrames * Channels * 2;
            IntPtr[] hdrPtrs = new IntPtr[NumBuffers];
            IntPtr[] dataPtrs = new IntPtr[NumBuffers];
            short[] pcm = new short[BufferFrames * Channels];
            uint hdrSize = (uint)Marshal.SizeOf(typeof(WAVEHDR));

            for (int i = 0; i < NumBuffers; i++)
            {
                dataPtrs[i] = Marshal.AllocHGlobal(bytesPerBuf);
                hdrPtrs[i] = Marshal.AllocHGlobal((int)hdrSize);
                WAVEHDR h = new WAVEHDR { lpData = dataPtrs[i], dwBufferLength = (uint)bytesPerBuf, dwFlags = 0 };
                Marshal.StructureToPtr(h, hdrPtrs[i], false);
                waveOutPrepareHeader(_hWaveOut, hdrPtrs[i], hdrSize);
                // Mark as done initially so loop fills it
                h = (WAVEHDR)Marshal.PtrToStructure(hdrPtrs[i], typeof(WAVEHDR));
                h.dwFlags |= 1; // WHDR_DONE
                Marshal.StructureToPtr(h, hdrPtrs[i], false);
            }

            while (_running)
            {
                bool wroteAny = false;
                for (int b = 0; b < NumBuffers; b++)
                {
                    WAVEHDR h = (WAVEHDR)Marshal.PtrToStructure(hdrPtrs[b], typeof(WAVEHDR));
                    if ((h.dwFlags & 1) != 0) // WHDR_DONE
                    {
                        MixIntoBuffer(pcm);
                        Marshal.Copy(pcm, 0, dataPtrs[b], pcm.Length);
                        h.dwFlags &= ~1u;
                        Marshal.StructureToPtr(h, hdrPtrs[b], false);
                        waveOutWrite(_hWaveOut, hdrPtrs[b], hdrSize);
                        wroteAny = true;
                    }
                }
                if (!wroteAny) Thread.Sleep(10);
            }

            try { waveOutReset(_hWaveOut); } catch { }
            for (int i = 0; i < NumBuffers; i++)
            {
                try { waveOutUnprepareHeader(_hWaveOut, hdrPtrs[i], hdrSize); } catch { }
                Marshal.FreeHGlobal(hdrPtrs[i]);
                Marshal.FreeHGlobal(dataPtrs[i]);
            }
            try { waveOutClose(_hWaveOut); } catch { }
        }
#endif

        private float GetCategoryGain(AudioCategory cat)
        {
            switch (cat)
            {
                case AudioCategory.Music: return _volMusic;
                case AudioCategory.Animal: return _volAnimal;
                case AudioCategory.Nature: return _volNature;
                case AudioCategory.Ambience: return _volAmbience;
                default: return _volSfx;
            }
        }

        private void MixIntoBuffer(short[] pcm)
        {
            Array.Clear(pcm, 0, pcm.Length);
            float master = _volMaster;
            if (master <= 0.001f) return;

            float[] mixL = new float[BufferFrames];
            float[] mixR = new float[BufferFrames];

            lock (_mixLock)
            {
                for (int v = _voices.Count - 1; v >= 0; v--)
                {
                    ActiveVoice voice = _voices[v];
                    if (!voice.Active || voice.Buffer == null || voice.Buffer.Samples.Length == 0)
                    {
                        _voices.RemoveAt(v);
                        continue;
                    }

                    // Smooth fade toward TargetGain (prevents abrupt clicks/cuts!)
                    float catGain = GetCategoryGain(voice.Category) * master;
                    float leftPan = Math.Max(0f, Math.Min(1f, 1f - voice.Pan * 0.65f));
                    float rightPan = Math.Max(0f, Math.Min(1f, 1f + voice.Pan * 0.65f));
                    float[] src = voice.Buffer.Samples;
                    int len = src.Length;

                    for (int i = 0; i < BufferFrames; i++)
                    {
                        voice.Gain += (voice.TargetGain - voice.Gain) * 0.004f;
                        int idx = (int)voice.Position;
                        if (idx >= len)
                        {
                            if (voice.Loop)
                            {
                                voice.Position -= len;
                                idx = (int)voice.Position;
                                if (idx < 0 || idx >= len) idx = 0;
                            }
                            else
                            {
                                voice.Active = false;
                                break;
                            }
                        }
                        float sample = src[idx] * voice.Gain * catGain;
                        mixL[i] += sample * leftPan;
                        mixR[i] += sample * rightPan;
                        voice.Position += voice.Pitch;
                    }

                    if (!voice.Active || (voice.Loop && voice.TargetGain <= 0.001f && voice.Gain <= 0.004f))
                        _voices.RemoveAt(v);
                }
            }

            for (int i = 0; i < BufferFrames; i++)
            {
                float l = (float)Math.Tanh(mixL[i]);
                float r = (float)Math.Tanh(mixR[i]);
                pcm[i * 2] = (short)(l * 32000f);
                pcm[i * 2 + 1] = (short)(r * 32000f);
            }
        }

        private SoundBuffer LoadWav(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath)) return null;
            string norm = relativePath.Replace('\\', '/');
            SoundBuffer cached;
            if (_cache.TryGetValue(norm, out cached)) return cached;

            string full = Path.Combine(_audioRoot, norm.Replace('/', Path.DirectorySeparatorChar));
            if (!File.Exists(full))
            {
                // Fallback to legacy root Audio folder if called with flat filename
                string legacy = Path.Combine(_audioRoot, Path.GetFileName(norm));
                if (File.Exists(legacy)) full = legacy;
                else return null;
            }

            try
            {
                byte[] bytes = File.ReadAllBytes(full);
                if (bytes.Length < 44) return null;
                int dataOffset = 44;
                for (int i = 12; i < bytes.Length - 8; i++)
                {
                    if (bytes[i] == 'd' && bytes[i + 1] == 'a' && bytes[i + 2] == 't' && bytes[i + 3] == 'a')
                    {
                        dataOffset = i + 8;
                        break;
                    }
                }
                int sampleCount = (bytes.Length - dataOffset) / 2;
                float[] samples = new float[sampleCount];
                for (int i = 0; i < sampleCount; i++)
                {
                    short val = BitConverter.ToInt16(bytes, dataOffset + i * 2);
                    samples[i] = val / 32768f;
                }
                SoundBuffer buf = new SoundBuffer { Samples = samples, SampleRate = SampleRate };
                _cache[norm] = buf;
                return buf;
            }
            catch { return null; }
        }

        public void SyncVolumes(GameSettings s)
        {
            if (s == null) return;
            _volMaster = Math.Max(0f, Math.Min(1f, s.MasterVolume / 100f));
            _volMusic = Math.Max(0f, Math.Min(1f, s.MusicVolume / 100f));
            _volSfx = Math.Max(0f, Math.Min(1f, s.SfxVolume / 100f));
            _volAnimal = Math.Max(0f, Math.Min(1f, s.AnimalVolume / 100f));
            _volNature = Math.Max(0f, Math.Min(1f, s.NatureVolume / 100f));
            _volAmbience = Math.Max(0f, Math.Min(1f, s.AmbienceVolume / 100f));
            ApplyCurrentBgmVolume(false);
        }

        public const string DayMusicTrack = "Music/musicadia.mp3";
        public const string NightMusicTrack = "Music/musicanoite.mp3";

        /// <summary>
        /// Central Day/Night BGM controller: plays musicadia.mp3 in a continuous loop during the day
        /// and smoothly fades to musicanoite.mp3 at night (and back at dawn) without ever restarting on
        /// map transitions, house entries, or menu/inventory opening!
        /// </summary>
        public void SyncDayNightMusic(bool isNight, float dt, float fadeSeconds = 1.8f)
        {
            string desired = isNight ? NightMusicTrack : DayMusicTrack;
            RequestMusicTrack(desired, fadeSeconds);
            UpdateMusic(dt);
        }

        public bool RequestMusicTrack(string relPath, float fadeSeconds = 0.85f)
        {
            if (string.IsNullOrEmpty(relPath)) return false;
            string norm = relPath.Replace('\\', '/');
            string full = Path.Combine(_audioRoot, norm.Replace('/', Path.DirectorySeparatorChar));
            if (!File.Exists(full)) return false;

            lock (_bgmLock)
            {
                // Strict single-instance idempotency: never restart or duplicate the active/pending track!
                if (string.Equals(TargetMusicTrack, norm, StringComparison.OrdinalIgnoreCase) &&
                    (IsMusicPlaying || !string.IsNullOrEmpty(CurrentMusicTrack)))
                {
                    return true;
                }

                _musicFadeSpeed = fadeSeconds > 0.05f ? (2.0f / fadeSeconds) : 20f;
                TargetMusicTrack = norm;

                // If nothing is playing yet, open and begin fading in immediately!
                if (!IsMusicPlaying || string.IsNullOrEmpty(CurrentMusicTrack))
                {
                    return StartMciTrackInternal(norm, full);
                }
                return true;
            }
        }

        public void UpdateMusic(float dt)
        {
            if (dt <= 0f) dt = 0.016f;
            if (dt > 0.25f) dt = 0.25f;

            lock (_bgmLock)
            {
                if (string.IsNullOrEmpty(TargetMusicTrack))
                    return;

                bool switching = !string.Equals(CurrentMusicTrack, TargetMusicTrack, StringComparison.OrdinalIgnoreCase);
                if (switching)
                {
                    MusicFadeGain = Math.Max(0f, MusicFadeGain - dt * _musicFadeSpeed);
                    ApplyCurrentBgmVolume(false);
                    if (MusicFadeGain <= 0.01f)
                    {
                        string nextNorm = TargetMusicTrack;
                        string nextFull = Path.Combine(_audioRoot, nextNorm.Replace('/', Path.DirectorySeparatorChar));
                        CloseMciTrackInternal();
                        if (File.Exists(nextFull))
                            StartMciTrackInternal(nextNorm, nextFull);
                    }
                }
                else if (IsMusicPlaying)
                {
                    if (MusicFadeGain < 1f)
                    {
                        MusicFadeGain = Math.Min(1f, MusicFadeGain + dt * _musicFadeSpeed);
                        ApplyCurrentBgmVolume(false);
                    }
                }
            }
        }

        private static string GetMciSafeAsciiPath(string fullPath)
        {
            bool hasNonAscii = false;
            for (int i = 0; i < fullPath.Length; i++)
            {
                if (fullPath[i] > 127) { hasNonAscii = true; break; }
            }
            if (!hasNonAscii) return fullPath;

            try
            {
                string cacheDir = Path.Combine(Path.GetTempPath(), "VilaYacantoBGM");
                Directory.CreateDirectory(cacheDir);
                string dst = Path.Combine(cacheDir, Path.GetFileName(fullPath));
                FileInfo srcInfo = new FileInfo(fullPath);
                if (!File.Exists(dst) || new FileInfo(dst).Length != srcInfo.Length)
                    File.Copy(fullPath, dst, true);
                return dst;
            }
            catch
            {
                return fullPath;
            }
        }

        private bool StartMciTrackInternal(string norm, string fullPath)
        {
#if ANDROID
            try
            {
                CloseMciTrackInternal();
                _androidBgm = new global::Android.Media.MediaPlayer();
                _androidBgm.SetDataSource(fullPath);
                _androidBgm.Looping = true;
                _androidBgm.Prepare();
                CurrentMusicTrack = norm;
                IsMusicPlaying = true;
                MusicFadeGain = 0f;
                _lastAppliedMciVolume = -1;
                MusicStartCount++;
                ApplyCurrentBgmVolume(true);
                _androidBgm.Start();
                return true;
            }
            catch { return false; }
#else
            try
            {
                CloseMciTrackInternal();
                string safePath = GetMciSafeAsciiPath(fullPath);
                StringBuilder shortSb = new StringBuilder(260);
                string openPath = (GetShortPathNameW(safePath, shortSb, 260) > 0 && shortSb.Length > 0) ? shortSb.ToString() : safePath;
                int errOpen = mciSendStringW(string.Format("open \"{0}\" type mpegvideo alias {1}", openPath, BgmAlias), null, 0, IntPtr.Zero);
                if (errOpen != 0)
                    errOpen = mciSendStringW(string.Format("open \"{0}\" type mpegvideo alias {1}", safePath, BgmAlias), null, 0, IntPtr.Zero);
                if (errOpen != 0)
                    errOpen = mciSendStringW(string.Format("open \"{0}\" alias {1}", safePath, BgmAlias), null, 0, IntPtr.Zero);
                if (errOpen != 0) return false;

                CurrentMusicTrack = norm;
                IsMusicPlaying = true;
                MusicFadeGain = 0f;
                _lastAppliedMciVolume = -1;
                MusicStartCount++;
                ApplyCurrentBgmVolume(true);
                mciSendStringW("play " + BgmAlias + " repeat", null, 0, IntPtr.Zero);
                return true;
            }
            catch
            {
                return false;
            }
#endif
        }

        private void ApplyCurrentBgmVolume(bool force)
        {
            if (!IsMusicPlaying) return;
            float linear = Math.Max(0f, Math.Min(1f, MusicFadeGain * _volMaster * _volMusic));
            int vol = (int)Math.Round(linear * 1000f);
            if (!force && vol == _lastAppliedMciVolume) return;
            _lastAppliedMciVolume = vol;
#if ANDROID
            try
            {
                if (_androidBgm != null) _androidBgm.SetVolume(linear, linear);
            }
            catch { }
#else
            try
            {
                mciSendStringW(string.Format("setaudio {0} volume to {1}", BgmAlias, vol), null, 0, IntPtr.Zero);
            }
            catch { }
#endif
        }

        private void CloseMciTrackInternal()
        {
#if ANDROID
            try
            {
                if (_androidBgm != null)
                {
                    if (_androidBgm.IsPlaying) _androidBgm.Stop();
                    _androidBgm.Release();
                    _androidBgm.Dispose();
                    _androidBgm = null;
                }
            }
            catch { }
#else
            try
            {
                mciSendStringW("stop " + BgmAlias, null, 0, IntPtr.Zero);
                mciSendStringW("close " + BgmAlias, null, 0, IntPtr.Zero);
            }
            catch { }
#endif
            IsMusicPlaying = false;
            CurrentMusicTrack = "";
            _lastAppliedMciVolume = -1;
        }

        public void StopMusic()
        {
            lock (_bgmLock)
            {
                TargetMusicTrack = "";
                MusicFadeGain = 0f;
                CloseMciTrackInternal();
            }
        }

        public bool Play(string relPath, AudioCategory category = AudioCategory.Sfx, float volume = 0.85f, float pitchJitter = 0.06f, float pan = 0f, int cooldownMs = 90)
        {
#if ANDROID
            DateTime nowA = DateTime.Now;
            DateTime lastA;
            if (cooldownMs > 0 && _cooldowns.TryGetValue(relPath, out lastA) && (nowA - lastA).TotalMilliseconds < cooldownMs)
                return false;
            _cooldowns[relPath] = nowA;
            if (_androidSoundPool == null || string.IsNullOrEmpty(relPath)) return false;
            string normA = relPath.Replace('\\', '/');
            int sid;
            if (!_androidSoundIds.TryGetValue(normA, out sid))
            {
                string fullA = Path.Combine(_audioRoot, normA.Replace('/', Path.DirectorySeparatorChar));
                if (!File.Exists(fullA))
                {
                    string leg = Path.Combine(_audioRoot, Path.GetFileName(normA));
                    if (File.Exists(leg)) fullA = leg; else return false;
                }
                sid = _androidSoundPool.Load(fullA, 1);
                _androidSoundIds[normA] = sid;
            }
            float gA = Math.Max(0.02f, Math.Min(1f, volume * GetCategoryGain(category) * _volMaster));
            float lVol = gA * Math.Min(1f, 1f - Math.Max(0f, pan));
            float rVol = gA * Math.Min(1f, 1f + Math.Min(0f, pan));
            _androidSoundPool.Play(sid, lVol, rVol, 1, 0, 1.0f);
            return true;
#else
            SoundBuffer buf = LoadWav(relPath);
            if (buf == null) return false;

            DateTime now = DateTime.Now;
            DateTime last;
            if (cooldownMs > 0 && _cooldowns.TryGetValue(relPath, out last) && (now - last).TotalMilliseconds < cooldownMs)
                return false;
            _cooldowns[relPath] = now;

            float pitch = 1.0f + (float)(_rng.NextDouble() * 2.0 - 1.0) * pitchJitter;
            float vol = Math.Max(0.02f, Math.Min(1.2f, volume * (0.92f + (float)_rng.NextDouble() * 0.16f)));

            lock (_mixLock)
            {
                if (_voices.Count >= MaxVoices) _voices.RemoveAt(0);
                _voices.Add(new ActiveVoice
                {
                    Buffer = buf, Key = relPath, Category = category,
                    Position = 0, Pitch = pitch, Gain = vol, TargetGain = vol,
                    Pan = Math.Max(-1f, Math.Min(1f, pan)), Loop = false, Active = true
                });
            }
            return true;
#endif
        }

        public bool PlaySpatial(string relPath, AudioCategory category, float srcX, float srcY, float listenerX, float listenerY, float maxDist = 18f, float baseVol = 0.85f, int cooldownMs = 250)
        {
            float dx = srcX - listenerX;
            float dy = srcY - listenerY;
            float dist = (float)Math.Sqrt(dx * dx + dy * dy);
            if (dist > maxDist) return false;
            float atten = 1.0f - (dist / maxDist);
            atten = atten * atten; // Natural inverse-square-like falloff
            float pan = Math.Max(-1f, Math.Min(1f, dx / 10f));
            return Play(relPath, category, baseVol * atten, 0.08f, pan, cooldownMs);
        }

        // Compatibility wrapper for existing callers
        public void PlaySfx(string wavName, GameSettings settings)
        {
            SyncVolumes(settings);
            string mapped = MapLegacySoundName(wavName);
            AudioCategory cat = mapped.StartsWith("Animals/") ? AudioCategory.Animal
                : (mapped.StartsWith("Nature/") ? AudioCategory.Nature
                : (mapped.StartsWith("UI/") ? AudioCategory.UI : AudioCategory.Sfx));
            Play(mapped, cat, 0.85f, 0.05f, 0f, 80);
        }

        private static string MapLegacySoundName(string name)
        {
            if (string.IsNullOrEmpty(name) || name.Contains("/")) return name;
            switch (name.ToLowerInvariant())
            {
                case "menu_click.wav": return "UI/menu_click.wav";
                case "coin_chime.wav": return "UI/coin_chime.wav";
                case "harvest_pop.wav": return "UI/harvest_pop.wav";
                case "sleep_jingle.wav": return "UI/sleep_jingle.wav";
                case "hoe_till.wav": return "Tools/hoe_till.wav";
                case "wood_chop.wav": return "Tools/axe_chop.wav";
                case "rock_mine.wav": return "Tools/pickaxe_rock.wav";
                case "water_splash.wav": return "Water/water_splash.wav";
                case "fish_cast.wav": return "Tools/fish_cast.wav";
                case "fish_catch.wav": return "Animals/fish_catch.wav";
                case "animal_chicken.wav": return "Animals/chicken_cluck.wav";
                case "animal_duck.wav": return "Animals/duck_quack.wav";
                case "animal_generic.wav": return "Animals/rabbit_hop.wav";
                case "plane_engine_fail.wav": return "Airplane/p32_engine_fail.wav";
                case "plane_crash_boom.wav": return "Airplane/p32_crash_impact.wav";
                case "mystery_chord.wav": return "Airplane/p32_awaken_tone.wav";
                case "ambient_birds.wav": return "Nature/birds_chirp.wav";
                case "ambient_waves.wav": return "Water/ocean_waves_loop.wav";
                case "ambient_water.wav": return "Water/creek_flow_loop.wav";
                case "ambient_mine.wav": return "Environment/mine_drip.wav";
                default: return name;
            }
        }

        private void SetCrossfadeLoop(ref ActiveVoice currentVoice, ref string currentKey, string desiredKey, AudioCategory cat, float targetVol)
        {
            if (string.Equals(currentKey, desiredKey, StringComparison.OrdinalIgnoreCase))
            {
                if (currentVoice != null) currentVoice.TargetGain = targetVol;
                return;
            }
            if (currentVoice != null)
                currentVoice.TargetGain = 0f; // Smooth fade-out

            currentKey = desiredKey ?? "";
            currentVoice = null;
            if (string.IsNullOrEmpty(desiredKey) || targetVol <= 0.001f) return;

            SoundBuffer buf = LoadWav(desiredKey);
            if (buf == null) return;

            ActiveVoice v = new ActiveVoice
            {
                Buffer = buf, Key = desiredKey, Category = cat,
                Position = 0, Pitch = 1.0f, Gain = 0.01f, TargetGain = targetVol,
                Pan = 0f, Loop = true, Active = true
            };
            lock (_mixLock) { _voices.Add(v); }
            currentVoice = v;
        }

        /// <summary>
        /// Animation-frame-synchronized player footsteps matching the exact surface under the player's feet.
        /// </summary>
        public void SyncPlayerFootstep(bool isWalking, float walkPhase, string biome, float px, float py, WorldManager world)
        {
            if (!isWalking)
            {
                _lastWalkStepIndex = -1;
                return;
            }
            int stepIdx = (int)Math.Floor(walkPhase / 1.55f);
            if (stepIdx == _lastWalkStepIndex) return;
            _lastWalkStepIndex = stepIdx;

            string stepWav = "Player/step_grass.wav";
            if (world.IsInteriorBiome(biome) || world.IsOnBridge(biome, px, py))
                stepWav = "Player/step_wood.wav";
            else if (biome == "Praia")
                stepWav = world.GetWaterSignedDistance(biome, px, py) < 0.35f ? "Player/step_water_shallow.wav" : "Player/step_sand.wav";
            else if (biome == "Mina")
                stepWav = "Player/step_stone.wav";
            else if (biome == "Vila")
                stepWav = WorldManager.IsVilaRoadTile((int)Math.Round(px), (int)Math.Round(py)) ? "Player/step_stone.wav" : "Player/step_grass.wav";
            else if (biome == "Montanha")
                stepWav = "Player/step_dirt.wav";
            else if (biome == "Fazenda")
                stepWav = (Math.Abs(py - 18f) < 1.2f || Math.Abs(px - 9f) < 1.2f) ? "Player/step_dirt.wav" : "Player/step_grass.wav";

            Play(stepWav, AudioCategory.Sfx, 0.52f, 0.12f, 0f, 140);
        }

        /// <summary>
        /// Updates continuous biome/weather ambient soundscapes + natural spatial cues for nearby animals & NPCs!
        /// </summary>
        public void UpdateWorldSoundscape(float dt, string biome, float px, float py, TimeSystem time, WorldManager world, AnimalManager animals, NPCSystem npcs, GameSettings settings)
        {
            SyncVolumes(settings);
            bool isInterior = world.IsInteriorBiome(biome);
            bool isNight = time.IsNightLightingActive();
            bool isRain = (time.Weather == WeatherType.Chuvoso);

            // 1. Continuous Biome Ambient Loop (smooth crossfade!)
            string biomeLoop = "";
            float biomeVol = 0.40f;
            if (biome == "Praia") { biomeLoop = "Water/ocean_waves_loop.wav"; biomeVol = 0.55f; }
            else if (biome == "Montanha") { biomeLoop = "Water/waterfall_loop.wav"; biomeVol = 0.42f; }
            else if (biome == "Fazenda") { biomeLoop = "Water/creek_flow_loop.wav"; biomeVol = 0.32f; }
            else if (biome == "Floresta") { biomeLoop = "Water/creek_flow_loop.wav"; biomeVol = 0.36f; }
            else if (biome == "Vila") { biomeLoop = "Weather/wind_gentle_loop.wav"; biomeVol = 0.25f; }
            else if (biome == "Mina") { biomeLoop = ""; }
            else if (isInterior) { biomeLoop = ""; }
            SetCrossfadeLoop(ref _biomeLoopVoice, ref _currentBiomeLoopKey, biomeLoop, AudioCategory.Ambience, biomeVol);

            // 2. Continuous Weather Loop (Rain attenuated inside houses!)
            string weatherLoop = "";
            float weatherVol = 0f;
            if (isRain && biome != "Mina")
            {
                weatherLoop = (time.Day % 2 == 0) ? "Weather/rain_heavy_loop.wav" : "Weather/rain_light_loop.wav";
                weatherVol = isInterior ? 0.18f : 0.48f;
            }
            else if (!isInterior && biome == "Montanha")
            {
                weatherLoop = "Weather/wind_strong_loop.wav";
                weatherVol = 0.32f;
            }
            SetCrossfadeLoop(ref _weatherLoopVoice, ref _currentWeatherLoopKey, weatherLoop, AudioCategory.Nature, weatherVol);

            // 3. Periodic Nature & Environment Cues per Biome & Time of Day
            _natureCueTimer -= dt;
            if (_natureCueTimer <= 0f)
            {
                _natureCueTimer = 3.2f + (float)_rng.NextDouble() * 4.5f;
                if (biome == "Mina")
                    Play(_rng.NextDouble() < 0.75 ? "Environment/mine_drip.wav" : "Environment/mine_rumble.wav", AudioCategory.Ambience, 0.55f, 0.12f, (float)(_rng.NextDouble() * 1.4 - 0.7), 600);
                else if (isInterior)
                    Play("Environment/interior_creak.wav", AudioCategory.Ambience, 0.28f, 0.10f, 0f, 1500);
                else if (biome == "Praia")
                    Play("Nature/seagulls.wav", AudioCategory.Nature, 0.48f, 0.10f, (float)(_rng.NextDouble() * 1.6 - 0.8), 1000);
                else if (isNight)
                    Play(_rng.NextDouble() < 0.65 ? "Nature/crickets_night.wav" : "Nature/frogs_water.wav", AudioCategory.Nature, 0.42f, 0.08f, (float)(_rng.NextDouble() * 1.2 - 0.6), 900);
                else if (!isRain)
                    Play(_rng.NextDouble() < 0.60 ? "Nature/birds_chirp.wav" : (_rng.NextDouble() < 0.5 ? "Nature/cicadas_day.wav" : "Nature/leaves_rustle.wav"),
                        AudioCategory.Nature, 0.44f, 0.12f, (float)(_rng.NextDouble() * 1.4 - 0.7), 900);
            }

            // 4. Spatial Animal Sounds synchronized with nearby animals & their active states!
            _animalCueTimer -= dt;
            if (_animalCueTimer <= 0f && animals != null && (biome == "Fazenda" || biome == "Floresta"))
            {
                _animalCueTimer = 2.6f + (float)_rng.NextDouble() * 3.8f;
                List<AnimalData> nearby = new List<AnimalData>();
                for (int i = 0; i < animals.Animals.Count; i++)
                {
                    AnimalData a = animals.Animals[i];
                    if (a.State == AnimalState.Dormindo) continue;
                    float dist = (float)Math.Sqrt((a.X - px) * (a.X - px) + (a.Y - py) * (a.Y - py));
                    if (dist <= 16f) nearby.Add(a);
                }
                if (nearby.Count > 0)
                {
                    AnimalData pick = nearby[_rng.Next(nearby.Count)];
                    string aWav = "Animals/chicken_cluck.wav";
                    if (pick.Species == AnimalSpecies.Galinha)
                        aWav = pick.State == AnimalState.Alimentando ? "Animals/chicken_scratch.wav" : (_rng.NextDouble() < 0.75 ? "Animals/chicken_cluck.wav" : "Animals/chicken_flap.wav");
                    else if (pick.Species == AnimalSpecies.Pato)
                        aWav = pick.State == AnimalState.Nadando ? "Animals/duck_swim.wav" : "Animals/duck_quack.wav";
                    else if (pick.Species == AnimalSpecies.Coelho)
                        aWav = pick.State == AnimalState.Fugindo ? "Animals/rabbit_flee.wav" : (pick.State == AnimalState.Alimentando ? "Animals/rabbit_eat.wav" : "Animals/rabbit_hop.wav");
                    else if (pick.Species == AnimalSpecies.Paca)
                        aWav = pick.State == AnimalState.Alimentando ? "Animals/paca_eat.wav" : "Animals/paca_rustle.wav";

                    PlaySpatial(aWav, AudioCategory.Animal, pick.X, pick.Y, px, py, 16f, 0.78f, 600);
                }
            }

            // 5. Spatial NPC Activity Sounds in Vila (Blacksmith anvil, Shop rustle, Fisherman nets, village chatter)
            _npcCueTimer -= dt;
            if (_npcCueTimer <= 0f && npcs != null && biome == "Vila" && !isNight)
            {
                _npcCueTimer = 3.8f + (float)_rng.NextDouble() * 4.2f;
                for (int i = 0; i < npcs.Villagers.Count; i++)
                {
                    NPCData n = npcs.Villagers[i];
                    if (n.Biome != "Vila" || n.Activity != NPCActivityState.Working) continue;
                    float dist = (float)Math.Sqrt((n.X - px) * (n.X - px) + (n.Y - py) * (n.Y - py));
                    if (dist > 15f) continue;

                    if (n.Id.Contains("Ferreiro")) { PlaySpatial("NPCs/forge_hammer.wav", AudioCategory.Sfx, n.X, n.Y, px, py, 15f, 0.75f, 900); break; }
                    if (n.Id.Contains("Vendedora")) { PlaySpatial("NPCs/shop_rustle.wav", AudioCategory.Sfx, n.X, n.Y, px, py, 14f, 0.60f, 900); break; }
                    if (n.Id.Contains("Pescador")) { PlaySpatial("NPCs/net_work.wav", AudioCategory.Sfx, n.X, n.Y, px, py, 14f, 0.60f, 900); break; }
                }
            }
        }

        public void Dispose()
        {
            StopMusic();
            _running = false;
        }
    }
}
