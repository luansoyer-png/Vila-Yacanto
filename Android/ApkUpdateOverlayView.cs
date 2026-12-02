#if ANDROID
using System;
using Android.Content;
using Android.Graphics;
using Android.Views;
using VilaYacanto.Updating;

namespace VilaYacanto.AndroidApp
{
    /// <summary>
    /// Pixel-art Amazonian wooden & leaf update banner and real-time download progress overlay
    /// rendered natively over the Android Title Screen without hiding the game's artwork.
    /// </summary>
    internal class ApkUpdateOverlayView : View
    {
        public UpdateCheckResult CheckResult { get; private set; }
        public DownloadProgressInfo Progress { get; private set; }
        public bool IsBannerVisible { get; private set; }
        public bool IsProgressModalVisible { get; private set; }

        public event Action OnStartUpdateClicked;
        public event Action OnDismissClicked;
        public event Action OnCancelDownloadClicked;
        public event Action OnRetryClicked;
        public event Action OnOpenPermissionSettingsClicked;

        private RectF _btnPrimary = new RectF();
        private RectF _btnSecondary = new RectF();

        private readonly Paint _paint = new Paint { AntiAlias = true };
        private readonly Paint _textPaint = new Paint { AntiAlias = true };

        private string _lastShownUpdateKey = "";
        private string _dismissedUpdateKey = "";

        public ApkUpdateOverlayView(Context context) : base(context)
        {
            Visibility = ViewStates.Gone;
        }

        private static string BuildUpdateKey(UpdateCheckResult result)
        {
            if (result == null) return "";
            return result.RemoteVersionCode + "|" + (result.RemoteVersionName ?? "") + "|" + (result.RemoteETag ?? "");
        }

        public void ShowUpdateAvailable(UpdateCheckResult result)
        {
            // Só abre a janela quando houver resposta válida confirmando versão estritamente superior!
            if (result == null
                || !result.Success
                || !result.UpdateAvailable
                || result.CheckStatus != UpdateCheckStatus.ATUALIZACAO_DISPONIVEL)
            {
                HideAll();
                return;
            }

            string key = BuildUpdateKey(result);
            // Evita janelas duplicadas ou notificações repetidas para a mesma versão
            if (!string.IsNullOrEmpty(key) && (key == _lastShownUpdateKey && IsBannerVisible || key == _dismissedUpdateKey))
                return;

            _lastShownUpdateKey = key;
            CheckResult = result;
            IsBannerVisible = true;
            IsProgressModalVisible = false;
            Visibility = ViewStates.Visible;
            Invalidate();
        }

        public void UpdateDownloadProgress(DownloadProgressInfo info)
        {
            Progress = info;
            if (info == null) return;
            if (info.State == UpdateState.Downloading || info.State == UpdateState.Validating
                || info.State == UpdateState.ReadyToInstall || info.State == UpdateState.Installing
                || info.State == UpdateState.PermissionRequired || info.State == UpdateState.Error)
            {
                IsBannerVisible = false;
                IsProgressModalVisible = true;
                Visibility = ViewStates.Visible;
                Invalidate();
            }
            else if (info.State == UpdateState.Idle || info.State == UpdateState.Checking
                || info.State == UpdateState.UpToDate || info.State == UpdateState.ConnectionError)
            {
                // Nunca exibir janela/barra de progresso durante verificação, quando atualizado ou em erro de conexão!
                HideAll();
            }
        }

        public void HideAll()
        {
            IsBannerVisible = false;
            IsProgressModalVisible = false;
            Visibility = ViewStates.Gone;
            Invalidate();
        }

        protected override void OnDraw(Canvas canvas)
        {
            base.OnDraw(canvas);
            if (!IsBannerVisible && !IsProgressModalVisible) return;

            int w = Width;
            int h = Height;
            float dp = Resources.DisplayMetrics.Density;

            if (IsBannerVisible && CheckResult != null)
            {
                DrawAmazonianUpdateBanner(canvas, w, h, dp);
            }
            else if (IsProgressModalVisible && Progress != null)
            {
                DrawDownloadProgressModal(canvas, w, h, dp);
            }
        }

