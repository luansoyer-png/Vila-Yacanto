#if ANDROID
using System;
using System.IO;
using System.Threading;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Content.Res;
using Android.Graphics;
using Android.OS;
using Android.Views;
using Android.Widget;
using VilaYacanto.Cheats;
using VilaYacanto.Licensing;
using VilaYacanto.Story;
using VilaYacanto.UI;
using VilaYacanto.Updating;
using WinForms = System.Windows.Forms;

namespace VilaYacanto.AndroidApp
{
    [Activity(
        Label = "Vila Yacanto",
        MainLauncher = true,
        ScreenOrientation = ScreenOrientation.SensorLandscape,
        WindowSoftInputMode = SoftInput.AdjustResize,
        ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.KeyboardHidden | ConfigChanges.UiMode,
        Theme = "@android:style/Theme.NoTitleBar.Fullscreen")]
    public class MainActivity : Activity
    {
        private FrameLayout _rootContainer;
        private VilaYacantoAndroidView _gameView;
        private LicenseManager _licenseManager;
        private LicenseGateView _licenseGateView;
        private bool _licenseApproved;
        private FrameLayout _videoOverlay;
        private VideoView _videoView;
        private Action _activeVideoCallback;
        private string _gameDataRoot;
        private ApkUpdateManager _updater;
        private ApkUpdateOverlayView _updateOverlay;
        private const int ReqInstallPermissionCode = 4091;
        internal static MainActivity ActiveInstance;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            Window.AddFlags(WindowManagerFlags.KeepScreenOn | WindowManagerFlags.Fullscreen);
            if (Build.VERSION.SdkInt >= BuildVersionCodes.P)
            {
                WindowManagerLayoutParams lp = Window.Attributes;
                lp.LayoutInDisplayCutoutMode = LayoutInDisplayCutoutMode.ShortEdges;
                Window.Attributes = lp;
            }
            HideSystemUI();

            ActiveInstance = this;
            // Extract bundled APK Assets once per versionCode to private app storage (NEVER overwrites player saves!)
            _gameDataRoot = FilesDir.AbsolutePath;
            long installedVerCode = 1;
            string installedVerName = "1.1.0";
            try
            {
                PackageInfo pi = PackageManager.GetPackageInfo(PackageName, 0);
                if (pi != null)
                {
                    installedVerCode = Build.VERSION.SdkInt >= BuildVersionCodes.P ? pi.LongVersionCode : pi.VersionCode;
                    installedVerName = pi.VersionName ?? "1.1.0";
                }
            }
            catch { }
            EnsureAssetsExtracted(Assets, _gameDataRoot, installedVerCode);

            // Configure native Android confirmation dialog for WinForms MessageBox bridge
            WinForms.MessageBox.AndroidConfirmHandler = (text, caption, buttons) =>
            {
                return buttons == WinForms.MessageBoxButtons.YesNo ? WinForms.DialogResult.Yes : WinForms.DialogResult.OK;
            };

            _rootContainer = new FrameLayout(this);
            _rootContainer.SetBackgroundColor(Color.Rgb(18, 28, 20));
            SetContentView(_rootContainer);

            // Register native Android fullscreen VideoView launcher for Introducao.mp4!
            IntroVideoPlayer.AndroidVideoLauncher = LaunchAndroidIntroVideo;
            IntroVideoPlayer.AndroidVideoStopper = StopAndroidIntroVideo;

            // Register native Android Secret Cheat Console input dialog (opens virtual keyboard!)
            CheatManager.AndroidCheatPromptLauncher = onCommandEntered =>
            {
                RunOnUiThread(() =>
                {
                    try
                    {
                        var edit = new EditText(this)
                        {
                            Hint = "Ex: rico, criativo, invencivel, deus..."
                        };
                        edit.SetSingleLine(true);
                        edit.SetPadding(36, 24, 36, 24);
                        var dlg = new AlertDialog.Builder(this)
                            .SetTitle("Console Secreto — Vila Yacanto")
                            .SetMessage("Digite um comando secreto e toque em Executar:")
                            .SetView(edit)
                            .SetPositiveButton("Executar", (s, ev) =>
                            {
                                string text = edit.Text ?? "";
                                if (onCommandEntered != null) onCommandEntered(text);
                                HideSystemUI();
                            })
                            .SetNegativeButton("Cancelar", (s, ev) => HideSystemUI())
                            .Create();
                        if (dlg.Window != null)
                            dlg.Window.SetSoftInputMode(SoftInput.StateVisible);
                        dlg.Show();
                    }
                    catch { }
                });
            };

