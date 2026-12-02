using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace VilaYacanto.Updating
{
    /// <summary>
    /// Os quatro estados oficiais da verificação de atualização de Vila Yacanto (PC e Android).
    /// </summary>
    public enum UpdateCheckStatus
    {
        VERIFICANDO = 0,
        ATUALIZADO = 1,
        ATUALIZACAO_DISPONIVEL = 2,
        ERRO_DE_CONEXAO = 3
    }

    public enum PcUpdateInstallStage
    {
        Idle = 0,
        Downloading = 1,
        Validating = 2,
        BackingUp = 3,
        Installing = 4,
        Completed = 5,
        CompletedRestartRequired = 6,
        Cancelled = 7,
        Failed = 8
    }

    [Serializable]
    public class UpdateEndpointConfig
    {
        public string AndroidManifestUrl { get; set; }
        public string PcManifestUrl { get; set; }
        public string GoogleDriveAndroidManifestFileId { get; set; }
        public string GoogleDrivePcManifestFileId { get; set; }
        public int TimeoutSeconds { get; set; }

        public UpdateEndpointConfig()
        {
            AndroidManifestUrl = "";
            PcManifestUrl = "";
            GoogleDriveAndroidManifestFileId = "";
            GoogleDrivePcManifestFileId = "";
            TimeoutSeconds = 12;
        }
    }

    [Serializable]
    public class RemoteVersionManifest
    {
        public string AppName { get; set; }
        public long VersionCode { get; set; }
        public string VersionName { get; set; }
        public string DownloadUrl { get; set; }
        public string ApkUrl { get; set; }
        public long FileSizeBytes { get; set; }
        public string Sha256 { get; set; }
        public string ReleaseNotes { get; set; }
        public bool Mandatory { get; set; }
        public bool RequiresLicenseRevalidation { get; set; }
    }

    public class PcUpdateCheckResult
    {
        public UpdateCheckStatus Status { get; set; }
        public bool UpdateAvailable { get; set; }
        public bool Mandatory { get; set; }
        public bool RequiresLicenseRevalidation { get; set; }
        public long InstalledVersionCode { get; set; }
        public string InstalledVersionName { get; set; }
        public long RemoteVersionCode { get; set; }
        public string RemoteVersionName { get; set; }
        public string DownloadUrl { get; set; }
        public long ExpectedFileSizeBytes { get; set; }
        public string ExpectedSha256 { get; set; }
        public string ReleaseNotes { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class PcUpdateProgressInfo
    {
        public PcUpdateInstallStage Stage { get; set; }
        public int Percent { get; set; }
        public long BytesReceived { get; set; }
        public long TotalBytes { get; set; }
        public double SpeedBytesPerSec { get; set; }
        public string StatusText { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class PcUpdateInstallResult
    {
        public bool Success { get; set; }
        public bool RestartRequired { get; set; }
        public string BackupDirectory { get; set; }
        public string ValidatedDownloadPath { get; set; }
        public string ComputedSha256 { get; set; }
        public string ApplyScriptPath { get; set; }
        public string ErrorMessage { get; set; }
    }

    /// <summary>
    /// Utilitário compartilhado (PC + Android) para converter links de compartilhamento do Google Drive
    /// em URLs de download direto sem exigir login, navegador ou autorização do jogador, além de
    /// resolver páginas HTML intermediárias de confirmação de arquivos grandes e validar SHA-256.
    /// </summary>
    public static class GoogleDriveUrlHelper
    {
        public static bool IsGoogleDriveUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return false;
            return url.IndexOf("drive.google.com", StringComparison.OrdinalIgnoreCase) >= 0
                || url.IndexOf("drive.usercontent.google.com", StringComparison.OrdinalIgnoreCase) >= 0
                || url.IndexOf("docs.google.com", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static string ExtractFileId(string urlOrId)
        {
            if (string.IsNullOrWhiteSpace(urlOrId)) return "";
            string trimmed = urlOrId.Trim();
            Match m = Regex.Match(trimmed, @"/file/d/([a-zA-Z0-9_-]+)");
            if (m.Success) return m.Groups[1].Value;
            m = Regex.Match(trimmed, @"[?&]id=([a-zA-Z0-9_-]+)");
            if (m.Success) return m.Groups[1].Value;
            if (Regex.IsMatch(trimmed, @"^[a-zA-Z0-9_-]{15,}$"))
                return trimmed;
            return "";
        }

        public static string BuildDirectDownloadUrl(string fileId)
        {
            string id = ExtractFileId(fileId);
            if (string.IsNullOrEmpty(id)) return "";
            return "https://drive.usercontent.google.com/download?id=" + id + "&export=download&confirm=t";
        }

        public static string NormalizeDirectDownloadUrl(string urlOrFileId)
        {
            if (string.IsNullOrWhiteSpace(urlOrFileId)) return "";
            string trimmed = urlOrFileId.Trim();
            if (trimmed.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                || trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                if (IsGoogleDriveUrl(trimmed))
                {
                    string id = ExtractFileId(trimmed);
                    if (!string.IsNullOrEmpty(id))
                        return BuildDirectDownloadUrl(id);
                }
                return trimmed;
            }
            string rawId = ExtractFileId(trimmed);
            return !string.IsNullOrEmpty(rawId) ? BuildDirectDownloadUrl(rawId) : trimmed;
        }

        public static string TryExtractConfirmedDownloadUrlFromHtml(string html, string fallbackFileId)
        {
            if (string.IsNullOrEmpty(html)) return null;
            string action = "https://drive.usercontent.google.com/download";
            Match formMatch = Regex.Match(html, @"<form[^>]*id=[""']download-form[""'][^>]*action=[""']([^""']+)[""']", RegexOptions.IgnoreCase);
            if (formMatch.Success)
                action = WebUtility.HtmlDecode(formMatch.Groups[1].Value);

            MatchCollection inputs = Regex.Matches(html, @"<input[^>]*type=[""']hidden[""'][^>]*name=[""']([^""']+)[""'][^>]*value=[""']([^""']*)[""']", RegexOptions.IgnoreCase);
            if (inputs.Count > 0)
            {
                List<string> queryParts = new List<string>();
                for (int i = 0; i < inputs.Count; i++)
                {
                    string k = Uri.EscapeDataString(WebUtility.HtmlDecode(inputs[i].Groups[1].Value));
                    string v = Uri.EscapeDataString(WebUtility.HtmlDecode(inputs[i].Groups[2].Value));
                    queryParts.Add(k + "=" + v);
                }
                return action + (action.Contains("?") ? "&" : "?") + string.Join("&", queryParts.ToArray());
            }

            Match confirmMatch = Regex.Match(html, @"confirm=([0-9A-Za-z_-]+)", RegexOptions.IgnoreCase);
            if (confirmMatch.Success)
            {
                string id = ExtractFileId(fallbackFileId);
                if (!string.IsNullOrEmpty(id))
                    return string.Format("https://drive.usercontent.google.com/download?id={0}&export=download&confirm={1}", id, confirmMatch.Groups[1].Value);
            }
            return null;
        }

        public static string ComputeFileSha256(string filePath)
        {
            using (SHA256 sha = SHA256.Create())
            using (FileStream fs = File.OpenRead(filePath))
            {
                byte[] hash = sha.ComputeHash(fs);
                StringBuilder sb = new StringBuilder(hash.Length * 2);
                for (int i = 0; i < hash.Length; i++)
                    sb.Append(hash[i].ToString("X2"));
                return sb.ToString();
            }
        }

        public static string FormatBytes(long bytes)
        {
            if (bytes < 1024) return bytes + " B";
            double kb = bytes / 1024.0;
            if (kb < 1024.0) return kb.ToString("0.0") + " KB";
            double mb = kb / 1024.0;
            return mb.ToString("0.00") + " MB";
        }
    }

    /// <summary>
    /// Comparador autoritativo de versões usado tanto no Android quanto no PC.
    /// Regra estrita:
    /// - Prioriza sempre versionCode numérico (remoteCode > installedCode).
    /// - Se remoteCode <= installedCode, retorna SEMPRE ATUALIZADO (nunca oferece downgrade).
    /// - Se não houver remoteCode, compara versão semântica (Major.Minor.Patch) estritamente maior.
    /// - Nunca dispara falso positivo quando não há confirmação de versão superior.
    /// </summary>
    public static class UpdateVersionComparator
    {
        public static UpdateCheckStatus EvaluateVersion(
            long installedVersionCode,
            string installedVersionName,
            long remoteVersionCode,
            string remoteVersionName,
            out bool hasAuthoritativeRemoteVersion)
        {
            if (remoteVersionCode > 0)
            {
                hasAuthoritativeRemoteVersion = true;
                return remoteVersionCode > installedVersionCode
                    ? UpdateCheckStatus.ATUALIZACAO_DISPONIVEL
                    : UpdateCheckStatus.ATUALIZADO;
            }

            Version remoteVer, installedVer;
            if (TryParseSemanticVersion(remoteVersionName, out remoteVer)
                && TryParseSemanticVersion(installedVersionName, out installedVer))
            {
                hasAuthoritativeRemoteVersion = true;
                return remoteVer > installedVer
                    ? UpdateCheckStatus.ATUALIZACAO_DISPONIVEL
                    : UpdateCheckStatus.ATUALIZADO;
            }

            hasAuthoritativeRemoteVersion = false;
            return UpdateCheckStatus.ATUALIZADO;
        }

        public static bool TryParseSemanticVersion(string versionText, out Version parsed)
        {
            parsed = null;
            if (string.IsNullOrWhiteSpace(versionText)) return false;
            string clean = versionText.Trim();
            if (clean.StartsWith("v", StringComparison.OrdinalIgnoreCase))
                clean = clean.Substring(1).Trim();
            if (!clean.Contains("."))
                clean += ".0";
            return Version.TryParse(clean, out parsed);
        }

        public static UpdateEndpointConfig LoadEndpointConfig(string dataRoot)
        {
            UpdateEndpointConfig cfg = new UpdateEndpointConfig();
            try
            {
                if (string.IsNullOrEmpty(dataRoot)) return cfg;
                string path = Path.Combine(dataRoot, "Assets", "Config", "update_config.json");
                if (File.Exists(path))
                {
                    string json = File.ReadAllText(path, Encoding.UTF8);
                    UpdateEndpointConfig loaded = new JavaScriptSerializer().Deserialize<UpdateEndpointConfig>(json);
                    if (loaded != null)
                    {
                        cfg.AndroidManifestUrl = (loaded.AndroidManifestUrl ?? "").Trim();
                        cfg.PcManifestUrl = (loaded.PcManifestUrl ?? "").Trim();
                        cfg.GoogleDriveAndroidManifestFileId = (loaded.GoogleDriveAndroidManifestFileId ?? "").Trim();
                        cfg.GoogleDrivePcManifestFileId = (loaded.GoogleDrivePcManifestFileId ?? "").Trim();

                        if (string.IsNullOrEmpty(cfg.AndroidManifestUrl) && !string.IsNullOrEmpty(cfg.GoogleDriveAndroidManifestFileId))
                            cfg.AndroidManifestUrl = GoogleDriveUrlHelper.BuildDirectDownloadUrl(cfg.GoogleDriveAndroidManifestFileId);
                        else if (!string.IsNullOrEmpty(cfg.AndroidManifestUrl))
                            cfg.AndroidManifestUrl = GoogleDriveUrlHelper.NormalizeDirectDownloadUrl(cfg.AndroidManifestUrl);

                        if (string.IsNullOrEmpty(cfg.PcManifestUrl) && !string.IsNullOrEmpty(cfg.GoogleDrivePcManifestFileId))
                            cfg.PcManifestUrl = GoogleDriveUrlHelper.BuildDirectDownloadUrl(cfg.GoogleDrivePcManifestFileId);
                        else if (!string.IsNullOrEmpty(cfg.PcManifestUrl))
                            cfg.PcManifestUrl = GoogleDriveUrlHelper.NormalizeDirectDownloadUrl(cfg.PcManifestUrl);

                        if (loaded.TimeoutSeconds >= 5 && loaded.TimeoutSeconds <= 60)
                            cfg.TimeoutSeconds = loaded.TimeoutSeconds;
                    }
                }
            }
            catch { }
            return cfg;
        }
    }

    /// <summary>
    /// Verificador silencioso de atualizações pelo Google Drive para a versão PC (Windows) de Vila Yacanto.
    /// - Roda 100% em segundo plano sem abrir navegador, Google Drive ou qualquer janela visível.
    /// - Nunca exibe erro em modo offline ou servidor indisponível.
    /// - Pergunta somente quando existe uma versão estritamente superior.
    /// - Respeita "Atualizar depois" durante toda a sessão atual.
    /// </summary>
    public class PcUpdateChecker
    {
        public const long CurrentPcVersionCode = 34;
        public const string CurrentPcVersionName = "4.1.0";

        public long InstalledVersionCode { get; set; }
        public string InstalledVersionName { get; set; }
        public string ManifestUrl { get; set; }
        public int TimeoutSeconds { get; set; }

        public UpdateCheckStatus CurrentStatus { get; private set; }
        public PcUpdateCheckResult LastResult { get; private set; }
        public bool DismissedForCurrentSession { get; private set; }

        internal bool AllowInsecureLoopbackForTests { get; set; }

        private int _checkInFlight = 0;
        private string _lastNotifiedVersionKey = "";

        public event Action<PcUpdateCheckResult> OnUpdateAvailable;
        public event Action<UpdateCheckStatus> OnStatusChanged;

        public PcUpdateChecker(string dataRoot, long installedCode = CurrentPcVersionCode, string installedName = CurrentPcVersionName, string manifestUrlOverride = null)
        {
            InstalledVersionCode = installedCode > 0 ? installedCode : CurrentPcVersionCode;
            InstalledVersionName = string.IsNullOrWhiteSpace(installedName) ? CurrentPcVersionName : installedName.Trim();
            UpdateEndpointConfig cfg = UpdateVersionComparator.LoadEndpointConfig(dataRoot);
            string rawUrl = !string.IsNullOrWhiteSpace(manifestUrlOverride) ? manifestUrlOverride.Trim() : cfg.PcManifestUrl;
            ManifestUrl = GoogleDriveUrlHelper.NormalizeDirectDownloadUrl(rawUrl);
            TimeoutSeconds = cfg.TimeoutSeconds > 0 ? cfg.TimeoutSeconds : 12;
            CurrentStatus = UpdateCheckStatus.ATUALIZADO;
        }

        public void DismissForCurrentSession()
        {
            DismissedForCurrentSession = true;
        }

        public Task<PcUpdateCheckResult> CheckForUpdateAsync()
        {
            return Task.Run(() => CheckInternal());
        }

        private PcUpdateCheckResult CheckInternal()
        {
            if (Interlocked.CompareExchange(ref _checkInFlight, 1, 0) != 0)
            {
                return LastResult ?? new PcUpdateCheckResult
                {
                    Status = CurrentStatus,
                    UpdateAvailable = false,
                    InstalledVersionCode = InstalledVersionCode,
                    InstalledVersionName = InstalledVersionName
                };
            }

            try
            {
                SetStatus(UpdateCheckStatus.VERIFICANDO);

                if (string.IsNullOrWhiteSpace(ManifestUrl))
                {
                    return Finish(new PcUpdateCheckResult
                    {
                        Status = UpdateCheckStatus.ATUALIZADO,
                        UpdateAvailable = false,
                        InstalledVersionCode = InstalledVersionCode,
                        InstalledVersionName = InstalledVersionName
                    });
                }

                string normalizedUrl = GoogleDriveUrlHelper.NormalizeDirectDownloadUrl(ManifestUrl);
                Uri uri;
                bool validUri = Uri.TryCreate(normalizedUrl, UriKind.Absolute, out uri)
                    && (uri.Scheme.Equals("https", StringComparison.OrdinalIgnoreCase)
                        || (AllowInsecureLoopbackForTests && uri.Scheme.Equals("http", StringComparison.OrdinalIgnoreCase) && uri.IsLoopback));

                if (!validUri)
                {
                    return Finish(new PcUpdateCheckResult
                    {
                        Status = UpdateCheckStatus.ERRO_DE_CONEXAO,
                        UpdateAvailable = false,
                        InstalledVersionCode = InstalledVersionCode,
                        InstalledVersionName = InstalledVersionName,
                        ErrorMessage = "URL do manifesto de atualização inválida."
                    });
                }

                string json;
                try
                {
                    json = FetchTextSilent(uri, TimeoutSeconds * 1000);
                    // Se o Google Drive devolveu página HTML de confirmação, segue o link confirmado automaticamente
                    if (!string.IsNullOrWhiteSpace(json) && json.TrimStart().StartsWith("<"))
                    {
                        string confirmed = GoogleDriveUrlHelper.TryExtractConfirmedDownloadUrlFromHtml(json, ManifestUrl);
                        Uri confirmedUri;
                        if (!string.IsNullOrEmpty(confirmed) && Uri.TryCreate(confirmed, UriKind.Absolute, out confirmedUri)
                            && (confirmedUri.Scheme.Equals("https", StringComparison.OrdinalIgnoreCase)
                                || (AllowInsecureLoopbackForTests && confirmedUri.IsLoopback)))
                        {
                            json = FetchTextSilent(confirmedUri, TimeoutSeconds * 1000);
                        }
                    }
                }
                catch (Exception ex)
                {
                    return Finish(new PcUpdateCheckResult
                    {
                        Status = UpdateCheckStatus.ERRO_DE_CONEXAO,
                        UpdateAvailable = false,
                        InstalledVersionCode = InstalledVersionCode,
                        InstalledVersionName = InstalledVersionName,
                        ErrorMessage = "Não foi possível consultar atualizações: " + ex.Message
                    });
                }

                if (string.IsNullOrWhiteSpace(json) || !json.TrimStart().StartsWith("{"))
                {
                    return Finish(new PcUpdateCheckResult
                    {
                        Status = UpdateCheckStatus.ERRO_DE_CONEXAO,
                        UpdateAvailable = false,
                        InstalledVersionCode = InstalledVersionCode,
                        InstalledVersionName = InstalledVersionName,
                        ErrorMessage = "Resposta inválida do servidor de atualização."
                    });
                }

                RemoteVersionManifest manifest;
                try
                {
                    manifest = new JavaScriptSerializer().Deserialize<RemoteVersionManifest>(json);
                }
                catch
                {
                    return Finish(new PcUpdateCheckResult
                    {
                        Status = UpdateCheckStatus.ERRO_DE_CONEXAO,
                        UpdateAvailable = false,
                        InstalledVersionCode = InstalledVersionCode,
                        InstalledVersionName = InstalledVersionName,
                        ErrorMessage = "Manifesto JSON inválido."
                    });
                }

                if (manifest == null)
                {
                    return Finish(new PcUpdateCheckResult
                    {
                        Status = UpdateCheckStatus.ERRO_DE_CONEXAO,
                        UpdateAvailable = false,
                        InstalledVersionCode = InstalledVersionCode,
                        InstalledVersionName = InstalledVersionName,
                        ErrorMessage = "Manifesto vazio."
                    });
                }

                bool hasAuthVer;
                UpdateCheckStatus status = UpdateVersionComparator.EvaluateVersion(
                    InstalledVersionCode,
                    InstalledVersionName,
                    manifest.VersionCode,
                    manifest.VersionName,
                    out hasAuthVer);

                string rawDl = !string.IsNullOrWhiteSpace(manifest.DownloadUrl) ? manifest.DownloadUrl : (manifest.ApkUrl ?? "");
                PcUpdateCheckResult res = new PcUpdateCheckResult
                {
                    Status = status,
                    UpdateAvailable = (status == UpdateCheckStatus.ATUALIZACAO_DISPONIVEL),
                    Mandatory = manifest.Mandatory,
                    RequiresLicenseRevalidation = manifest.RequiresLicenseRevalidation,
                    InstalledVersionCode = InstalledVersionCode,
                    InstalledVersionName = InstalledVersionName,
                    RemoteVersionCode = manifest.VersionCode,
                    RemoteVersionName = manifest.VersionName ?? "",
                    DownloadUrl = GoogleDriveUrlHelper.NormalizeDirectDownloadUrl(rawDl),
                    ExpectedFileSizeBytes = manifest.FileSizeBytes,
                    ExpectedSha256 = (manifest.Sha256 ?? "").Trim(),
                    ReleaseNotes = manifest.ReleaseNotes ?? ""
                };

                Finish(res);

                if (!DismissedForCurrentSession && res.UpdateAvailable && res.Status == UpdateCheckStatus.ATUALIZACAO_DISPONIVEL)
                {
                    string key = res.RemoteVersionCode + "|" + res.RemoteVersionName;
                    if (!string.Equals(_lastNotifiedVersionKey, key, StringComparison.Ordinal))
                    {
                        _lastNotifiedVersionKey = key;
                        if (OnUpdateAvailable != null) OnUpdateAvailable(res);
                    }
                }

                return res;
            }
            finally
            {
                Interlocked.Exchange(ref _checkInFlight, 0);
            }
        }

        private static string FetchTextSilent(Uri uri, int timeoutMs)
        {
#if !ANDROID
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
#endif
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(uri);
            req.Method = "GET";
            req.Accept = "application/json,text/plain,*/*";
            req.UserAgent = "VilaYacanto-Updater/2.0";
            req.Timeout = timeoutMs;
            req.ReadWriteTimeout = timeoutMs;
            req.AllowAutoRedirect = true;
            using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
            {
                if ((int)resp.StatusCode < 200 || (int)resp.StatusCode >= 300)
                    throw new IOException("HTTP " + (int)resp.StatusCode);
                using (Stream st = resp.GetResponseStream())
                using (StreamReader sr = new StreamReader(st, Encoding.UTF8))
                    return sr.ReadToEnd();
            }
        }

        private void SetStatus(UpdateCheckStatus st)
        {
            CurrentStatus = st;
            if (OnStatusChanged != null) OnStatusChanged(st);
        }

        private PcUpdateCheckResult Finish(PcUpdateCheckResult res)
        {
            LastResult = res;
            SetStatus(res.Status);
            return res;
        }
    }

    /// <summary>
    /// Motor de download em segundo plano, validação de integridade (tamanho + SHA-256),
    /// backup de saves/configurações e instalação segura para PC (Windows).
    /// - Nunca substitui arquivos por downloads incompletos ou corrompidos.
    /// - Preserva 100% dos saves, configurações e progresso do jogador.
    /// - Em caso de falha, mantém a versão anterior intacta e funcional.
    /// </summary>
    public static class PcUpdateDownloaderAndInstaller
    {
        public static bool BackupPlayerDataAndExecutable(string gameRoot, out string backupDir, out string error)
        {
            backupDir = "";
            error = "";
            try
            {
                string dataDir = Path.Combine(gameRoot, "Assets", "Data");
                string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                backupDir = Path.Combine(dataDir, "Backup_PreUpdate", "v" + PcUpdateChecker.CurrentPcVersionName + "_" + stamp);
                Directory.CreateDirectory(backupDir);

                if (Directory.Exists(dataDir))
                {
                    foreach (string f in Directory.GetFiles(dataDir, "*.json"))
                    {
                        string name = Path.GetFileName(f);
                        File.Copy(f, Path.Combine(backupDir, name), true);
                    }
                }

                string exePath = Path.Combine(gameRoot, "VilaYacanto.exe");
                if (File.Exists(exePath))
                {
                    File.Copy(exePath, Path.Combine(backupDir, "VilaYacanto.exe.bak"), true);
                }
                return true;
            }
            catch (Exception ex)
            {
                error = "Falha ao criar backup de segurança: " + ex.Message;
                return false;
            }
        }

        public static Task<PcUpdateInstallResult> DownloadValidateAndStageAsync(
            PcUpdateCheckResult update,
            string gameRoot,
            Action<PcUpdateProgressInfo> onProgress,
            CancellationToken ct,
            bool allowLoopbackForTests = false)
        {
            return Task.Run(() => ExecuteInternal(update, gameRoot, onProgress, ct, allowLoopbackForTests));
        }

        private static PcUpdateInstallResult ExecuteInternal(
            PcUpdateCheckResult update,
            string gameRoot,
            Action<PcUpdateProgressInfo> onProgress,
            CancellationToken ct,
            bool allowLoopbackForTests)
        {
            PcUpdateInstallResult res = new PcUpdateInstallResult();
            string stagingDir = Path.Combine(gameRoot, "Assets", "Data", "_UpdateStaging");
            string tempFile = "";

            try
            {
                if (update == null || string.IsNullOrWhiteSpace(update.DownloadUrl))
                {
                    res.ErrorMessage = "Endereço de download da atualização não configurado no manifesto.";
                    Report(onProgress, PcUpdateInstallStage.Failed, 0, 0, 0, 0, res.ErrorMessage, res.ErrorMessage);
                    return res;
                }

                string dlUrl = GoogleDriveUrlHelper.NormalizeDirectDownloadUrl(update.DownloadUrl);
                Uri uri;
                bool validUri = Uri.TryCreate(dlUrl, UriKind.Absolute, out uri)
                    && (uri.Scheme.Equals("https", StringComparison.OrdinalIgnoreCase)
                        || (allowLoopbackForTests && uri.Scheme.Equals("http", StringComparison.OrdinalIgnoreCase) && uri.IsLoopback));

                if (!validUri)
                {
                    res.ErrorMessage = "URL de download inválida ou insegura.";
                    Report(onProgress, PcUpdateInstallStage.Failed, 0, 0, 0, 0, res.ErrorMessage, res.ErrorMessage);
                    return res;
                }

                Directory.CreateDirectory(stagingDir);
                tempFile = Path.Combine(stagingDir, "VilaYacanto_update_" + update.RemoteVersionCode + ".download");
                if (File.Exists(tempFile)) File.Delete(tempFile);

                Report(onProgress, PcUpdateInstallStage.Downloading, 0, 0, update.ExpectedFileSizeBytes, 0, "Conectando ao Google Drive...", null);

                // 1. Download em segundo plano com suporte a confirmação HTML do Google Drive
                DownloadFileWithProgress(uri, tempFile, update.ExpectedFileSizeBytes, onProgress, ct, allowLoopbackForTests);

                ct.ThrowIfCancellationRequested();

                // 2. Validação rigorosa de integridade (tamanho + SHA-256)
                Report(onProgress, PcUpdateInstallStage.Validating, 100, new FileInfo(tempFile).Length, update.ExpectedFileSizeBytes, 0,
                    "Validando integridade dos arquivos baixados...", null);

                FileInfo fi = new FileInfo(tempFile);
                if (!fi.Exists || fi.Length == 0)
                {
                    SafeDelete(tempFile);
                    res.ErrorMessage = "Download vazio ou incompleto. A versão atual foi mantida.";
                    Report(onProgress, PcUpdateInstallStage.Failed, 0, 0, 0, 0, res.ErrorMessage, res.ErrorMessage);
                    return res;
                }

                if (update.ExpectedFileSizeBytes > 0 && fi.Length != update.ExpectedFileSizeBytes)
                {
                    SafeDelete(tempFile);
                    res.ErrorMessage = string.Format("Tamanho do arquivo incompatível ({0} de {1}). Download descartado com segurança.",
                        GoogleDriveUrlHelper.FormatBytes(fi.Length), GoogleDriveUrlHelper.FormatBytes(update.ExpectedFileSizeBytes));
                    Report(onProgress, PcUpdateInstallStage.Failed, 0, fi.Length, update.ExpectedFileSizeBytes, 0, res.ErrorMessage, res.ErrorMessage);
                    return res;
                }

                string sha = GoogleDriveUrlHelper.ComputeFileSha256(tempFile);
                res.ComputedSha256 = sha;

                if (!string.IsNullOrWhiteSpace(update.ExpectedSha256)
                    && !string.Equals(sha, update.ExpectedSha256.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    SafeDelete(tempFile);
                    res.ErrorMessage = "Falha na verificação de integridade (SHA-256 inválido). A versão anterior foi preservada.";
                    Report(onProgress, PcUpdateInstallStage.Failed, 0, fi.Length, update.ExpectedFileSizeBytes, 0, res.ErrorMessage, res.ErrorMessage);
                    return res;
                }

                // 3. Backup completo dos saves, configurações e executável atual
                Report(onProgress, PcUpdateInstallStage.BackingUp, 100, fi.Length, fi.Length, 0,
                    "Fazendo backup dos salvamentos e configurações...", null);

                string backupDir, bkpErr;
                if (!BackupPlayerDataAndExecutable(gameRoot, out backupDir, out bkpErr))
                {
                    SafeDelete(tempFile);
                    res.ErrorMessage = bkpErr;
                    Report(onProgress, PcUpdateInstallStage.Failed, 0, fi.Length, fi.Length, 0, bkpErr, bkpErr);
                    return res;
                }
                res.BackupDirectory = backupDir;

                // 4. Preparação segura da instalação sem jamais sobrescrever saves
                Report(onProgress, PcUpdateInstallStage.Installing, 100, fi.Length, fi.Length, 0,
                    "Preparando instalação segura da nova versão...", null);

                string stagedExe = Path.Combine(stagingDir, "VilaYacanto.new.exe");
                if (File.Exists(stagedExe)) File.Delete(stagedExe);
                File.Move(tempFile, stagedExe);
                res.ValidatedDownloadPath = stagedExe;

                string targetExe = Path.Combine(gameRoot, "VilaYacanto.exe");
                string backupExe = Path.Combine(backupDir, "VilaYacanto.exe.bak");
                string scriptPath = Path.Combine(stagingDir, "apply_update.cmd");

                StringBuilder cmd = new StringBuilder();
                cmd.AppendLine("@echo off");
                cmd.AppendLine("setlocal");
                cmd.AppendLine("timeout /t 2 /nobreak >nul");
                cmd.AppendLine("copy /y \"" + stagedExe + "\" \"" + targetExe + "\" >nul");
                cmd.AppendLine("if errorlevel 1 (");
                cmd.AppendLine("  if exist \"" + backupExe + "\" copy /y \"" + backupExe + "\" \"" + targetExe + "\" >nul");
                cmd.AppendLine(") else (");
                cmd.AppendLine("  del /f /q \"" + stagedExe + "\" >nul 2>&1");
                cmd.AppendLine(")");
                cmd.AppendLine("start \"\" \"" + targetExe + "\"");
                cmd.AppendLine("del /f /q \"%~f0\" >nul 2>&1");
                File.WriteAllText(scriptPath, cmd.ToString(), Encoding.Default);

                res.ApplyScriptPath = scriptPath;
                res.Success = true;
                res.RestartRequired = true;

                Report(onProgress, PcUpdateInstallStage.CompletedRestartRequired, 100, fi.Length, fi.Length, 0,
                    "Atualização validada e pronta! Reiniciando Vila Yacanto com seus dados preservados...", null);
                return res;
            }
            catch (OperationCanceledException)
            {
                SafeDelete(tempFile);
                res.ErrorMessage = "Atualização cancelada. A versão instalada foi mantida.";
                Report(onProgress, PcUpdateInstallStage.Cancelled, 0, 0, 0, 0, res.ErrorMessage, null);
                return res;
            }
            catch (Exception ex)
            {
                SafeDelete(tempFile);
                res.ErrorMessage = "Não foi possível concluir a atualização: " + ex.Message;
                Report(onProgress, PcUpdateInstallStage.Failed, 0, 0, 0, 0, res.ErrorMessage, res.ErrorMessage);
                return res;
            }
        }

        public static void LaunchApplyScriptAndRestart(string applyScriptPath)
        {
            if (string.IsNullOrEmpty(applyScriptPath) || !File.Exists(applyScriptPath)) return;
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/c \"" + applyScriptPath + "\"",
                UseShellExecute = false,
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden
            };
            Process.Start(psi);
        }

        private static void DownloadFileWithProgress(
            Uri uri,
            string destinationPath,
            long expectedSize,
            Action<PcUpdateProgressInfo> onProgress,
            CancellationToken ct,
            bool allowLoopbackForTests)
        {
#if !ANDROID
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
#endif
            CookieContainer cookies = new CookieContainer();
            Uri currentUri = uri;

            for (int attempt = 0; attempt < 2; attempt++)
            {
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(currentUri);
                req.Method = "GET";
                req.UserAgent = "VilaYacanto-Updater/2.0";
                req.Timeout = 30000;
                req.ReadWriteTimeout = 30000;
                req.AllowAutoRedirect = true;
                req.CookieContainer = cookies;

                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                {
                    if ((int)resp.StatusCode < 200 || (int)resp.StatusCode >= 300)
                        throw new IOException("Servidor retornou HTTP " + (int)resp.StatusCode);

                    string ctHeader = resp.ContentType ?? "";
                    if (attempt == 0 && ctHeader.IndexOf("text/html", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        string html;
                        using (Stream hs = resp.GetResponseStream())
                        using (StreamReader sr = new StreamReader(hs, Encoding.UTF8))
                            html = sr.ReadToEnd();

                        string confirmed = GoogleDriveUrlHelper.TryExtractConfirmedDownloadUrlFromHtml(html, currentUri.ToString());
                        Uri nextUri;
                        if (!string.IsNullOrEmpty(confirmed) && Uri.TryCreate(confirmed, UriKind.Absolute, out nextUri)
                            && (nextUri.Scheme.Equals("https", StringComparison.OrdinalIgnoreCase)
                                || (allowLoopbackForTests && nextUri.IsLoopback)))
                        {
                            currentUri = nextUri;
                            continue;
                        }
                        throw new IOException("O Google Drive não liberou o download direto do arquivo.");
                    }

                    long total = resp.ContentLength > 0 ? resp.ContentLength : expectedSize;
                    long received = 0;
                    Stopwatch sw = Stopwatch.StartNew();
                    byte[] buffer = new byte[65536];

                    using (Stream rs = resp.GetResponseStream())
                    using (FileStream fs = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None))
                    {
                        int read;
                        long lastReportMs = -500;
                        while ((read = rs.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            ct.ThrowIfCancellationRequested();
                            fs.Write(buffer, 0, read);
                            received += read;

                            if (sw.ElapsedMilliseconds - lastReportMs >= 80 || (total > 0 && received >= total))
                            {
                                lastReportMs = sw.ElapsedMilliseconds;
                                int pct = total > 0 ? (int)Math.Min(100, (received * 100L) / total) : 0;
                                double speed = sw.Elapsed.TotalSeconds > 0.05 ? received / sw.Elapsed.TotalSeconds : 0;
                                Report(onProgress, PcUpdateInstallStage.Downloading, pct, received, total, speed,
                                    "Baixando atualização em segundo plano...", null);
                            }
                        }
                    }
                    return;
                }
            }
        }

        private static void Report(Action<PcUpdateProgressInfo> cb, PcUpdateInstallStage stage, int pct, long rec, long tot, double speed, string status, string err)
        {
            if (cb == null) return;
            cb(new PcUpdateProgressInfo
            {
                Stage = stage,
                Percent = pct,
                BytesReceived = rec,
                TotalBytes = tot,
                SpeedBytesPerSec = speed,
                StatusText = status ?? "",
                ErrorMessage = err ?? ""
            });
        }

        private static void SafeDelete(string path)
        {
            try { if (!string.IsNullOrEmpty(path) && File.Exists(path)) File.Delete(path); } catch { }
        }
    }
}