        private void DrawAmazonianWoodPanel(Canvas c, RectF r, float dp)
        {
            // Drop shadow
            _paint.SetStyle(Paint.Style.Fill);
            _paint.Color = Color.Argb(150, 8, 6, 4);
            c.DrawRoundRect(new RectF(r.Left + 4 * dp, r.Top + 5 * dp, r.Right + 4 * dp, r.Bottom + 5 * dp), 10 * dp, 10 * dp, _paint);

            // Rich dark Amazonian wood body
            _paint.Color = Color.Argb(242, 46, 31, 20);
            c.DrawRoundRect(r, 10 * dp, 10 * dp, _paint);

            // Outer pixel-art golden wood border
            _paint.SetStyle(Paint.Style.Stroke);
            _paint.StrokeWidth = 3 * dp;
            _paint.Color = Color.Rgb(198, 152, 66);
            c.DrawRoundRect(r, 10 * dp, 10 * dp, _paint);

            // Inner wood trim
            _paint.StrokeWidth = 1.5f * dp;
            _paint.Color = Color.Rgb(98, 68, 42);
            c.DrawRoundRect(new RectF(r.Left + 4 * dp, r.Top + 4 * dp, r.Right - 4 * dp, r.Bottom - 4 * dp), 7 * dp, 7 * dp, _paint);

            // Decorative Amazonian green leaf accents on top corners
            _paint.SetStyle(Paint.Style.Fill);
            _paint.Color = Color.Rgb(64, 156, 72);
            c.DrawOval(new RectF(r.Left + 6 * dp, r.Top - 5 * dp, r.Left + 26 * dp, r.Top + 9 * dp), _paint);
            c.DrawOval(new RectF(r.Right - 26 * dp, r.Top - 5 * dp, r.Right - 6 * dp, r.Top + 9 * dp), _paint);
            _paint.Color = Color.Rgb(98, 194, 88);
            c.DrawOval(new RectF(r.Left + 16 * dp, r.Top - 3 * dp, r.Left + 32 * dp, r.Top + 7 * dp), _paint);
        }

        private void DrawPixelButton(Canvas c, RectF r, string label, Color bg, float dp)
        {
            _paint.SetStyle(Paint.Style.Fill);
            _paint.Color = bg;
            c.DrawRoundRect(r, 6 * dp, 6 * dp, _paint);

            _paint.SetStyle(Paint.Style.Stroke);
            _paint.StrokeWidth = 2 * dp;
            _paint.Color = Color.Rgb(235, 202, 126);
            c.DrawRoundRect(r, 6 * dp, 6 * dp, _paint);

            _textPaint.Color = Color.White;
            _textPaint.TextSize = 13.5f * dp;
            _textPaint.FakeBoldText = true;
            _textPaint.TextAlign = Paint.Align.Center;
            float ty = r.CenterY() - ((_textPaint.Descent() + _textPaint.Ascent()) / 2f);
            c.DrawText(label, r.CenterX(), ty, _textPaint);
        }

        private void DrawAmazonianUpdateBanner(Canvas c, int w, int h, float dp)
        {
            // Discreet floating wooden banner on top-right so Title Screen & buttons remain visible!
            float bw = Math.Min(w * 0.44f, 390 * dp);
            float bh = 166 * dp;
            float bx = w - bw - 18 * dp;
            float by = 14 * dp;
            RectF card = new RectF(bx, by, bx + bw, by + bh);

            DrawAmazonianWoodPanel(c, card, dp);

            _textPaint.TextAlign = Paint.Align.Left;
            _textPaint.FakeBoldText = true;
            _textPaint.TextSize = 14.5f * dp;
            _textPaint.Color = Color.Rgb(255, 218, 96);
            c.DrawText("Uma nova atualização do Vila Yacanto", bx + 16 * dp, by + 26 * dp, _textPaint);
            c.DrawText("está disponível! Deseja atualizar agora?", bx + 16 * dp, by + 44 * dp, _textPaint);

            string newVer = !string.IsNullOrEmpty(CheckResult.RemoteVersionName)
                ? ("v" + CheckResult.RemoteVersionName)
                : (CheckResult.RemoteSizeBytes > 0 ? ("Nova compilação (" + ApkUpdateManager.FormatBytes(CheckResult.RemoteSizeBytes) + ")") : "Nova versão no Google Drive");

            _textPaint.FakeBoldText = false;
            _textPaint.TextSize = 12.5f * dp;
            _textPaint.Color = Color.Rgb(168, 236, 178);
            c.DrawText("Instalada: v" + CheckResult.InstalledVersionName + "   →   Nova: " + newVer, bx + 16 * dp, by + 68 * dp, _textPaint);

            _textPaint.TextSize = 11.5f * dp;
            _textPaint.Color = Color.Rgb(220, 206, 176);
            c.DrawText("Seus salvamentos e progresso serão preservados.", bx + 16 * dp, by + 88 * dp, _textPaint);

            float btnY = by + 104 * dp;
            float btnH = 44 * dp;
            if (CheckResult.Mandatory)
            {
                _btnPrimary = new RectF(bx + 16 * dp, btnY, bx + bw - 16 * dp, btnY + btnH);
                _btnSecondary = new RectF();
                DrawPixelButton(c, _btnPrimary, "ATUALIZAR AGORA", Color.Rgb(42, 134, 68), dp);
            }
            else
            {
                float half = (bw - 42 * dp) * 0.5f;
                _btnPrimary = new RectF(bx + 16 * dp, btnY, bx + 16 * dp + half, btnY + btnH);
                _btnSecondary = new RectF(bx + 26 * dp + half, btnY, bx + bw - 16 * dp, btnY + btnH);
                DrawPixelButton(c, _btnPrimary, "ATUALIZAR AGORA", Color.Rgb(42, 134, 68), dp);
                DrawPixelButton(c, _btnSecondary, "ATUALIZAR DEPOIS", Color.Rgb(110, 74, 46), dp);
            }
        }

