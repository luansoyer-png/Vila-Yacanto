using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
#if ANDROID
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Net;
using Android.OS;
using Android.Provider;
using System.Text.Json;
#else
using System.Web.Script.Serialization;
#endif

namespace VilaYacanto.Updating
{
    public enum UpdateState
    {
        Idle,
        Checking,
        UpToDate,
        UpdateAvailable,
        ConnectionError,
        Downloading,
        Validating,
        ReadyToInstall,
        Installing,
        PermissionRequired,
        Error
    }

    [Serializable]
    public class UpdateManifest
    {
        public string AppName { get; set; }
        public long VersionCode { get; set; }
        public string VersionName { get; set; }
        public string ApkUrl { get; set; }
        public long FileSizeBytes { get; set; }
        public string Sha256 { get; set; }
        public string ReleaseNotes { get; set; }
        public bool Mandatory { get; set; }
    }

    [Serializable]
    public class UpdateStateRecord
    {
        public long InstalledVersionCode { get; set; }
        public string InstalledVersionName { get; set; }
        public string LastConfirmedETag { get; set; }
        public long LastConfirmedSizeBytes { get; set; }
        public string LastInstalledSha256 { get; set; }
        public string DismissedETag { get; set; }
    }

    public class UpdateCheckResult
    {
        public UpdateCheckStatus CheckStatus { get; set; }
        public bool Success { get; set; }
        public bool UpdateAvailable { get; set; }
        public bool Mandatory { get; set; }
        public long InstalledVersionCode { get; set; }
        public string InstalledVersionName { get; set; }
        public long RemoteVersionCode { get; set; }
        public string RemoteVersionName { get; set; }
        public string RemoteETag { get; set; }
        public long RemoteSizeBytes { get; set; }
        public string ExpectedSha256 { get; set; }
        public string ReleaseNotes { get; set; }
        public string DownloadUrl { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class ApkValidationResult
    {
        public bool IsValid { get; set; }
        public string PackageName { get; set; }
        public long VersionCode { get; set; }
        public string VersionName { get; set; }
        public string ComputedSha256 { get; set; }
        public string ErrorMessage { get; set; }
        public bool IsSameOrOlderVersion { get; set; }
    }

    public class DownloadProgressInfo
    {
        public UpdateState State { get; set; }
        public long BytesReceived { get; set; }
        public long TotalBytes { get; set; }
        public double SpeedBytesPerSec { get; set; }
        public int Percent { get; set; }
        public string StatusText { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class ApkUpdateManager
    {
        public const string OfficialPackageName = "com.vilayacanto.game";
        public const string OfficialGoogleDriveFileId = "1WbhtadQc2uoKCsZI3q-QrYwXgNsNMXbR";
        public const string OfficialGoogleDriveShareUrl = "https://drive.google.com/file/d/1WbhtadQc2uoKCsZI3q-QrYwXgNsNMXbR/view?usp=drive_link";
        public const string InstallResultAction = "com.vilayacanto.game.ACTION_APK_INSTALL_RESULT";

        public string GameDataRoot { get; private set; }
        public string CacheRoot { get; private set; }
        public long InstalledVersionCode { get; set; }
        public string InstalledVersionName { get; set; }
        public string OptionalManifestUrl { get; set; }

        public UpdateState CurrentState { get; private set; }
        public UpdateCheckStatus CurrentCheckStatus { get; private set; }
        public UpdateCheckResult LastCheckResult { get; private set; }
        public DownloadProgressInfo CurrentProgress { get; private set; }
        public string PendingValidatedApkPath { get; private set; }

        private readonly object _downloadLock = new object();
        private bool _isDownloading = false;
        private int _checkInFlight = 0;
        private string _lastNotifiedUpdateKey = "";
        private CancellationTokenSource _cts;

        public event Action<DownloadProgressInfo> OnProgressChanged;
        public event Action<UpdateCheckResult> OnUpdateAvailable;
        public event Action<UpdateCheckStatus> OnCheckStatusChanged;
        public event Action<string> OnStatusMessage;

        public ApkUpdateManager(string gameDataRoot, string cacheRoot, long installedVersionCode, string installedVersionName)
        {
            GameDataRoot = gameDataRoot ?? "";
            CacheRoot = cacheRoot ?? "";
            InstalledVersionCode = installedVersionCode > 0 ? installedVersionCode : 1;
            InstalledVersionName = string.IsNullOrEmpty(installedVersionName) ? "1.0.0" : installedVersionName;
            UpdateEndpointConfig epCfg = UpdateVersionComparator.LoadEndpointConfig(GameDataRoot);
            if (!string.IsNullOrEmpty(epCfg.AndroidManifestUrl))
                OptionalManifestUrl = epCfg.AndroidManifestUrl;
            CurrentState = UpdateState.Idle;
            CurrentCheckStatus = UpdateCheckStatus.ATUALIZADO;
            CurrentProgress = new DownloadProgressInfo { State = UpdateState.Idle, StatusText = "" };
        }

        // =====================================================================
        // GOOGLE DRIVE URL & INTERMEDIATE HTML CONFIRMATION PARSER
        // =====================================================================
        public static string ExtractGoogleDriveFileId(string urlOrId)
        {
            if (string.IsNullOrEmpty(urlOrId)) return OfficialGoogleDriveFileId;
            Match m = Regex.Match(urlOrId, @"/file/d/([a-zA-Z0-9_-]+)");
            if (m.Success) return m.Groups[1].Value;
            m = Regex.Match(urlOrId, @"[?&]id=([a-zA-Z0-9_-]+)");
            if (m.Success) return m.Groups[1].Value;
            return urlOrId.Trim();
        }

        public static string BuildGoogleDriveDirectUrl(string fileId)
        {
            string id = ExtractGoogleDriveFileId(fileId);
            return "https://drive.usercontent.google.com/download?id=" + id + "&export=download&confirm=t";
        }

        /// <summary>
        /// Parses Google Drive's intermediate virus-scan HTML page and extracts the real confirmed download URL.
        /// Returns null if the HTML is not a downloadable Google Drive confirmation page (e.g. 404 or private file).
        /// </summary>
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
                    string k = System.Uri.EscapeDataString(WebUtility.HtmlDecode(inputs[i].Groups[1].Value));
                    string v = System.Uri.EscapeDataString(WebUtility.HtmlDecode(inputs[i].Groups[2].Value));
                    queryParts.Add(k + "=" + v);
                }
                return action + (action.Contains("?") ? "&" : "?") + string.Join("&", queryParts.ToArray());
            }

            Match confirmMatch = Regex.Match(html, @"confirm=([0-9A-Za-z_-]+)", RegexOptions.IgnoreCase);
            if (confirmMatch.Success)
            {
                string id = ExtractGoogleDriveFileId(fallbackFileId);
                return string.Format("https://drive.usercontent.google.com/download?id={0}&export=download&confirm={1}", id, confirmMatch.Groups[1].Value);
            }
            return null;
        }

        public static bool HasValidApkZipMagicHeader(byte[] headerBytes)
        {
            return headerBytes != null && headerBytes.Length >= 4
                && headerBytes[0] == 0x50 && headerBytes[1] == 0x4B
                && headerBytes[2] == 0x03 && headerBytes[3] == 0x04;
        }

        public static string TryParseVersionFromFilename(string filename)
        {
            if (string.IsNullOrEmpty(filename)) return "";
            Match m = Regex.Match(filename, @"v?(\d+\.\d+(?:\.\d+)?)");
            return m.Success ? m.Groups[1].Value : "";
        }

        // =====================================================================
        // STATE PERSISTENCE & PRE-UPDATE SAVE BACKUP
        // =====================================================================
        private string GetStateFilePath()
        {
            return Path.Combine(GameDataRoot, "Assets", "Data", "update_state.json");
        }

        public UpdateStateRecord LoadState()
        {
            try
            {
                string p = GetStateFilePath();
                if (File.Exists(p))
                {
                    string json = File.ReadAllText(p, Encoding.UTF8);
#if ANDROID
                    UpdateStateRecord rec = JsonSerializer.Deserialize<UpdateStateRecord>(json);
#else
                    UpdateStateRecord rec = new JavaScriptSerializer().Deserialize<UpdateStateRecord>(json);
#endif
                    if (rec != null) return rec;
                }
            }
            catch { }
            return new UpdateStateRecord
            {
                InstalledVersionCode = InstalledVersionCode,
                InstalledVersionName = InstalledVersionName,
                LastConfirmedETag = "",
                LastConfirmedSizeBytes = 0,
                LastInstalledSha256 = "",
                DismissedETag = ""
            };
        }

        public void SaveState(UpdateStateRecord rec)
        {
            try
            {
                string p = GetStateFilePath();
                Directory.CreateDirectory(Path.GetDirectoryName(p));
#if ANDROID
                string json = JsonSerializer.Serialize(rec);
#else
                string json = new JavaScriptSerializer().Serialize(rec);
#endif
                File.WriteAllText(p, json, Encoding.UTF8);
            }
            catch { }
        }

        /// <summary>
        /// Creates a safe pre-update backup of all player saves (savegame.json, save_admin.json, settings.json)
        /// so no player progress is ever lost during an update!
        /// </summary>
        public bool BackupPlayerSavesBeforeUpdate()
        {
            try
            {
                string dataDir = Path.Combine(GameDataRoot, "Assets", "Data");
                if (!Directory.Exists(dataDir)) return true;
                string backupDir = Path.Combine(dataDir, "Backup_PreUpdate");
                Directory.CreateDirectory(backupDir);
                foreach (string f in Directory.GetFiles(dataDir, "*.json"))
                {
                    string name = Path.GetFileName(f);
                    File.Copy(f, Path.Combine(backupDir, name), true);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        // =====================================================================
        // 1. CHECK FOR UPDATES (Google Drive + Optional Manifest)
        // =====================================================================
        public bool EvaluateRemoteMetadataForUpdate(
            UpdateStateRecord localState,
            string remoteETag,
            long remoteSizeBytes,
            long remoteManifestVersionCode,
            string remoteManifestVersionName,
            string remoteFilename,
            string expectedSha256,
            string releaseNotes,
            bool mandatory,
            out UpdateCheckResult result)
        {
            result = new UpdateCheckResult
            {
                CheckStatus = UpdateCheckStatus.ATUALIZADO,
                Success = true,
                UpdateAvailable = false,
                Mandatory = mandatory,
                InstalledVersionCode = InstalledVersionCode,
                InstalledVersionName = InstalledVersionName,
                RemoteVersionCode = remoteManifestVersionCode,
                RemoteVersionName = !string.IsNullOrEmpty(remoteManifestVersionName) ? remoteManifestVersionName : TryParseVersionFromFilename(remoteFilename),
                RemoteETag = remoteETag ?? "",
                RemoteSizeBytes = remoteSizeBytes,
                ExpectedSha256 = expectedSha256 ?? "",
                ReleaseNotes = releaseNotes ?? "",
                DownloadUrl = BuildGoogleDriveDirectUrl(OfficialGoogleDriveFileId)
            };

            // If user just updated to a newer installed versionCode, update baseline so we don't repeat old prompts
            if (localState.InstalledVersionCode != InstalledVersionCode)
            {
                localState.InstalledVersionCode = InstalledVersionCode;
                localState.InstalledVersionName = InstalledVersionName;
                localState.DismissedETag = "";
                SaveState(localState);
            }

            // Validação estrita por versionCode numérico (prioritário) ou versão semântica confirmada.
            // Regra: se a versão remota for igual ou inferior à instalada, ou se não houver confirmação de versão superior,
            // considerar SEMPRE ATUALIZADO e nunca abrir falso popup de atualização!
            bool hasAuthoritativeVersion;
            UpdateCheckStatus evaluated = UpdateVersionComparator.EvaluateVersion(
                InstalledVersionCode,
                InstalledVersionName,
                remoteManifestVersionCode,
                result.RemoteVersionName,
                out hasAuthoritativeVersion);

            if (evaluated == UpdateCheckStatus.ATUALIZACAO_DISPONIVEL)
            {
                result.CheckStatus = UpdateCheckStatus.ATUALIZACAO_DISPONIVEL;
                result.UpdateAvailable = true;
                return true;
            }

            if (hasAuthoritativeVersion)
            {
                // Versão remota confirmada como igual ou inferior -> atualizado!
                localState.LastConfirmedETag = remoteETag ?? localState.LastConfirmedETag;
                if (remoteSizeBytes >= 1024 * 1024) localState.LastConfirmedSizeBytes = remoteSizeBytes;
                SaveState(localState);
                result.CheckStatus = UpdateCheckStatus.ATUALIZADO;
                result.UpdateAvailable = false;
                return false;
            }

            // Caso sem versionCode e sem versão no nome do arquivo remoto:
            // valida se o arquivo remoto parece um APK íntegro (> 1 MB), mas NÃO abre falso aviso por diferença de tamanho.
            if (remoteSizeBytes < 1024 * 1024)
            {
                result.Success = false;
                result.CheckStatus = UpdateCheckStatus.ERRO_DE_CONEXAO;
                result.ErrorMessage = "Não foi possível verificar com segurança o APK remoto no Google Drive.";
                return false;
            }

            localState.LastConfirmedETag = remoteETag ?? "";
            localState.LastConfirmedSizeBytes = remoteSizeBytes;
            SaveState(localState);
            result.CheckStatus = UpdateCheckStatus.ATUALIZADO;
            result.UpdateAvailable = false;
            return false;
        }

        public static bool IsVersionStringNewer(string remoteVer, string localVer)
        {
            try
            {
                Version rv = new Version(remoteVer.Contains(".") ? remoteVer : remoteVer + ".0");
                Version lv = new Version(localVer.Contains(".") ? localVer : localVer + ".0");
                return rv > lv;
            }
            catch { return false; }
        }

        private long GetInstalledApkSizeBytes()
        {
#if ANDROID
            try
            {
                string src = Application.Context.ApplicationInfo.SourceDir;
                if (!string.IsNullOrEmpty(src) && File.Exists(src))
                    return new FileInfo(src).Length;
            }
            catch { }
#endif
            return 0;
        }

        private void SetCheckStatus(UpdateCheckStatus status)
        {
            CurrentCheckStatus = status;
            if (OnCheckStatusChanged != null) OnCheckStatusChanged(status);
        }

        private UpdateCheckResult MakeConnectionError(string message)
        {
            CurrentState = UpdateState.ConnectionError;
            SetCheckStatus(UpdateCheckStatus.ERRO_DE_CONEXAO);
            UpdateCheckResult res = new UpdateCheckResult
            {
                CheckStatus = UpdateCheckStatus.ERRO_DE_CONEXAO,
                Success = false,
                UpdateAvailable = false,
                InstalledVersionCode = InstalledVersionCode,
                InstalledVersionName = InstalledVersionName,
                ErrorMessage = message
            };
            LastCheckResult = res;
            return res;
        }

        public async Task<UpdateCheckResult> CheckForUpdateAsync()
        {
            // Impede consultas simultâneas duplicadas
            if (Interlocked.CompareExchange(ref _checkInFlight, 1, 0) != 0)
            {
                return LastCheckResult ?? new UpdateCheckResult
                {
                    CheckStatus = CurrentCheckStatus,
                    Success = false,
                    UpdateAvailable = false,
                    InstalledVersionCode = InstalledVersionCode,
                    InstalledVersionName = InstalledVersionName
                };
            }

            try
            {
                CurrentState = UpdateState.Checking;
                SetCheckStatus(UpdateCheckStatus.VERIFICANDO);

                if (!HasInternetConnection())
                {
                    return MakeConnectionError("Sem conexão com a internet.");
                }

                UpdateStateRecord state = LoadState();
                UpdateManifest manifest = null;

                if (!string.IsNullOrEmpty(OptionalManifestUrl))
                {
                    manifest = await TryFetchManifestAsync(OptionalManifestUrl);
                }

                // Se há manifesto válido com versionCode/versionName confirmado igual ou inferior, já conclui como ATUALIZADO sem abrir nada!
                if (manifest != null && (manifest.VersionCode > 0 || !string.IsNullOrEmpty(manifest.VersionName)))
                {
                    UpdateCheckResult manifestRes;
                    bool manifestHasUpdate = EvaluateRemoteMetadataForUpdate(
                        state, "",
                        manifest.FileSizeBytes > 0 ? manifest.FileSizeBytes : 2L * 1024 * 1024,
                        manifest.VersionCode,
                        manifest.VersionName,
                        "",
                        manifest.Sha256,
                        manifest.ReleaseNotes,
                        manifest.Mandatory,
                        out manifestRes);
                    if (!string.IsNullOrEmpty(manifest.ApkUrl))
                        manifestRes.DownloadUrl = BuildGoogleDriveDirectUrl(manifest.ApkUrl);
                    LastCheckResult = manifestRes;

                    if (manifestHasUpdate && manifestRes.CheckStatus == UpdateCheckStatus.ATUALIZACAO_DISPONIVEL)
                    {
                        CurrentState = UpdateState.UpdateAvailable;
                        SetCheckStatus(UpdateCheckStatus.ATUALIZACAO_DISPONIVEL);
                        NotifyUpdateAvailableOnce(manifestRes);
                    }
                    else
                    {
                        CurrentState = UpdateState.UpToDate;
                        SetCheckStatus(UpdateCheckStatus.ATUALIZADO);
                    }
                    return manifestRes;
                }

                string url = (manifest != null && !string.IsNullOrEmpty(manifest.ApkUrl))
                    ? BuildGoogleDriveDirectUrl(manifest.ApkUrl)
                    : BuildGoogleDriveDirectUrl(OfficialGoogleDriveFileId);

                using (HttpClient client = CreateHttpClient())
                {
                    // Probe using a 4-byte Range GET so we verify PK magic header + ETag + total size without downloading the whole APK!
                    HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Get, url);
                    req.Headers.Range = new System.Net.Http.Headers.RangeHeaderValue(0, 3);
                    using (HttpResponseMessage resp = await client.SendAsync(req, HttpCompletionOption.ResponseHeadersRead))
                    {
                        if (!resp.IsSuccessStatusCode)
                            return MakeConnectionError("Arquivo indisponível no Google Drive (HTTP " + (int)resp.StatusCode + ").");

                        string contentType = resp.Content.Headers.ContentType != null ? resp.Content.Headers.ContentType.MediaType : "";
                        HttpResponseMessage finalResp = resp;
                        HttpResponseMessage confirmedResp = null;

                        if (contentType.IndexOf("text/html", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            string html = await resp.Content.ReadAsStringAsync();
                            string confirmedUrl = TryExtractConfirmedDownloadUrlFromHtml(html, OfficialGoogleDriveFileId);
                            if (string.IsNullOrEmpty(confirmedUrl))
                                return MakeConnectionError("Arquivo indisponível ou privado no Google Drive.");

                            url = confirmedUrl;
                            HttpRequestMessage req2 = new HttpRequestMessage(HttpMethod.Get, confirmedUrl);
                            req2.Headers.Range = new System.Net.Http.Headers.RangeHeaderValue(0, 3);
                            confirmedResp = await client.SendAsync(req2, HttpCompletionOption.ResponseHeadersRead);
                            finalResp = confirmedResp;
                        }

                        try
                        {
                            byte[] magic = new byte[4];
                            using (Stream st = await finalResp.Content.ReadAsStreamAsync())
                            {
                                int read = await st.ReadAsync(magic, 0, 4);
                                if (read < 4 || !HasValidApkZipMagicHeader(magic))
                                    return MakeConnectionError("O link do Google Drive não retornou um arquivo APK válido.");
                            }

                            long totalSize = finalResp.Content.Headers.ContentRange != null && finalResp.Content.Headers.ContentRange.Length.HasValue
                                ? finalResp.Content.Headers.ContentRange.Length.Value
                                : (finalResp.Content.Headers.ContentLength ?? (manifest != null ? manifest.FileSizeBytes : 0));
                            string etag = finalResp.Headers.ETag != null ? finalResp.Headers.ETag.Tag : "";
                            string fileName = finalResp.Content.Headers.ContentDisposition != null
                                ? (finalResp.Content.Headers.ContentDisposition.FileNameStar ?? finalResp.Content.Headers.ContentDisposition.FileName ?? "")
                                : "";

                            UpdateCheckResult checkRes;
                            bool hasUpdate = EvaluateRemoteMetadataForUpdate(
                                state, etag, totalSize,
                                manifest != null ? manifest.VersionCode : 0,
                                manifest != null ? manifest.VersionName : "",
                                fileName,
                                manifest != null ? manifest.Sha256 : "",
                                manifest != null ? manifest.ReleaseNotes : "",
                                manifest != null && manifest.Mandatory,
                                out checkRes);
                            checkRes.DownloadUrl = url;
                            LastCheckResult = checkRes;

                            if (checkRes.CheckStatus == UpdateCheckStatus.ERRO_DE_CONEXAO)
                            {
                                CurrentState = UpdateState.ConnectionError;
                                SetCheckStatus(UpdateCheckStatus.ERRO_DE_CONEXAO);
                            }
                            else if (hasUpdate && checkRes.CheckStatus == UpdateCheckStatus.ATUALIZACAO_DISPONIVEL)
                            {
                                CurrentState = UpdateState.UpdateAvailable;
                                SetCheckStatus(UpdateCheckStatus.ATUALIZACAO_DISPONIVEL);
                                NotifyUpdateAvailableOnce(checkRes);
                            }
                            else
                            {
                                CurrentState = UpdateState.UpToDate;
                                SetCheckStatus(UpdateCheckStatus.ATUALIZADO);
                            }
                            return checkRes;
                        }
                        finally
                        {
                            if (confirmedResp != null) confirmedResp.Dispose();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return MakeConnectionError("Não foi possível verificar atualizações: " + ex.Message);
            }
            finally
            {
                Interlocked.Exchange(ref _checkInFlight, 0);
            }
        }

        private void NotifyUpdateAvailableOnce(UpdateCheckResult checkRes)
        {
            if (checkRes == null || !checkRes.Success || !checkRes.UpdateAvailable || checkRes.CheckStatus != UpdateCheckStatus.ATUALIZACAO_DISPONIVEL)
                return;
            string key = checkRes.RemoteVersionCode + "|" + (checkRes.RemoteVersionName ?? "") + "|" + (checkRes.RemoteETag ?? "");
            if (string.Equals(_lastNotifiedUpdateKey, key, StringComparison.Ordinal))
                return;
            _lastNotifiedUpdateKey = key;
            if (OnUpdateAvailable != null) OnUpdateAvailable(checkRes);
        }

        private async Task<UpdateManifest> TryFetchManifestAsync(string url)
        {
            try
            {
                using (HttpClient c = CreateHttpClient())
                {
                    string json = await c.GetStringAsync(url);
#if ANDROID
                    return JsonSerializer.Deserialize<UpdateManifest>(json);
#else
                    return new JavaScriptSerializer().Deserialize<UpdateManifest>(json);
#endif
                }
            }
            catch { return null; }
        }

        // =====================================================================
        // 2. DOWNLOAD WITH REAL PROGRESS, DUPLICATE GUARD & DISK SPACE CHECK
        // =====================================================================
        public void CancelActiveDownload()
        {
            try { if (_cts != null) _cts.Cancel(); } catch { }
        }

        public async Task<ApkValidationResult> DownloadAndValidateAsync(UpdateCheckResult checkInfo)
        {
            lock (_downloadLock)
            {
                if (_isDownloading)
                {
                    return new ApkValidationResult { IsValid = false, ErrorMessage = "Um download de atualização já está em andamento." };
                }
                _isDownloading = true;
            }

            _cts = new CancellationTokenSource();
            string updatesDir = Path.Combine(CacheRoot, "updates");
            Directory.CreateDirectory(updatesDir);
            string tempPartPath = Path.Combine(updatesDir, "VilaYacanto_update.apk.part");
            string finalApkPath = Path.Combine(updatesDir, "VilaYacanto_update.apk");

            try
            {
                if (!HasInternetConnection())
                    return FailDownload("Sem conexão com a internet. Verifique sua rede e tente novamente.");

                long expectedSize = checkInfo != null ? checkInfo.RemoteSizeBytes : 0;
                if (expectedSize > 0 && !HasEnoughStorageSpace(updatesDir, expectedSize + 25L * 1024 * 1024))
                    return FailDownload("Espaço insuficiente no aparelho para baixar e instalar a atualização.");

                // Clean any stale partial file
                TryDeleteFile(tempPartPath);
                TryDeleteFile(finalApkPath);

                string url = (checkInfo != null && !string.IsNullOrEmpty(checkInfo.DownloadUrl))
                    ? checkInfo.DownloadUrl
                    : BuildGoogleDriveDirectUrl(OfficialGoogleDriveFileId);

                EmitProgress(UpdateState.Downloading, 0, expectedSize, 0, "Conectando ao Google Drive...");

                using (HttpClient client = CreateHttpClient())
                {
                    using (HttpResponseMessage resp = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, _cts.Token))
                    {
                        if (!resp.IsSuccessStatusCode)
                            return FailDownload("Arquivo indisponível no Google Drive (HTTP " + (int)resp.StatusCode + ").");

                        HttpResponseMessage dlResp = resp;
                        HttpResponseMessage confirmedResp = null;
                        string ct = resp.Content.Headers.ContentType != null ? resp.Content.Headers.ContentType.MediaType : "";
                        if (ct.IndexOf("text/html", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            string html = await resp.Content.ReadAsStringAsync();
                            string confirmedUrl = TryExtractConfirmedDownloadUrlFromHtml(html, OfficialGoogleDriveFileId);
                            if (string.IsNullOrEmpty(confirmedUrl))
                                return FailDownload("Arquivo indisponível ou bloqueado pelo Google Drive.");
                            confirmedResp = await client.GetAsync(confirmedUrl, HttpCompletionOption.ResponseHeadersRead, _cts.Token);
                            dlResp = confirmedResp;
                        }

                        try
                        {
                            long totalBytes = dlResp.Content.Headers.ContentLength ?? expectedSize;
                            long received = 0;
                            byte[] buffer = new byte[65536];
                            DateTime lastTick = DateTime.UtcNow;
                            long bytesSinceLastTick = 0;
                            double currentSpeed = 0;
                            bool headerChecked = false;

                            using (Stream remoteStream = await dlResp.Content.ReadAsStreamAsync())
                            using (FileStream fs = new FileStream(tempPartPath, FileMode.Create, FileAccess.Write, FileShare.None, 65536))
                            {
                                int bytesRead;
                                while ((bytesRead = await remoteStream.ReadAsync(buffer, 0, buffer.Length, _cts.Token)) > 0)
                                {
                                    if (!headerChecked)
                                    {
                                        headerChecked = true;
                                        if (bytesRead < 4 || !HasValidApkZipMagicHeader(buffer))
                                        {
                                            fs.Close();
                                            TryDeleteFile(tempPartPath);
                                            return FailDownload("Arquivo inválido: o download não corresponde a um APK válido.");
                                        }
                                    }
                                    await fs.WriteAsync(buffer, 0, bytesRead, _cts.Token);
                                    received += bytesRead;
                                    bytesSinceLastTick += bytesRead;

                                    DateTime now = DateTime.UtcNow;
                                    double elapsed = (now - lastTick).TotalSeconds;
                                    if (elapsed >= 0.25)
                                    {
                                        currentSpeed = bytesSinceLastTick / elapsed;
                                        lastTick = now;
                                        bytesSinceLastTick = 0;
                                        EmitProgress(UpdateState.Downloading, received, totalBytes, currentSpeed, "Download em andamento...");
                                    }
                                }
                            }

                            if (totalBytes > 0 && received < totalBytes)
                            {
                                TryDeleteFile(tempPartPath);
                                return FailDownload("Download interrompido antes da conclusão. Tente novamente.");
                            }

                            File.Move(tempPartPath, finalApkPath);
                            EmitProgress(UpdateState.Validating, received, totalBytes > 0 ? totalBytes : received, currentSpeed, "Validando APK baixado...");

                            ApkValidationResult val = ValidateDownloadedApk(finalApkPath, checkInfo != null ? checkInfo.ExpectedSha256 : "");
                            if (!val.IsValid)
                            {
                                TryDeleteFile(finalApkPath);
                                if (val.IsSameOrOlderVersion && checkInfo != null)
                                {
                                    // Record ETag & Size so we don't prompt again for this same version!
                                    UpdateStateRecord st = LoadState();
                                    st.LastConfirmedETag = checkInfo.RemoteETag ?? "";
                                    st.LastConfirmedSizeBytes = checkInfo.RemoteSizeBytes;
                                    SaveState(st);
                                }
                                return FailDownload(val.ErrorMessage);
                            }

                            // Backup player saves right before preparing installation!
                            BackupPlayerSavesBeforeUpdate();

                            PendingValidatedApkPath = finalApkPath;
                            EmitProgress(UpdateState.ReadyToInstall, received, totalBytes > 0 ? totalBytes : received, 0, "Download concluído! Preparando instalação...");
                            return val;
                        }
                        finally
                        {
                            if (confirmedResp != null) confirmedResp.Dispose();
                        }
                    }
                }
            }
            catch (System.OperationCanceledException)
            {
                TryDeleteFile(tempPartPath);
                return FailDownload("Download cancelado pelo usuário.");
            }
            catch (Exception ex)
            {
                TryDeleteFile(tempPartPath);
                return FailDownload("Download interrompido: " + ex.Message);
            }
            finally
            {
                lock (_downloadLock) { _isDownloading = false; }
            }
        }

        // =====================================================================
        // 3. STRICT APK VALIDATION (Magic, PackageName, VersionCode, SHA-256)
        // =====================================================================
        public static string ComputeFileSha256(string filePath)
        {
            using (SHA256 sha = SHA256.Create())
            using (FileStream fs = File.OpenRead(filePath))
            {
                byte[] hash = sha.ComputeHash(fs);
                StringBuilder sb = new StringBuilder(64);
                for (int i = 0; i < hash.Length; i++) sb.Append(hash[i].ToString("x2"));
                return sb.ToString();
            }
        }

        public ApkValidationResult ValidateDownloadedApk(string apkPath, string expectedSha256,
            Func<string, Tuple<string, long, string>> customArchiveInspector = null)
        {
            if (string.IsNullOrEmpty(apkPath) || !File.Exists(apkPath))
                return new ApkValidationResult { IsValid = false, ErrorMessage = "Arquivo APK não encontrado após o download." };

            FileInfo fi = new FileInfo(apkPath);
            if (fi.Length < 4)
                return new ApkValidationResult { IsValid = false, ErrorMessage = "APK inválido ou incompleto." };

            byte[] magic = new byte[4];
            using (FileStream fs = File.OpenRead(apkPath))
                fs.Read(magic, 0, 4);
            if (!HasValidApkZipMagicHeader(magic))
                return new ApkValidationResult { IsValid = false, ErrorMessage = "APK inválido (cabeçalho corrompido ou página HTML)." };

            string computedSha = ComputeFileSha256(apkPath);
            if (!string.IsNullOrEmpty(expectedSha256) && !string.Equals(computedSha, expectedSha256.Trim(), StringComparison.OrdinalIgnoreCase))
                return new ApkValidationResult { IsValid = false, ComputedSha256 = computedSha, ErrorMessage = "Falha na verificação de integridade SHA-256 do APK." };

            string pkgName = "";
            long apkVerCode = 0;
            string apkVerName = "";

            if (customArchiveInspector != null)
            {
                Tuple<string, long, string> info = customArchiveInspector(apkPath);
                if (info == null)
                    return new ApkValidationResult { IsValid = false, ErrorMessage = "APK inválido: não foi possível ler os metadados do pacote." };
                pkgName = info.Item1;
                apkVerCode = info.Item2;
                apkVerName = info.Item3;
            }
            else
            {
#if ANDROID
                PackageManager pm = Application.Context.PackageManager;
                PackageInfo pkgInfo = pm.GetPackageArchiveInfo(apkPath, PackageInfoFlags.MetaData);
                if (pkgInfo == null)
                    return new ApkValidationResult { IsValid = false, ErrorMessage = "APK inválido ou corrompido (rejeitado pelo PackageManager)." };
                pkgName = pkgInfo.PackageName ?? "";
                apkVerCode = Build.VERSION.SdkInt >= BuildVersionCodes.P ? pkgInfo.LongVersionCode : pkgInfo.VersionCode;
                apkVerName = pkgInfo.VersionName ?? "";
#else
                return new ApkValidationResult { IsValid = false, ErrorMessage = "Inspetor de pacote Android indisponível nesta plataforma." };
#endif
            }

            if (!string.Equals(pkgName, OfficialPackageName, StringComparison.Ordinal))
                return new ApkValidationResult { IsValid = false, PackageName = pkgName, ErrorMessage = "O APK baixado não pertence ao Vila Yacanto (" + pkgName + ")." };

            if (apkVerCode <= InstalledVersionCode)
                return new ApkValidationResult
                {
                    IsValid = false,
                    IsSameOrOlderVersion = true,
                    PackageName = pkgName,
                    VersionCode = apkVerCode,
                    VersionName = apkVerName,
                    ComputedSha256 = computedSha,
                    ErrorMessage = string.Format("A versão disponível (v{0} / código {1}) é igual ou inferior à versão instalada (v{2} / código {3}).",
                        apkVerName, apkVerCode, InstalledVersionName, InstalledVersionCode)
                };

            return new ApkValidationResult
            {
                IsValid = true,
                PackageName = pkgName,
                VersionCode = apkVerCode,
                VersionName = apkVerName,
                ComputedSha256 = computedSha
            };
        }

        // =====================================================================
        // 4. OFFICIAL ANDROID PACKAGEINSTALLER LAUNCH & PERMISSION CHECK
        // =====================================================================
#if ANDROID
        public bool CanRequestPackageInstalls(Activity activity)
        {
            if (Build.VERSION.SdkInt < BuildVersionCodes.O) return true;
            return activity.PackageManager.CanRequestPackageInstalls();
        }

        public void OpenInstallPermissionSettings(Activity activity, int requestCode)
        {
            CurrentState = UpdateState.PermissionRequired;
            EmitProgress(UpdateState.PermissionRequired, 100, 100, 0,
                "Autorize 'Instalar apps desconhecidos' para Vila Yacanto nas configurações para concluir a atualização.");
            Intent intent = new Intent(Settings.ActionManageUnknownAppSources,
                global::Android.Net.Uri.Parse("package:" + activity.PackageName));
            activity.StartActivityForResult(intent, requestCode);
        }

        public bool StartOfficialAndroidInstall(Activity activity, string validatedApkPath, out string errorMsg)
        {
            errorMsg = "";
            if (string.IsNullOrEmpty(validatedApkPath) || !File.Exists(validatedApkPath))
            {
                errorMsg = "Arquivo APK validado não encontrado.";
                return false;
            }

            try
            {
                EmitProgress(UpdateState.Installing, 100, 100, 0, "Download concluído! Preparando instalação...");
                PackageInstaller installer = activity.PackageManager.PackageInstaller;
                PackageInstaller.SessionParams sessionParams = new PackageInstaller.SessionParams(PackageInstallMode.FullInstall);
                sessionParams.SetAppPackageName(OfficialPackageName);

                int sessionId = installer.CreateSession(sessionParams);
                using (PackageInstaller.Session session = installer.OpenSession(sessionId))
                {
                    using (Stream outStream = session.OpenWrite("vilayacanto_update.apk", 0, new FileInfo(validatedApkPath).Length))
                    using (FileStream inStream = File.OpenRead(validatedApkPath))
                    {
                        inStream.CopyTo(outStream);
                        session.Fsync(outStream);
                    }

                    Intent callbackIntent = new Intent(activity, typeof(VilaYacanto.AndroidApp.ApkInstallResultReceiver));
                    callbackIntent.SetAction(InstallResultAction);
                    PendingIntentFlags flags = Build.VERSION.SdkInt >= BuildVersionCodes.S
                        ? (PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Mutable)
                        : PendingIntentFlags.UpdateCurrent;
                    PendingIntent pendingIntent = PendingIntent.GetBroadcast(activity, sessionId, callbackIntent, flags);
                    session.Commit(pendingIntent.IntentSender);
                }
                return true;
            }
            catch (Exception ex)
            {
                errorMsg = "Não foi possível abrir o instalador do Android: " + ex.Message;
                FailDownload(errorMsg);
                return false;
            }
        }
#endif

        public void ReportInstallResult(bool success, string message)
        {
            if (success)
            {
                CurrentState = UpdateState.UpToDate;
                EmitProgress(UpdateState.UpToDate, 100, 100, 0, "Atualização concluída com sucesso!");
            }
            else
            {
                FailDownload(message);
            }
        }

        // =====================================================================
        // HELPERS
        // =====================================================================
        private ApkValidationResult FailDownload(string errorMsg)
        {
            CurrentState = UpdateState.Error;
            CurrentProgress = new DownloadProgressInfo
            {
                State = UpdateState.Error,
                StatusText = errorMsg,
                ErrorMessage = errorMsg
            };
            if (OnProgressChanged != null) OnProgressChanged(CurrentProgress);
            if (OnStatusMessage != null) OnStatusMessage(errorMsg);
            return new ApkValidationResult { IsValid = false, ErrorMessage = errorMsg };
        }

        private void EmitProgress(UpdateState state, long received, long total, double speed, string status)
        {
            CurrentState = state;
            int pct = (total > 0) ? (int)Math.Max(0, Math.Min(100, (received * 100L) / total)) : 0;
            CurrentProgress = new DownloadProgressInfo
            {
                State = state,
                BytesReceived = received,
                TotalBytes = total,
                SpeedBytesPerSec = speed,
                Percent = pct,
                StatusText = status ?? ""
            };
            if (OnProgressChanged != null) OnProgressChanged(CurrentProgress);
        }

        private static HttpClient CreateHttpClient()
        {
            HttpClientHandler handler = new HttpClientHandler
            {
                AllowAutoRedirect = true,
                CookieContainer = new CookieContainer()
            };
            HttpClient c = new HttpClient(handler);
            c.Timeout = TimeSpan.FromMinutes(10);
            c.DefaultRequestHeaders.UserAgent.ParseAdd("VilaYacantoUpdater/1.0 (Android)");
            return c;
        }

        private static bool HasInternetConnection()
        {
#if ANDROID
            try
            {
                ConnectivityManager cm = (ConnectivityManager)Application.Context.GetSystemService(Context.ConnectivityService);
                if (cm == null) return true;
                if (Build.VERSION.SdkInt >= BuildVersionCodes.M)
                {
                    Network net = cm.ActiveNetwork;
                    if (net == null) return false;
                    NetworkCapabilities caps = cm.GetNetworkCapabilities(net);
                    return caps != null && caps.HasCapability(NetCapability.Internet);
                }
                NetworkInfo ni = cm.ActiveNetworkInfo;
                return ni != null && ni.IsConnected;
            }
            catch { return true; }
#else
            return true;
#endif
        }

        private static bool HasEnoughStorageSpace(string path, long requiredBytes)
        {
#if ANDROID
            try
            {
                StatFs stat = new StatFs(path);
                return stat.AvailableBytes >= requiredBytes;
            }
            catch { return true; }
#else
            return true;
#endif
        }

        private static void TryDeleteFile(string path)
        {
            try { if (!string.IsNullOrEmpty(path) && File.Exists(path)) File.Delete(path); } catch { }
        }

        public static string FormatBytes(long bytes)
        {
            if (bytes >= 1024L * 1024L) return string.Format("{0:F1} MB", bytes / (1024.0 * 1024.0));
            if (bytes >= 1024L) return string.Format("{0:F0} KB", bytes / 1024.0);
            return bytes + " B";
        }
    }
}
