#if !ANDROID
using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace VilaYacanto.Updating
{
    /// <summary>
    /// Janela nativa e discreta de atualização para PC (Windows):
    /// - Aparece SOMENTE quando há uma versão mais recente confirmada no Google Drive.
    /// - Pergunta: "Uma nova atualização do Vila Yacanto está disponível! Deseja atualizar agora?"
    /// - Opções: "Atualizar agora" e "Atualizar depois".
    /// - Ao aceitar, baixa em segundo plano com barra de progresso, valida integridade,
    ///   faz backup dos saves e aplica a nova versão sem abrir navegador.
    /// </summary>
    public sealed class PcUpdateDialog : Form
    {
        private readonly PcUpdateCheckResult _update;
        private readonly string _gameRoot;
        private readonly Action _onDismissForSession;
        private readonly Action<string> _onReadyToRestart;

        private Label _lblTitle;
        private Label _lblMessage;
        private Label _lblVersionInfo;
        private ProgressBar _progressBar;
        private Label _lblProgressStatus;
        private Button _btnUpdateNow;
        private Button _btnLater;
        private CancellationTokenSource _cts;
        private bool _isUpdating;

        public PcUpdateDialog(
            PcUpdateCheckResult update,
            string gameRoot,
            Action onDismissForSession,
            Action<string> onReadyToRestart)
        {
            _update = update;
            _gameRoot = gameRoot;
            _onDismissForSession = onDismissForSession;
            _onReadyToRestart = onReadyToRestart;

            Text = "Atualização Disponível — Vila Yacanto";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(470, 235);
            BackColor = Color.FromArgb(40, 28, 19);
            ForeColor = Color.FromArgb(245, 236, 212);

            _lblTitle = new Label
            {
                Text = "Nova atualização do Vila Yacanto",
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 218, 96),
                Location = new Point(20, 16),
                Size = new Size(430, 26)
            };

            _lblMessage = new Label
            {
                Text = "Uma nova atualização do Vila Yacanto está disponível! Deseja atualizar agora?",
                Font = new Font("Segoe UI", 10f, FontStyle.Regular),
                ForeColor = Color.FromArgb(245, 236, 212),
                Location = new Point(20, 48),
                Size = new Size(430, 40)
            };

            string newVer = !string.IsNullOrEmpty(update.RemoteVersionName)
                ? ("v" + update.RemoteVersionName)
                : ("código " + update.RemoteVersionCode);
            string sizeInfo = update.ExpectedFileSizeBytes > 0
                ? ("  •  " + GoogleDriveUrlHelper.FormatBytes(update.ExpectedFileSizeBytes))
                : "";

            _lblVersionInfo = new Label
            {
                Text = string.Format("Instalada: v{0}  →  Nova: {1}{2}\nSeus saves, configurações e progresso serão preservados.",
                    update.InstalledVersionName, newVer, sizeInfo),
                Font = new Font("Segoe UI", 8.8f, FontStyle.Regular),
                ForeColor = Color.FromArgb(172, 232, 182),
                Location = new Point(20, 92),
                Size = new Size(430, 36)
            };

            _progressBar = new ProgressBar
            {
                Location = new Point(20, 136),
                Size = new Size(430, 22),
                Minimum = 0,
                Maximum = 100,
                Visible = false
            };

            _lblProgressStatus = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
                ForeColor = Color.FromArgb(228, 214, 184),
                Location = new Point(20, 162),
                Size = new Size(430, 20),
                Visible = false
            };

            _btnUpdateNow = new Button
            {
                Text = "Atualizar agora",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                BackColor = Color.FromArgb(42, 134, 68),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(20, 186),
                Size = new Size(205, 34)
            };
            _btnUpdateNow.FlatAppearance.BorderColor = Color.FromArgb(235, 202, 126);
            _btnUpdateNow.Click += (s, e) => BeginUpdateAsync();

            _btnLater = new Button
            {
                Text = "Atualizar depois",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                BackColor = Color.FromArgb(110, 74, 46),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(245, 186),
                Size = new Size(205, 34),
                Visible = !update.Mandatory
            };
            _btnLater.FlatAppearance.BorderColor = Color.FromArgb(235, 202, 126);
            _btnLater.Click += (s, e) =>
            {
                if (_isUpdating)
                {
                    if (_cts != null) _cts.Cancel();
                }
                else
                {
                    if (_onDismissForSession != null) _onDismissForSession();
                    Close();
                }
            };

            Controls.Add(_lblTitle);
            Controls.Add(_lblMessage);
            Controls.Add(_lblVersionInfo);
            Controls.Add(_progressBar);
            Controls.Add(_lblProgressStatus);
            Controls.Add(_btnUpdateNow);
            Controls.Add(_btnLater);

            FormClosing += (s, e) =>
            {
                if (_isUpdating && _cts != null) _cts.Cancel();
                if (!_isUpdating && _onDismissForSession != null) _onDismissForSession();
            };
        }

        private async void BeginUpdateAsync()
        {
            if (_isUpdating) return;
            _isUpdating = true;
            _cts = new CancellationTokenSource();

            _btnUpdateNow.Enabled = false;
            _btnLater.Visible = true;
            _btnLater.Text = "Cancelar";
            _progressBar.Visible = true;
            _progressBar.Value = 0;
            _lblProgressStatus.Visible = true;
            _lblProgressStatus.Text = "Iniciando download seguro...";

            PcUpdateInstallResult res = await PcUpdateDownloaderAndInstaller.DownloadValidateAndStageAsync(
                _update,
                _gameRoot,
                info =>
                {
                    if (IsDisposed || !IsHandleCreated) return;
                    try
                    {
                        BeginInvoke((Action)(() =>
                        {
                            if (IsDisposed) return;
                            _progressBar.Value = Math.Max(0, Math.Min(100, info.Percent));
                            string extra = info.TotalBytes > 0
                                ? string.Format(" ({0} / {1})", GoogleDriveUrlHelper.FormatBytes(info.BytesReceived), GoogleDriveUrlHelper.FormatBytes(info.TotalBytes))
                                : "";
                            _lblProgressStatus.Text = info.StatusText + extra;
                        }));
                    }
                    catch { }
                },
                _cts.Token);

            _isUpdating = false;
            if (IsDisposed) return;

            if (res.Success)
            {
                if (res.RestartRequired && _onReadyToRestart != null)
                {
                    _onReadyToRestart(res.ApplyScriptPath);
                }
                Close();
            }
            else
            {
                _btnUpdateNow.Enabled = true;
                _btnUpdateNow.Text = "Tentar novamente";
                _btnLater.Text = "Atualizar depois";
                _lblProgressStatus.ForeColor = Color.FromArgb(255, 175, 160);
                _lblProgressStatus.Text = string.IsNullOrEmpty(res.ErrorMessage)
                    ? "Não foi possível atualizar. A versão instalada foi mantida."
                    : res.ErrorMessage;
            }
        }
    }
}
#endif