        private void DrawDownloadProgressModal(Canvas c, int w, int h, float dp)
        {
            // Dim background
            _paint.SetStyle(Paint.Style.Fill);
            _paint.Color = Color.Argb(165, 8, 10, 14);
            c.DrawRect(0, 0, w, h, _paint);

            float mw = Math.Min(w * 0.72f, 520 * dp);
            float mh = 232 * dp;
            float mx = (w - mw) * 0.5f;
            float my = (h - mh) * 0.5f;
            RectF box = new RectF(mx, my, mx + mw, my + mh);

            DrawAmazonianWoodPanel(c, box, dp);

            _textPaint.TextAlign = Paint.Align.Left;
            _textPaint.FakeBoldText = true;
            _textPaint.TextSize = 17f * dp;
            _textPaint.Color = Progress.State == UpdateState.Error ? Color.Rgb(255, 132, 118) : Color.Rgb(255, 218, 96);
            string heading = Progress.State == UpdateState.Error ? "Falha na atualização"
                : (Progress.State == UpdateState.PermissionRequired ? "Permissão necessária"
                : "Baixando atualização do Vila Yacanto");
            c.DrawText(heading, mx + 20 * dp, my + 34 * dp, _textPaint);

            // Real horizontal progress bar
            RectF barBg = new RectF(mx + 20 * dp, my + 54 * dp, mx + mw - 20 * dp, my + 82 * dp);
            _paint.SetStyle(Paint.Style.Fill);
            _paint.Color = Color.Rgb(22, 16, 12);
            c.DrawRoundRect(barBg, 6 * dp, 6 * dp, _paint);

            float pct01 = Math.Max(0f, Math.Min(1f, Progress.Percent / 100f));
            if (pct01 > 0f)
            {
                RectF barFill = new RectF(barBg.Left + 2 * dp, barBg.Top + 2 * dp,
                    barBg.Left + 2 * dp + (barBg.Width() - 4 * dp) * pct01, barBg.Bottom - 2 * dp);
                _paint.Color = Progress.State == UpdateState.Error ? Color.Rgb(196, 66, 58) : Color.Rgb(66, 174, 88);
                c.DrawRoundRect(barFill, 4 * dp, 4 * dp, _paint);
            }
            _paint.SetStyle(Paint.Style.Stroke);
            _paint.StrokeWidth = 2 * dp;
            _paint.Color = Color.Rgb(198, 152, 66);
            c.DrawRoundRect(barBg, 6 * dp, 6 * dp, _paint);

            // Percentage text centered on bar
            _textPaint.TextAlign = Paint.Align.Center;
            _textPaint.TextSize = 13.5f * dp;
            _textPaint.Color = Color.White;
            c.DrawText(Progress.Percent + "%", barBg.CenterX(), barBg.CenterY() + 5 * dp, _textPaint);

            // Bytes & Speed line
            _textPaint.TextAlign = Paint.Align.Left;
            _textPaint.FakeBoldText = false;
            _textPaint.TextSize = 13f * dp;
            _textPaint.Color = Color.Rgb(245, 236, 212);
            string sizeLine = Progress.TotalBytes > 0
                ? string.Format("{0} de {1}", ApkUpdateManager.FormatBytes(Progress.BytesReceived), ApkUpdateManager.FormatBytes(Progress.TotalBytes))
                : (Progress.BytesReceived > 0 ? ApkUpdateManager.FormatBytes(Progress.BytesReceived) + " baixados" : "");
            if (Progress.SpeedBytesPerSec > 1024)
                sizeLine += string.Format("   •   {0}/s", ApkUpdateManager.FormatBytes((long)Progress.SpeedBytesPerSec));
            c.DrawText(sizeLine, mx + 20 * dp, my + 108 * dp, _textPaint);

            // Status / Error line (wrapped into 2 lines if long)
            _textPaint.Color = Progress.State == UpdateState.Error ? Color.Rgb(255, 196, 186) : Color.Rgb(178, 238, 188);
            string st = Progress.StatusText ?? "";
            if (st.Length > 62)
            {
                int split = st.LastIndexOf(' ', 62);
                if (split < 20) split = 62;
                c.DrawText(st.Substring(0, split), mx + 20 * dp, my + 132 * dp, _textPaint);
                c.DrawText(st.Substring(split).Trim(), mx + 20 * dp, my + 150 * dp, _textPaint);
            }
            else
            {
                c.DrawText(st, mx + 20 * dp, my + 134 * dp, _textPaint);
            }

            // Action buttons
            float btnY = my + mh - 58 * dp;
            float btnH = 42 * dp;
            float half = (mw - 52 * dp) * 0.5f;

            if (Progress.State == UpdateState.Downloading)
            {
                _btnPrimary = new RectF();
                _btnSecondary = new RectF(mx + mw - 180 * dp, btnY, mx + mw - 20 * dp, btnY + btnH);
                DrawPixelButton(c, _btnSecondary, "CANCELAR", Color.Rgb(148, 56, 48), dp);
            }
            else if (Progress.State == UpdateState.PermissionRequired)
            {
                _btnPrimary = new RectF(mx + 20 * dp, btnY, mx + 20 * dp + half, btnY + btnH);
                _btnSecondary = new RectF(mx + 32 * dp + half, btnY, mx + mw - 20 * dp, btnY + btnH);
                DrawPixelButton(c, _btnPrimary, "AUTORIZAR INSTALAÇÃO", Color.Rgb(42, 134, 68), dp);
                DrawPixelButton(c, _btnSecondary, "FECHAR", Color.Rgb(110, 74, 46), dp);
            }
            else if (Progress.State == UpdateState.Error)
            {
                _btnPrimary = new RectF(mx + 20 * dp, btnY, mx + 20 * dp + half, btnY + btnH);
                _btnSecondary = new RectF(mx + 32 * dp + half, btnY, mx + mw - 20 * dp, btnY + btnH);
                DrawPixelButton(c, _btnPrimary, "TENTAR NOVAMENTE", Color.Rgb(42, 134, 68), dp);
                DrawPixelButton(c, _btnSecondary, "FECHAR", Color.Rgb(110, 74, 46), dp);
            }
            else
            {
                _btnPrimary = new RectF();
                _btnSecondary = new RectF();
            }
        }