            // License Gate — MUST verify against the official Google Sheets service before creating the game view or loading saves!
            string androidId = "";
            try
            {
                androidId = global::Android.Provider.Settings.Secure.GetString(ContentResolver, global::Android.Provider.Settings.Secure.AndroidId) ?? "";
            }
            catch { }

            AndroidKeystoreLicenseStore secureStore = new AndroidKeystoreLicenseStore(this);
            _licenseManager = new LicenseManager(_gameDataRoot, androidId, null, secureStore, installedVerCode);

            // Se este dispositivo já possui licença local válida e nenhuma atualização exige revalidação,
            // libera o jogo IMEDIATAMENTE (inclusive 100% offline, sem exibir tela de licença nem erro de rede!).
            LicenseVerificationResult localAuth;
            bool requiresUpdateReval;
            if (_licenseManager.TryAuthorizeLocally(out localAuth, out requiresUpdateReval))
            {
                StartAuthorizedGameSession(installedVerCode, installedVerName);
                return;
            }

            _licenseGateView = new LicenseGateView(this, _licenseManager);
            _licenseGateView.OnLicenseApproved += res => RunOnUiThread(() => StartAuthorizedGameSession(installedVerCode, installedVerName));
            _rootContainer.AddView(_licenseGateView, new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent));
            _licenseGateView.BeginStartupCheck();
        }

        private void StartAuthorizedGameSession(long installedVerCode, string installedVerName)
        {
            if (_licenseApproved) return;
            _licenseApproved = true;

            if (_licenseGateView != null)
            {
                _rootContainer.RemoveView(_licenseGateView);
                _licenseGateView = null;
            }

            _rootContainer.SetBackgroundColor(Color.Black);

            _gameView = new VilaYacantoAndroidView(this, _gameDataRoot);
            _rootContainer.AddView(_gameView, new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent));

            // Pixel-Art Amazonian Update Banner & Download Progress Overlay (never hides Title Screen unnecessarily)
            _updateOverlay = new ApkUpdateOverlayView(this);
            _rootContainer.AddView(_updateOverlay, new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent));

            // Initialize Google Drive APK Updater & run automatic background check on launch!
            _updater = new ApkUpdateManager(_gameDataRoot, CacheDir.AbsolutePath, installedVerCode, installedVerName);
            _updater.OnUpdateAvailable += res => RunOnUiThread(() => _updateOverlay.ShowUpdateAvailable(res));
            _updater.OnProgressChanged += info => RunOnUiThread(() => _updateOverlay.UpdateDownloadProgress(info));

            _updateOverlay.OnStartUpdateClicked += () => StartApkDownloadAndInstallFlow();
            _updateOverlay.OnRetryClicked += () => StartApkDownloadAndInstallFlow();
            _updateOverlay.OnCancelDownloadClicked += () => _updater.CancelActiveDownload();
            _updateOverlay.OnOpenPermissionSettingsClicked += () => _updater.OpenInstallPermissionSettings(this, ReqInstallPermissionCode);

            System.Threading.Tasks.Task.Run(() => _updater.CheckForUpdateAsync());
        }

        private void StartApkDownloadAndInstallFlow()
        {
            if (_updater == null) return;
            System.Threading.Tasks.Task.Run(async () =>
            {
                ApkValidationResult val = await _updater.DownloadAndValidateAsync(_updater.LastCheckResult);
                if (val != null && val.IsValid && !string.IsNullOrEmpty(_updater.PendingValidatedApkPath))
                {
                    RunOnUiThread(() => ProceedToOfficialInstall(_updater.PendingValidatedApkPath));
                }
            });
        }

        private void ProceedToOfficialInstall(string validatedApkPath)
        {
            if (_updater == null) return;
            if (!_updater.CanRequestPackageInstalls(this))
            {
                _updater.OpenInstallPermissionSettings(this, ReqInstallPermissionCode);
                return;
            }
            string err;
            _updater.StartOfficialAndroidInstall(this, validatedApkPath, out err);
        }

        protected override void OnActivityResult(int requestCode, Result resultCode, Intent data)
        {
            base.OnActivityResult(requestCode, resultCode, data);
            if (requestCode == ReqInstallPermissionCode && _updater != null && !string.IsNullOrEmpty(_updater.PendingValidatedApkPath))
            {
                if (_updater.CanRequestPackageInstalls(this))
                {
                    ProceedToOfficialInstall(_updater.PendingValidatedApkPath);
                }
                else
                {
                    _updater.ReportInstallResult(false, "Permissão de instalação não concedida. Autorize nas configurações para atualizar.");
                }
            }
        }

        internal void HandlePackageInstallerBroadcast(Intent intent)
        {
            if (intent == null || _updater == null) return;
            int status = intent.GetIntExtra(PackageInstaller.ExtraStatus, (int)PackageInstallStatus.Failure);
            string msg = intent.GetStringExtra(PackageInstaller.ExtraStatusMessage) ?? "";

            if (status == (int)PackageInstallStatus.PendingUserAction)
            {
                Intent confirmIntent = (Intent)intent.GetParcelableExtra(Intent.ExtraIntent);
                if (confirmIntent != null)
                {
                    confirmIntent.AddFlags(ActivityFlags.NewTask);
                    StartActivity(confirmIntent);
                }
                return;
            }

            if (status == (int)PackageInstallStatus.Success)
            {
                _updater.ReportInstallResult(true, "Atualização instalada com sucesso!");
            }
            else if (status == (int)PackageInstallStatus.FailureAborted)
            {
                _updater.ReportInstallResult(false, "Instalação cancelada pelo usuário. Seus dados foram preservados.");
            }
            else if (status == (int)PackageInstallStatus.FailureConflict)
            {
                _updater.ReportInstallResult(false, "Assinatura incompatível com a versão instalada. Os dados atuais foram mantidos.");
            }
            else if (status == (int)PackageInstallStatus.FailureStorage)
            {
                _updater.ReportInstallResult(false, "Espaço insuficiente no aparelho para concluir a instalação.");
            }
            else if (status == (int)PackageInstallStatus.FailureInvalid)
            {
                _updater.ReportInstallResult(false, "APK inválido rejeitado pelo instalador do Android.");
            }
            else
            {
                _updater.ReportInstallResult(false, "Não foi possível concluir a instalação (" + msg + ").");
            }
        }

        private void LaunchAndroidIntroVideo(string fullPath, Action onDone)
        {
            RunOnUiThread(() =>
            {
                StopAndroidIntroVideo();
                _activeVideoCallback = onDone;

                _videoOverlay = new FrameLayout(this);
                _videoOverlay.SetBackgroundColor(Color.Black);
                _videoOverlay.Clickable = true; // Block all touches from reaching game world underneath!

                _videoView = new VideoView(this);
                FrameLayout.LayoutParams vlp = new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent);
                vlp.Gravity = GravityFlags.Center;
                _videoView.LayoutParameters = vlp;

                _videoView.Completion += (s, e) => FinishAndroidIntroVideo();
                _videoView.Error += (s, e) => FinishAndroidIntroVideo();

                Button skipBtn = new Button(this);
                skipBtn.Text = "Pular introdução  ▸";
                skipBtn.SetTextColor(Color.Rgb(245, 232, 198));
                skipBtn.SetBackgroundColor(Color.Argb(215, 58, 38, 22));
                skipBtn.SetPadding(28, 14, 28, 14);
                skipBtn.TextSize = 14f;
                FrameLayout.LayoutParams blp = new FrameLayout.LayoutParams(ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent);
                blp.Gravity = GravityFlags.Bottom | GravityFlags.Right;
                blp.SetMargins(0, 0, 48, 36);
                skipBtn.LayoutParameters = blp;
                skipBtn.Click += (s, e) => FinishAndroidIntroVideo();

                _videoOverlay.AddView(_videoView);
                _videoOverlay.AddView(skipBtn);
                _rootContainer.AddView(_videoOverlay, new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent));

                _videoView.SetVideoPath(fullPath);
                _videoView.Start();
            });
        }

        private void FinishAndroidIntroVideo()
        {
            Action cb = _activeVideoCallback;
            _activeVideoCallback = null;
            StopAndroidIntroVideo();
            if (cb != null) cb();
        }

        private void StopAndroidIntroVideo()
        {
            RunOnUiThread(() =>
            {
                try
                {
                    if (_videoView != null)
                    {
                        _videoView.StopPlayback();
                        _videoView.Suspend();
                        _videoView = null;
                    }
                    if (_videoOverlay != null && _rootContainer != null)
                    {
                        _rootContainer.RemoveView(_videoOverlay);
                        _videoOverlay = null;
                    }
                }
                catch { }
            });
        }

        private void HideSystemUI()
        {
            try
            {
                Window.DecorView.SystemUiVisibility = (StatusBarVisibility)(
                    SystemUiFlags.LayoutStable |
                    SystemUiFlags.LayoutHideNavigation |
                    SystemUiFlags.LayoutFullscreen |
                    SystemUiFlags.HideNavigation |
                    SystemUiFlags.Fullscreen |
                    SystemUiFlags.ImmersiveSticky);
            }
            catch { }
        }

        public override void OnWindowFocusChanged(bool hasFocus)
        {
            base.OnWindowFocusChanged(hasFocus);
            if (hasFocus) HideSystemUI();
        }

        protected override void OnPause()
        {
            base.OnPause();
            if (_gameView != null) _gameView.PauseGame();
        }

        protected override void OnResume()
        {
            base.OnResume();
            HideSystemUI();
            if (_gameView != null) _gameView.ResumeGame();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (_gameView != null) _gameView.ShutdownGame();
        }

        public override void OnBackPressed()
        {
            if (!_licenseApproved)
            {
                Finish();
                return;
            }
            if (_videoOverlay != null)
            {
                FinishAndroidIntroVideo();
                return;
            }
            if (_gameView != null) _gameView.HandleBackPressed();
        }

        private static void EnsureAssetsExtracted(AssetManager assets, string targetRoot, long versionCode)
        {
            string stampPath = System.IO.Path.Combine(targetRoot, ".assets_v" + versionCode + "_extracted");
            if (File.Exists(stampPath)
                && Directory.Exists(System.IO.Path.Combine(targetRoot, "Assets", "Video"))
                && File.Exists(System.IO.Path.Combine(targetRoot, "Assets", "Config", "license_config.json")))
                return;

            string assetsDest = System.IO.Path.Combine(targetRoot, "Assets");
            string[] rootFolders = { "Sprites", "Audio", "Data", "Video", "Config" };
            for (int i = 0; i < rootFolders.Length; i++)
            {
                try
                {
                    ExtractAssetFolder(assets, rootFolders[i], System.IO.Path.Combine(assetsDest, rootFolders[i]));
                }
                catch { }
            }
            File.WriteAllText(stampPath, versionCode.ToString());
        }

        private static void ExtractAssetFolder(AssetManager assets, string assetPath, string destDir)
        {
            string[] list = assets.List(assetPath);
            if (list == null || list.Length == 0)
            {
                // NEVER overwrite existing player save files or settings during an APK update!
                string fname = System.IO.Path.GetFileName(destDir);
                if (File.Exists(destDir) && (fname.StartsWith("save", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(fname, "settings.json", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(fname, "update_state.json", StringComparison.OrdinalIgnoreCase)))
                {
                    return;
                }
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(destDir));
                using (Stream input = assets.Open(assetPath))
                using (FileStream output = File.Create(destDir))
                    input.CopyTo(output);
                return;
            }

            Directory.CreateDirectory(destDir);
            for (int i = 0; i < list.Length; i++)
            {
                string childAsset = assetPath + "/" + list[i];
                string childDest = System.IO.Path.Combine(destDir, list[i]);
                ExtractAssetFolder(assets, childAsset, childDest);
            }
        }
    }

    [BroadcastReceiver(Enabled = true, Exported = false)]
    public class ApkInstallResultReceiver : BroadcastReceiver
    {
        public override void OnReceive(Context context, Intent intent)
        {
            MainActivity act = MainActivity.ActiveInstance;
            if (act != null)
                act.RunOnUiThread(() => act.HandlePackageInstallerBroadcast(intent));
        }
    }

    internal class VilaYacantoAndroidView : View
    {
        private readonly VilaYacantoWindow _gameForm;
        private readonly System.Drawing.Graphics _sharedGraphics;
        private readonly Handler _handler;
        private readonly Java.Lang.Runnable _frameLoop;
        private bool _running = true;

        // Responsive virtual landscape resolution (preserves crisp pixel art without black bars!)
        private int _virtualW = 1280;
        private int _virtualH = 720;
        private float _scaleX = 1f;
        private float _scaleY = 1f;

        // Touch gesture state (Tap, Long-Press, Drag-and-Drop, Two-Finger Pinch-to-Zoom)
        private float _downX, _downY;
        private long _downTimeMs;
        private bool _isDragging;
        private bool _longPressFired;
        private bool _isPinching;
        private bool _suppressTapUntilAllUp;
        private float _prevPinchSpan;

        public VilaYacantoAndroidView(Context context, string baseDir) : base(context)
        {
            Focusable = true;
            FocusableInTouchMode = true;

            // Point System.Environment.CurrentDirectory / AppDomain base to extracted APK assets & private saves!
            System.Environment.CurrentDirectory = baseDir;
            _gameForm = new VilaYacantoWindow(baseDir);
            _sharedGraphics = new System.Drawing.Graphics(null);

            _handler = new Handler(Looper.MainLooper);
            _frameLoop = new Java.Lang.Runnable(StepFrame);
            _handler.PostDelayed(_frameLoop, 16);
        }

        private void UpdateSafeInsetsFromWindow(int physW, int physH)
        {
            int sLeft = 10, sTop = 8, sRight = 10, sBottom = 8;
            try
            {
                if (RootWindowInsets != null)
                {
                    if (Build.VERSION.SdkInt >= BuildVersionCodes.R)
                    {
                        var sysBars = RootWindowInsets.GetInsets(WindowInsets.Type.SystemBars());
                        if (sysBars != null)
                        {
                            sLeft = Math.Max(sLeft, (int)Math.Ceiling(sysBars.Left / Math.Max(0.01f, _scaleX)) + 4);
                            sRight = Math.Max(sRight, (int)Math.Ceiling(sysBars.Right / Math.Max(0.01f, _scaleX)) + 4);
                            sBottom = Math.Max(sBottom, Math.Min(48, (int)Math.Ceiling(sysBars.Bottom / Math.Max(0.01f, _scaleY)) + 4));
                        }
                    }
                    else
                    {
                        sBottom = Math.Max(sBottom, Math.Min(48, (int)Math.Ceiling(RootWindowInsets.SystemWindowInsetBottom / Math.Max(0.01f, _scaleY)) + 4));
                    }
                    if (Build.VERSION.SdkInt >= BuildVersionCodes.P && RootWindowInsets.DisplayCutout != null)
                    {
                        DisplayCutout dc = RootWindowInsets.DisplayCutout;
                        sLeft = Math.Max(sLeft, (int)Math.Ceiling(dc.SafeInsetLeft / Math.Max(0.01f, _scaleX)) + 6);
                        sTop = Math.Max(sTop, (int)Math.Ceiling(dc.SafeInsetTop / Math.Max(0.01f, _scaleY)) + 4);
                        sRight = Math.Max(sRight, (int)Math.Ceiling(dc.SafeInsetRight / Math.Max(0.01f, _scaleX)) + 6);
                        sBottom = Math.Max(sBottom, (int)Math.Ceiling(dc.SafeInsetBottom / Math.Max(0.01f, _scaleY)) + 6);
                    }
                }
            }
            catch { }
            // Extra gentle horizontal inset on ultra-wide rounded-corner phones (>= 19:9)
            if (physW > 0 && physH > 0 && ((float)physW / physH) >= 2.0f)
            {
                sLeft = Math.Max(sLeft, 24);
                sRight = Math.Max(sRight, 18);
            }
            _gameForm.SetMobileSafeInsets(sLeft, sTop, sRight, sBottom);
        }

        protected override void OnSizeChanged(int w, int h, int oldw, int oldh)
        {
            base.OnSizeChanged(w, h, oldw, oldh);
            if (w <= 0 || h <= 0) return;

            // Adaptive landscape virtual height (720px) + exact screen aspect ratio -> ZERO black bars!
            _virtualH = 720;
            _virtualW = Math.Max(960, Math.Min(1680, (int)Math.Round(720.0 * w / h)));
            _scaleX = (float)w / _virtualW;
            _scaleY = (float)h / _virtualH;
            _gameForm.SetBounds(0, 0, _virtualW, _virtualH);
            UpdateSafeInsetsFromWindow(w, h);
        }

        private void StepFrame()
        {
            if (!_running) return;
            try
            {
                _gameForm.StepAndroidFrame();
                Invalidate();
            }
            catch { }
            _handler.PostDelayed(_frameLoop, 16);
        }

        protected override void OnDraw(Canvas canvas)
        {
            base.OnDraw(canvas);
            if (canvas == null) return;
            canvas.Save();
            canvas.Scale(_scaleX, _scaleY);
            _sharedGraphics.AttachCanvas(canvas);
            _gameForm.DispatchPaint(_sharedGraphics);
            canvas.Restore();
        }

        private static float CalcPinchSpan(MotionEvent e)
        {
            float dx = e.GetX(0) - e.GetX(1);
            float dy = e.GetY(0) - e.GetY(1);
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        public override bool OnTouchEvent(MotionEvent e)
        {
            if (e == null) return false;
            int vx = (int)Math.Round(e.GetX(0) / Math.Max(0.01f, _scaleX));
            int vy = (int)Math.Round(e.GetY(0) / Math.Max(0.01f, _scaleY));

            switch (e.ActionMasked)
            {
                case MotionEventActions.PointerDown:
                    if (e.PointerCount >= 2)
                    {
                        _isPinching = true;
                        _suppressTapUntilAllUp = true;
                        _prevPinchSpan = Math.Max(10f, CalcPinchSpan(e));
                        // Immediately cancel any walk/interaction/drag started by finger #1 so pinch NEVER triggers movement or attack!
                        _gameForm.CancelActiveTouchGesture();
                        _gameForm.DispatchMouseUp(WinForms.MouseButtons.Left, -999, -999);
                    }
                    return true;

                case MotionEventActions.Down:
                    _isPinching = false;
                    _suppressTapUntilAllUp = false;
                    _downX = vx;
                    _downY = vy;
                    _downTimeMs = Java.Lang.JavaSystem.CurrentTimeMillis();
                    _isDragging = false;
                    _longPressFired = false;
                    _gameForm.DispatchMouseMove(WinForms.MouseButtons.None, vx, vy);
                    _gameForm.DispatchMouseDown(WinForms.MouseButtons.Left, vx, vy);
                    return true;

                case MotionEventActions.Move:
                    if (_isPinching && e.PointerCount >= 2)
                    {
                        float curSpan = Math.Max(10f, CalcPinchSpan(e));
                        if (_prevPinchSpan > 10f)
                        {
                            float ratio = curSpan / _prevPinchSpan;
                            if (Math.Abs(ratio - 1.0f) > 0.004f)
                            {
                                _gameForm.ApplyPinchZoom(ratio);
                                _prevPinchSpan = curSpan;
                            }
                        }
                        return true;
                    }
                    if (_suppressTapUntilAllUp) return true;

                    float dist = (float)Math.Sqrt((vx - _downX) * (vx - _downX) + (vy - _downY) * (vy - _downY));
                    if (dist > 14f) _isDragging = true;
                    long heldMs = Java.Lang.JavaSystem.CurrentTimeMillis() - _downTimeMs;
                    if (!_isDragging && !_longPressFired && heldMs >= 480 && !_gameForm.IsDraggingInventoryItem)
                    {
                        _longPressFired = true;
                        // Long-press triggers right-click / contextual inspection or secondary action!
                        _gameForm.DispatchMouseDown(WinForms.MouseButtons.Right, vx, vy);
                    }
                    _gameForm.DispatchMouseMove(WinForms.MouseButtons.Left, vx, vy);
                    return true;

                case MotionEventActions.PointerUp:
                    if (e.PointerCount <= 2)
                    {
                        _isPinching = false;
                        _prevPinchSpan = 0f;
                    }
                    return true;

                case MotionEventActions.Up:
                case MotionEventActions.Cancel:
                    if (!_suppressTapUntilAllUp)
                        _gameForm.DispatchMouseUp(WinForms.MouseButtons.Left, vx, vy);
                    _isPinching = false;
                    _suppressTapUntilAllUp = false;
                    _prevPinchSpan = 0f;
                    return true;
            }
            return base.OnTouchEvent(e);
        }

        public void HandleBackPressed()
        {
            _gameForm.DispatchKeyDown(WinForms.Keys.Escape);
        }

        public void PauseGame()
        {
            _running = false;
            _gameForm.OnAndroidPause();
        }

        public void ResumeGame()
        {
            if (!_running)
            {
                _running = true;
                _gameForm.OnAndroidResume();
                _handler.PostDelayed(_frameLoop, 16);
            }
        }

        public void ShutdownGame()
        {
            _running = false;
            _gameForm.Close();
        }
    }
}
#endif
