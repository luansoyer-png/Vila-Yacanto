using System;
using System.IO;
#if !ANDROID
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using WpfControls = System.Windows.Controls;
using WpfMedia = System.Windows.Media;
#endif

namespace VilaYacanto.Story
{
    /// <summary>
    /// Cross-platform fullscreen MP4 Intro Video Player for Vila Yacanto.
    /// - On PC (Windows): uses hardware-accelerated WPF MediaElement inside WinForms ElementHost (H.264 + AAC, Stretch.Uniform).
    /// - On Android (APK): delegates to MainActivity's native Android.Widget.VideoView overlay with touch skip button.
    /// Ensures zero BGM overlap, zero control leakage during playback, clean resource disposal, and skip support.
    /// </summary>
    public class IntroVideoPlayer : IDisposable
    {
        public const string RelativeVideoPath = "Assets/Video/Introducao.mp4";

        public bool IsPlaying { get; private set; }
        public bool WasSkipped { get; private set; }
        private Action _onCompleted;

        // Platform hook registered by Android MainActivity (receives fullPath and completion callback)
        public static Action<string, Action> AndroidVideoLauncher;
        public static Action AndroidVideoStopper;

#if !ANDROID
        private Panel _overlayPanel;
        private ElementHost _wpfHost;
        private WpfControls.MediaElement _mediaElement;
        private Button _skipButton;
        private Form _hostForm;
#endif

        public static string ResolveVideoPath(string baseDir)
        {
            if (string.IsNullOrEmpty(baseDir)) return "";
            string p = Path.Combine(baseDir, "Assets", "Video", "Introducao.mp4");
            return File.Exists(p) ? p : "";
        }

        public bool Play(string baseDir, object hostFormObj, Action onCompleted)
        {
            string fullPath = ResolveVideoPath(baseDir);
            if (string.IsNullOrEmpty(fullPath))
            {
                if (onCompleted != null) onCompleted();
                return false;
            }

            StopInternal(false);
            IsPlaying = true;
            WasSkipped = false;
            _onCompleted = onCompleted;

#if ANDROID
            if (AndroidVideoLauncher != null)
            {
                AndroidVideoLauncher(fullPath, () => CompletePlayback(false));
                return true;
            }
            CompletePlayback(false);
            return false;
#else
            Form form = hostFormObj as Form;
            if (form == null)
            {
                CompletePlayback(false);
                return false;
            }

            try
            {
                _hostForm = form;
                _overlayPanel = new Panel
                {
                    Dock = DockStyle.Fill,
                    BackColor = Color.Black
                };

                _mediaElement = new WpfControls.MediaElement
                {
                    LoadedBehavior = WpfControls.MediaState.Manual,
                    UnloadedBehavior = WpfControls.MediaState.Stop,
                    Stretch = WpfMedia.Stretch.Uniform,
                    Volume = 1.0,
                    Source = new Uri(fullPath, UriKind.Absolute)
                };
                _mediaElement.MediaEnded += (s, e) =>
                {
                    if (_hostForm != null && !_hostForm.IsDisposed)
                        _hostForm.BeginInvoke(new Action(() => CompletePlayback(false)));
                    else
                        CompletePlayback(false);
                };
                _mediaElement.MediaFailed += (s, e) =>
                {
                    if (_hostForm != null && !_hostForm.IsDisposed)
                        _hostForm.BeginInvoke(new Action(() => CompletePlayback(false)));
                    else
                        CompletePlayback(false);
                };

                WpfControls.Grid rootGrid = new WpfControls.Grid
                {
                    Background = WpfMedia.Brushes.Black
                };
                rootGrid.Children.Add(_mediaElement);

                _wpfHost = new ElementHost
                {
                    Dock = DockStyle.Fill,
                    Child = rootGrid,
                    BackColor = Color.Black
                };

                _skipButton = new Button
                {
                    Text = "Pular introdução  ▸",
                    Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                    ForeColor = Color.FromArgb(245, 232, 198),
                    BackColor = Color.FromArgb(52, 34, 20),
                    FlatStyle = FlatStyle.Flat,
                    Size = new Size(188, 40),
                    Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                    Cursor = Cursors.Hand,
                    TabStop = false
                };
                _skipButton.FlatAppearance.BorderColor = Color.FromArgb(214, 168, 74);
                _skipButton.FlatAppearance.BorderSize = 2;
                _skipButton.Click += (s, e) => Skip();

                _overlayPanel.Controls.Add(_skipButton);
                _overlayPanel.Controls.Add(_wpfHost);
                _skipButton.BringToFront();

                _hostForm.Controls.Add(_overlayPanel);
                _overlayPanel.BringToFront();
                _skipButton.Location = new Point(_overlayPanel.ClientSize.Width - _skipButton.Width - 26, _overlayPanel.ClientSize.Height - _skipButton.Height - 24);
                _overlayPanel.Resize += (s, e) =>
                {
                    if (_skipButton != null && _overlayPanel != null)
                        _skipButton.Location = new Point(_overlayPanel.ClientSize.Width - _skipButton.Width - 26, _overlayPanel.ClientSize.Height - _skipButton.Height - 24);
                };

                _mediaElement.Play();
                _hostForm.Focus();
                return true;
            }
            catch
            {
                CompletePlayback(false);
                return false;
            }
#endif
        }

        public void Skip()
        {
            if (!IsPlaying) return;
            WasSkipped = true;
#if ANDROID
            if (AndroidVideoStopper != null) AndroidVideoStopper();
#endif
            CompletePlayback(true);
        }

        private void CompletePlayback(bool skipped)
        {
            if (!IsPlaying) return;
            WasSkipped = skipped;
            Action cb = _onCompleted;
            StopInternal(true);
            if (cb != null) cb();
        }

        private void StopInternal(bool clearCallback)
        {
            IsPlaying = false;
            if (clearCallback) _onCompleted = null;
#if !ANDROID
            try
            {
                if (_mediaElement != null)
                {
                    _mediaElement.Stop();
                    _mediaElement.Close();
                    _mediaElement.Source = null;
                    _mediaElement = null;
                }
                if (_wpfHost != null)
                {
                    _wpfHost.Child = null;
                    _wpfHost.Dispose();
                    _wpfHost = null;
                }
                if (_skipButton != null)
                {
                    _skipButton.Dispose();
                    _skipButton = null;
                }
                if (_overlayPanel != null)
                {
                    if (_hostForm != null && !_hostForm.IsDisposed)
                        _hostForm.Controls.Remove(_overlayPanel);
                    _overlayPanel.Dispose();
                    _overlayPanel = null;
                }
                if (_hostForm != null && !_hostForm.IsDisposed)
                    _hostForm.Focus();
            }
            catch { }
#endif
        }

        public void Dispose()
        {
            StopInternal(true);
        }
    }
}