        public override bool OnTouchEvent(MotionEvent e)
        {
            if (!IsBannerVisible && !IsProgressModalVisible) return false;

            float x = e.GetX();
            float y = e.GetY();

            // When only the floating banner is visible, let touches outside the banner pass through to the Title Screen!
            if (IsBannerVisible && !IsProgressModalVisible)
            {
                float dp = Resources.DisplayMetrics.Density;
                float bw = Math.Min(Width * 0.44f, 390 * dp);
                RectF bannerBounds = new RectF(Width - bw - 18 * dp, 14 * dp, Width - 18 * dp, 180 * dp);
                if (!bannerBounds.Contains(x, y)) return false;
            }

            if (e.ActionMasked == MotionEventActions.Up)
            {
                if (IsBannerVisible)
                {
                    if (!_btnPrimary.IsEmpty && _btnPrimary.Contains(x, y))
                    {
                        if (OnStartUpdateClicked != null) OnStartUpdateClicked();
                        return true;
                    }
                    if (!_btnSecondary.IsEmpty && _btnSecondary.Contains(x, y))
                    {
                        _dismissedUpdateKey = BuildUpdateKey(CheckResult);
                        HideAll();
                        if (OnDismissClicked != null) OnDismissClicked();
                        return true;
                    }
                }
                else if (IsProgressModalVisible && Progress != null)
                {
                    if (!_btnPrimary.IsEmpty && _btnPrimary.Contains(x, y))
                    {
                        if (Progress.State == UpdateState.PermissionRequired)
                        {
                            if (OnOpenPermissionSettingsClicked != null) OnOpenPermissionSettingsClicked();
                        }
                        else if (Progress.State == UpdateState.Error)
                        {
                            if (OnRetryClicked != null) OnRetryClicked();
                        }
                        return true;
                    }
                    if (!_btnSecondary.IsEmpty && _btnSecondary.Contains(x, y))
                    {
                        if (Progress.State == UpdateState.Downloading)
                        {
                            if (OnCancelDownloadClicked != null) OnCancelDownloadClicked();
                        }
                        else
                        {
                            HideAll();
                        }
                        return true;
                    }
                }
            }
            return true;
        }
    }
}
#endif
