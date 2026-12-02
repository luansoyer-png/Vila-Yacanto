using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace VilaYacanto.Licensing
{
    public enum LicenseVerificationStatus
    {
        Approved = 0,
        Denied = 1,
        NetworkError = 2,
        RateLimited = 3,
        InvalidInput = 4,
        NotConfigured = 5,
        ServerError = 6
    }

    [Serializable]
    public class LicenseConfig
    {
        public string ValidationEndpointUrl { get; set; }
        public string PurchaseUrl { get; set; }
        public string SpreadsheetId { get; set; }
        public int RequestTimeoutSeconds { get; set; }
        public int MaxClientAttemptsPerMinute { get; set; }
        public int OfflineGraceMinutes { get; set; }
        /// <summary>
        /// Época mínima de validação de licença exigida por esta versão do APK.
        /// Atualizações comuns mantêm o mesmo valor (não exigem nova verificação online).
        /// Somente quando uma atualização incrementar este valor será solicitada nova validação online.
        /// </summary>
        public int RequiredLicenseEpoch { get; set; }

        public LicenseConfig()
        {
            ValidationEndpointUrl = "";
            PurchaseUrl = "";
            SpreadsheetId = "1SVJYescj9Hriy6kCXpIZF0NvOkMc42pwyCxDl4TxLYg";
            RequestTimeoutSeconds = 15;
            MaxClientAttemptsPerMinute = 6;
            OfflineGraceMinutes = 0;
            RequiredLicenseEpoch = 1;
        }
    }

    [Serializable]
    public class LicenseRegistrationData
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string RegisteredUtcIso { get; set; }
        public string LastVerifiedUtcIso { get; set; }
        public string ServerToken { get; set; }
        public long LastVerifiedUnix { get; set; }
        public long OfflineValidUntilUnix { get; set; }
        public int ValidatedLicenseEpoch { get; set; }
        public long ValidatedAppVersionCode { get; set; }
        public string DeviceIdHash { get; set; }
        public string LocalIntegrityHash { get; set; }
    }

    /// <summary>
    /// Armazenamento seguro complementar (no Android, usa Android Keystore + SharedPreferences fora do cache).
    /// </summary>
    public interface ILicenseSecureStore
    {
        string ReadProtectedJson();
        void WriteProtectedJson(string json);
    }

    [Serializable]
    internal class LicenseRequestPayload
    {
        public string name { get; set; }
        public string email { get; set; }
        public string nonce { get; set; }
        public string deviceId { get; set; }
        public long clientTimestamp { get; set; }
    }

    [Serializable]
    internal class LicenseServerResponse
    {
        public bool authorized { get; set; }
        public string code { get; set; }
        public string message { get; set; }
        public string playerName { get; set; }
        public string nonce { get; set; }
        public long serverTimestamp { get; set; }
        public long expiresAt { get; set; }
        public string token { get; set; }
    }

    [Serializable]
    internal class SignedTokenPayload
    {
        public int v { get; set; }
        public int a { get; set; }
        public string n { get; set; }
        public string e { get; set; }
        public string c { get; set; }
        public string nc { get; set; }
        public long ts { get; set; }
        public long exp { get; set; }
        public string d { get; set; }
    }

    public class LicenseVerificationResult
    {
        public LicenseVerificationStatus Status { get; set; }
        public bool Authorized { get; set; }
        public bool UsedOfflineGrace { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public string ServerToken { get; set; }
        public long ServerTimestamp { get; set; }
        public long ExpiresAt { get; set; }
    }

    /// <summary>
    /// Gerenciador oficial de cadastro e validação online de licença do Vila Yacanto (Android APK).
    /// Totalmente independente dos arquivos de Save (armazenado em DataRoot/License/license_registration.json).
    /// </summary>
    public class LicenseManager
    {
        private static readonly Regex EmailRegex = new Regex(
            @"^[^\s@]+@[^\s@]+\.[^\s@]{2,}$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private static readonly Regex Hex64Regex = new Regex(
            @"^[0-9a-fA-F]{64}$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private readonly string _dataRoot;
        private readonly string _licenseDir;
        private readonly string _registrationPath;
        private readonly string _deviceIdHash;
        private readonly ILicenseSecureStore _secureStore;
        private readonly long _appVersionCode;
        private readonly object _rateLock = new object();
        private readonly Queue<DateTime> _recentAttemptsUtc = new Queue<DateTime>();
        private int _requestInFlight = 0;

        public LicenseConfig Config { get; private set; }
        public LicenseRegistrationData SavedRegistration { get; private set; }
        public LicenseVerificationResult LastResult { get; private set; }

        /// <summary>
        /// Permite endpoint http://127.0.0.1 exclusivamente em suítes de teste automatizadas locais.
        /// Em produção (APK), deve permanecer sempre false (HTTPS obrigatório).
        /// </summary>
        internal bool AllowInsecureLoopbackForTests { get; set; }

        public bool HasSavedRegistration
        {
            get
            {
                return SavedRegistration != null
                    && !string.IsNullOrWhiteSpace(SavedRegistration.FullName)
                    && !string.IsNullOrWhiteSpace(SavedRegistration.Email);
            }
        }

        public LicenseManager(string dataRoot, string rawDeviceIdentifier = null, LicenseConfig configOverride = null,
            ILicenseSecureStore secureStore = null, long appVersionCode = 18)
        {
            _dataRoot = string.IsNullOrEmpty(dataRoot) ? AppDomain.CurrentDomain.BaseDirectory : dataRoot;
            _licenseDir = Path.Combine(_dataRoot, "License");
            _registrationPath = Path.Combine(_licenseDir, "license_registration.json");
            _deviceIdHash = ComputeSha256Hex("vy_dev_v1:" + (rawDeviceIdentifier ?? Environment.MachineName ?? "android"));
            _secureStore = secureStore;
            _appVersionCode = appVersionCode;

            Config = configOverride ?? LoadConfig(_dataRoot);
            SavedRegistration = LoadSavedRegistration();
        }

        public static LicenseConfig LoadConfig(string dataRoot)
        {
            LicenseConfig cfg = new LicenseConfig();
            try
            {
                string cfgPath = Path.Combine(dataRoot, "Assets", "Config", "license_config.json");
                if (File.Exists(cfgPath))
                {
                    string json = File.ReadAllText(cfgPath, Encoding.UTF8);
                    JavaScriptSerializer ser = new JavaScriptSerializer();
                    LicenseConfig loaded = ser.Deserialize<LicenseConfig>(json);
                    if (loaded != null)
                    {
                        cfg.ValidationEndpointUrl = (loaded.ValidationEndpointUrl ?? "").Trim();
                        cfg.PurchaseUrl = (loaded.PurchaseUrl ?? "").Trim();
                        if (!string.IsNullOrWhiteSpace(loaded.SpreadsheetId))
                            cfg.SpreadsheetId = loaded.SpreadsheetId.Trim();
                        if (loaded.RequestTimeoutSeconds >= 5 && loaded.RequestTimeoutSeconds <= 60)
                            cfg.RequestTimeoutSeconds = loaded.RequestTimeoutSeconds;
                        if (loaded.MaxClientAttemptsPerMinute >= 2 && loaded.MaxClientAttemptsPerMinute <= 30)
                            cfg.MaxClientAttemptsPerMinute = loaded.MaxClientAttemptsPerMinute;
                        if (loaded.OfflineGraceMinutes >= 0 && loaded.OfflineGraceMinutes <= 1440)
                            cfg.OfflineGraceMinutes = loaded.OfflineGraceMinutes;
                        if (loaded.RequiredLicenseEpoch >= 1)
                            cfg.RequiredLicenseEpoch = loaded.RequiredLicenseEpoch;
                    }
                }
            }
            catch { }
            return cfg;
        }

        public static string NormalizeName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "";
            string trimmed = name.Trim();
            return Regex.Replace(trimmed, @"\s+", " ").ToLowerInvariant();
        }

        public static string CleanDisplayName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "";
            return Regex.Replace(name.Trim(), @"\s+", " ");
        }

        public static string NormalizeEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return "";
            return email.Trim().ToLowerInvariant();
        }

        public static bool IsValidEmailFormat(string email)
        {
            string norm = NormalizeEmail(email);
            if (norm.Length < 5 || norm.Length > 254) return false;
            return EmailRegex.IsMatch(norm);
        }

        public bool IsEndpointConfigured()
        {
            if (Config == null) return false;
            if (HasCustomWebAppEndpoint()) return true;
            return !string.IsNullOrWhiteSpace(Config.SpreadsheetId);
        }

        public bool HasCustomWebAppEndpoint()
        {
            if (Config == null || string.IsNullOrWhiteSpace(Config.ValidationEndpointUrl))
                return false;

            string url = Config.ValidationEndpointUrl.Trim();
            if (url.IndexOf("COLE_SUA_URL", StringComparison.OrdinalIgnoreCase) >= 0)
                return false;

            Uri uri;
            if (!Uri.TryCreate(url, UriKind.Absolute, out uri))
                return false;

            if (uri.Scheme.Equals("https", StringComparison.OrdinalIgnoreCase))
                return true;

            if (AllowInsecureLoopbackForTests && uri.Scheme.Equals("http", StringComparison.OrdinalIgnoreCase) && uri.IsLoopback)
                return true;

            return false;
        }

        public bool HasValidPurchaseUrl()
        {
            if (Config == null || string.IsNullOrWhiteSpace(Config.PurchaseUrl)) return false;
            Uri uri;
            return Uri.TryCreate(Config.PurchaseUrl.Trim(), UriKind.Absolute, out uri)
                && uri.Scheme.Equals("https", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Verifica localmente se este dispositivo já possui uma autorização de licença validada,
        /// íntegra (HMAC vinculado ao dispositivo) e compatível com a época exigida pela versão atual.
        /// NÃO acessa a internet: permite abrir e jogar 100% offline sem verificações repetidas!
        /// </summary>
        public bool TryAuthorizeLocally(out LicenseVerificationResult localResult, out bool requiresUpdateRevalidation)
        {
            localResult = null;
            requiresUpdateRevalidation = false;

            if (SavedRegistration == null)
                return false;

            if (string.IsNullOrWhiteSpace(SavedRegistration.FullName)
                || string.IsNullOrWhiteSpace(SavedRegistration.Email)
                || string.IsNullOrWhiteSpace(SavedRegistration.ServerToken))
                return false;

            // Confere vínculo com este dispositivo e integridade criptográfica local (detecta adulteração/corrupção!)
            if (!string.IsNullOrEmpty(SavedRegistration.DeviceIdHash)
                && !string.Equals(SavedRegistration.DeviceIdHash, _deviceIdHash, StringComparison.Ordinal))
                return false;

            string expectedHash = ComputeLocalIntegrityHash(SavedRegistration);
            string legacyHash = ComputeLegacyIntegrityHash(SavedRegistration);
            bool hashValid = string.Equals(SavedRegistration.LocalIntegrityHash, expectedHash, StringComparison.Ordinal)
                          || string.Equals(SavedRegistration.LocalIntegrityHash, legacyHash, StringComparison.Ordinal);
            if (!hashValid)
                return false;

            int requiredEpoch = (Config != null && Config.RequiredLicenseEpoch >= 1) ? Config.RequiredLicenseEpoch : 1;
            int validatedEpoch = SavedRegistration.ValidatedLicenseEpoch >= 1 ? SavedRegistration.ValidatedLicenseEpoch : 1;

            // Somente exige nova validação online quando uma atualização explicitamente incrementar RequiredLicenseEpoch!
            if (validatedEpoch < requiredEpoch)
            {
                requiresUpdateRevalidation = true;
                return false;
            }

            localResult = SetLast(new LicenseVerificationResult
            {
                Status = LicenseVerificationStatus.Approved,
                Authorized = true,
                UsedOfflineGrace = true,
                Code = "LOCAL_VALID_OFFLINE",
                Message = "Licença validada localmente (modo offline liberado).",
                DisplayName = SavedRegistration.FullName,
                Email = SavedRegistration.Email,
                ServerToken = SavedRegistration.ServerToken,
                ServerTimestamp = SavedRegistration.LastVerifiedUnix
            });
            return true;
        }

        /// <summary>
        /// Verifica o cadastro salvo localmente:
        /// - Se já houver licença local válida e nenhuma atualização exigir nova validação, libera IMEDIATAMENTE (inclusive offline!).
        /// - Só consulta a internet na 1ª ativação, se os dados estiverem ausentes/corrompidos, ou se uma atualização exigir revalidação.
        /// </summary>
        public Task<LicenseVerificationResult> VerifySavedRegistrationAsync()
        {
            LicenseVerificationResult localRes;
            bool requiresUpdateReval;
            if (TryAuthorizeLocally(out localRes, out requiresUpdateReval))
                return Task.FromResult(localRes);

            if (!HasSavedRegistration)
            {
                return Task.FromResult(new LicenseVerificationResult
                {
                    Status = LicenseVerificationStatus.InvalidInput,
                    Authorized = false,
                    Code = "NO_REGISTRATION",
                    Message = "Nenhum cadastro local encontrado. Informe seu nome e e-mail."
                });
            }

            return VerifyLicenseAsync(SavedRegistration.FullName, SavedRegistration.Email, allowOfflineGraceIfConfigured: !requiresUpdateReval);
        }

        /// <summary>
        /// Envia nome e e-mail ao serviço oficial de validação em HTTPS e valida a resposta assinada.
        /// Somente persiste/atualiza o cadastro local quando a licença for efetivamente aprovada pelo servidor.
        /// </summary>
        public Task<LicenseVerificationResult> VerifyLicenseAsync(string fullName, string email, bool allowOfflineGraceIfConfigured = false)
        {
            return Task.Run(() => VerifyLicenseInternal(fullName, email, allowOfflineGraceIfConfigured));
        }

        private LicenseVerificationResult VerifyLicenseInternal(string fullName, string email, bool allowOfflineGraceIfConfigured)
        {
            string displayName = CleanDisplayName(fullName);
            string normName = NormalizeName(fullName);
            string normEmail = NormalizeEmail(email);

            if (string.IsNullOrWhiteSpace(normName) || normName.Length < 2)
            {
                return SetLast(new LicenseVerificationResult
                {
                    Status = LicenseVerificationStatus.InvalidInput,
                    Authorized = false,
                    Code = "INVALID_NAME",
                    Message = "Informe seu nome completo."
                });
            }

            if (!IsValidEmailFormat(normEmail))
            {
                return SetLast(new LicenseVerificationResult
                {
                    Status = LicenseVerificationStatus.InvalidInput,
                    Authorized = false,
                    Code = "INVALID_EMAIL",
                    Message = "Informe um endereço de e-mail válido."
                });
            }

            if (!IsEndpointConfigured())
            {
                return SetLast(new LicenseVerificationResult
                {
                    Status = LicenseVerificationStatus.NotConfigured,
                    Authorized = false,
                    Code = "ENDPOINT_NOT_CONFIGURED",
                    Message = "O endereço do serviço oficial de licenças ainda não foi configurado neste APK."
                });
            }

            // Impede requisições simultâneas duplicadas
            if (Interlocked.CompareExchange(ref _requestInFlight, 1, 0) != 0)
            {
                return SetLast(new LicenseVerificationResult
                {
                    Status = LicenseVerificationStatus.RateLimited,
                    Authorized = false,
                    Code = "REQUEST_IN_FLIGHT",
                    Message = "Já existe uma verificação em andamento. Aguarde um instante."
                });
            }

            try
            {
                if (!ConsumeClientRateLimitSlot())
                {
                    return SetLast(new LicenseVerificationResult
                    {
                        Status = LicenseVerificationStatus.RateLimited,
                        Authorized = false,
                        Code = "CLIENT_RATE_LIMITED",
                        Message = "Muitas tentativas em sequência. Aguarde alguns segundos antes de tentar novamente."
                    });
                }

                // Modo 1: Serviço Web App (Google Apps Script) quando configurado
                if (HasCustomWebAppEndpoint())
                {
                    string nonce = GenerateSecureNonceHex(16); // 128-bit single-use nonce
                    long clientNow = GetUtcUnixSeconds();

                    LicenseRequestPayload payload = new LicenseRequestPayload
                    {
                        name = displayName,
                        email = normEmail,
                        nonce = nonce,
                        deviceId = _deviceIdHash,
                        clientTimestamp = clientNow
                    };

                    string rawBody;
                    LicenseVerificationStatus netErr;
                    string netMsg;
                    if (!ExecuteHttpsPost(Config.ValidationEndpointUrl.Trim(), payload, out rawBody, out netErr, out netMsg))
                    {
                        if (allowOfflineGraceIfConfigured && netErr == LicenseVerificationStatus.NetworkError && TryValidateOfflineGrace(normName, normEmail))
                        {
                            return SetLast(new LicenseVerificationResult
                            {
                                Status = LicenseVerificationStatus.Approved,
                                Authorized = true,
                                UsedOfflineGrace = true,
                                Code = "OFFLINE_GRACE",
                                Message = "Acesso temporário liberado dentro do prazo de tolerância offline.",
                                DisplayName = SavedRegistration.FullName,
                                Email = SavedRegistration.Email,
                                ServerToken = SavedRegistration.ServerToken
                            });
                        }

                        return SetLast(new LicenseVerificationResult
                        {
                            Status = netErr,
                            Authorized = false,
                            Code = netErr == LicenseVerificationStatus.NetworkError ? "NETWORK_ERROR" : "SERVER_ERROR",
                            Message = netMsg
                        });
                    }

                    return SetLast(ParseAndValidateServerResponse(rawBody, displayName, normName, normEmail, nonce));
                }

                // Modo 2: Consulta direta via HTTPS CSV oficial da planilha (EMPRESA = Nome, CODIGO = E-mail, STATUS = ON/OK/TRUE)
                return SetLast(VerifyViaOfficialSheetCsv(displayName, normName, normEmail, allowOfflineGraceIfConfigured));
            }
            finally
            {
                Interlocked.Exchange(ref _requestInFlight, 0);
            }
        }

        private LicenseVerificationResult VerifyViaOfficialSheetCsv(string displayName, string normName, string normEmail, bool allowOfflineGraceIfConfigured)
        {
            string csvUrl = string.Format(
                "https://docs.google.com/spreadsheets/d/{0}/export?format=csv&gid=0",
                Config.SpreadsheetId.Trim());

            string csvText = null;
            LicenseVerificationStatus errStatus = LicenseVerificationStatus.NetworkError;
            string errMsg = "Não foi possível verificar a autorização. Verifique sua conexão com a internet e tente novamente.";

            try
            {
#if !ANDROID
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
#endif
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(csvUrl);
                req.Method = "GET";
                req.UserAgent = "VilaYacanto-Android-LicenseClient/1.0";
                req.Timeout = Math.Max(5, Config.RequestTimeoutSeconds) * 1000;
                req.ReadWriteTimeout = Math.Max(5, Config.RequestTimeoutSeconds) * 1000;
                req.AllowAutoRedirect = true;
                req.MaximumAutomaticRedirections = 5;

                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                {
                    int code = (int)resp.StatusCode;
                    if (code < 200 || code >= 300)
                    {
                        errStatus = LicenseVerificationStatus.ServerError;
                        errMsg = "Planilha indisponível no momento (HTTP " + code + "). Tente novamente.";
                    }
                    else
                    {
                        using (Stream st = resp.GetResponseStream())
                        using (StreamReader sr = new StreamReader(st, Encoding.UTF8))
                            csvText = sr.ReadToEnd();
                    }
                }
            }
            catch (WebException wex)
            {
                errStatus = (wex.Response == null) ? LicenseVerificationStatus.NetworkError : LicenseVerificationStatus.ServerError;
                errMsg = "Não foi possível conectar ao servidor de licenças. Verifique sua internet e tente novamente.";
            }
            catch
            {
                errStatus = LicenseVerificationStatus.NetworkError;
            }

            if (string.IsNullOrWhiteSpace(csvText))
            {
                if (allowOfflineGraceIfConfigured && errStatus == LicenseVerificationStatus.NetworkError && TryValidateOfflineGrace(normName, normEmail))
                {
                    return new LicenseVerificationResult
                    {
                        Status = LicenseVerificationStatus.Approved,
                        Authorized = true,
                        UsedOfflineGrace = true,
                        Code = "OFFLINE_GRACE",
                        Message = "Acesso temporário liberado dentro do prazo de tolerância offline.",
                        DisplayName = SavedRegistration.FullName,
                        Email = SavedRegistration.Email,
                        ServerToken = SavedRegistration.ServerToken
                    };
                }
                return new LicenseVerificationResult
                {
                    Status = errStatus,
                    Authorized = false,
                    Code = errStatus == LicenseVerificationStatus.NetworkError ? "NETWORK_ERROR" : "SERVER_ERROR",
                    Message = errMsg
                };
            }

            string trimmedStart = csvText.TrimStart();
            if (trimmedStart.StartsWith("<", StringComparison.Ordinal))
            {
                return new LicenseVerificationResult
                {
                    Status = LicenseVerificationStatus.ServerError,
                    Authorized = false,
                    Code = "INVALID_RESPONSE_FORMAT",
                    Message = "A planilha retornou HTML em vez de dados CSV. Verifique a permissão de leitura da planilha."
                };
            }

            List<List<string>> rows = ParseCsvRows(csvText);
            if (rows.Count < 2)
            {
                return new LicenseVerificationResult
                {
                    Status = LicenseVerificationStatus.Denied,
                    Authorized = false,
                    Code = "DENIED",
                    Message = "Licença não encontrada ou não aprovada.",
                    DisplayName = displayName,
                    Email = normEmail
                };
            }

            // Localiza colunas EMPRESA (Nome), CODIGO (E-mail), STATUS e SITUAÇÃO (com fallback A=0, B=1, C=2, E=4)
            List<string> headers = rows[0];
            int colName = -1, colEmail = -1, colStatus = -1, colSituation = -1;
            for (int c = 0; c < headers.Count; c++)
            {
                string h = NormalizeHeader(headers[c]);
                if (colName == -1 && (h == "empresa" || h == "nome" || h == "nome completo" || h == "jogador"))
                    colName = c;
                else if (colEmail == -1 && (h == "codigo" || h == "licenca" || h == "email" || h == "e-mail"))
                    colEmail = c;
                else if (colStatus == -1 && h == "status")
                    colStatus = c;
                else if (colSituation == -1 && h == "situacao")
                    colSituation = c;
            }
            if (colName == -1) colName = 0;
            if (colEmail == -1) colEmail = 1;
            if (colStatus == -1) colStatus = 2;

            for (int r = 1; r < rows.Count; r++)
            {
                List<string> row = rows[r];
                string rNameRaw = colName < row.Count ? row[colName] : "";
                string rEmailRaw = colEmail < row.Count ? row[colEmail] : "";
                string rStatusRaw = colStatus < row.Count ? row[colStatus] : "";
                string rSitRaw = (colSituation >= 0 && colSituation < row.Count) ? row[colSituation] : "";

                if (NormalizeName(rNameRaw) == normName && NormalizeEmail(rEmailRaw) == normEmail)
                {
                    string stUp = (rStatusRaw ?? "").Trim().ToUpperInvariant();
                    string sitUp = NormalizeHeader(rSitRaw);
                    bool statusOk = (stUp == "ON" || stUp == "OK" || stUp == "TRUE" || stUp == "SIM" || stUp == "ATIVO");
                    bool situationBlocked = (sitUp == "vencido" || sitUp == "cancelado" || sitUp == "bloqueado" || sitUp == "inativo");

                    if (statusOk && !situationBlocked)
                    {
                        string confirmedName = CleanDisplayName(rNameRaw);
                        long nowUnix = GetUtcUnixSeconds();
                        string localToken = "sheet." + ComputeSha256Hex(_deviceIdHash + "|" + normName + "|" + normEmail + "|" + nowUnix);
                        SaveApprovedRegistration(confirmedName, normEmail, localToken, nowUnix);
                        return new LicenseVerificationResult
                        {
                            Status = LicenseVerificationStatus.Approved,
                            Authorized = true,
                            Code = "APPROVED",
                            Message = "Licença aprovada.",
                            DisplayName = confirmedName,
                            Email = normEmail,
                            ServerToken = localToken,
                            ServerTimestamp = nowUnix,
                            ExpiresAt = nowUnix + 600
                        };
                    }

                    // Registro encontrado na mesma linha, mas STATUS não está ativo ou SITUAÇÃO vencida/cancelada
                    return new LicenseVerificationResult
                    {
                        Status = LicenseVerificationStatus.Denied,
                        Authorized = false,
                        Code = "DENIED",
                        Message = "Licença não encontrada ou não aprovada.",
                        DisplayName = displayName,
                        Email = normEmail
                    };
                }
            }

            return new LicenseVerificationResult
            {
                Status = LicenseVerificationStatus.Denied,
                Authorized = false,
                Code = "DENIED",
                Message = "Licença não encontrada ou não aprovada.",
                DisplayName = displayName,
                Email = normEmail
            };
        }

        private static string NormalizeHeader(string value)
        {
            string s = (value ?? "").Trim().ToLowerInvariant();
            return s
                .Replace('á', 'a').Replace('à', 'a').Replace('ã', 'a').Replace('â', 'a')
                .Replace('é', 'e').Replace('ê', 'e')
                .Replace('í', 'i')
                .Replace('ó', 'o').Replace('õ', 'o').Replace('ô', 'o')
                .Replace('ú', 'u')
                .Replace('ç', 'c');
        }

        private static List<List<string>> ParseCsvRows(string csv)
        {
            List<List<string>> rows = new List<List<string>>();
            List<string> curRow = new List<string>();
            StringBuilder curField = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < csv.Length; i++)
            {
                char ch = csv[i];
                if (inQuotes)
                {
                    if (ch == '"')
                    {
                        if (i + 1 < csv.Length && csv[i + 1] == '"') { curField.Append('"'); i++; }
                        else inQuotes = false;
                    }
                    else curField.Append(ch);
                }
                else
                {
                    if (ch == '"') inQuotes = true;
                    else if (ch == ',') { curRow.Add(curField.ToString()); curField.Length = 0; }
                    else if (ch == '\r') { }
                    else if (ch == '\n')
                    {
                        curRow.Add(curField.ToString());
                        curField.Length = 0;
                        rows.Add(curRow);
                        curRow = new List<string>();
                    }
                    else curField.Append(ch);
                }
            }
            if (curField.Length > 0 || curRow.Count > 0)
            {
                curRow.Add(curField.ToString());
                rows.Add(curRow);
            }
            return rows;
        }

        private bool ExecuteHttpsPost(
            string url,
            LicenseRequestPayload payload,
            out string responseBody,
            out LicenseVerificationStatus errorStatus,
            out string errorMessage)
        {
            responseBody = null;
            errorStatus = LicenseVerificationStatus.NetworkError;
            errorMessage = "Não foi possível verificar a autorização. Verifique sua conexão com a internet e tente novamente.";

            try
            {
#if !ANDROID
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
#endif
                JavaScriptSerializer ser = new JavaScriptSerializer();
                string json = ser.Serialize(payload);
                byte[] bytes = Encoding.UTF8.GetBytes(json);

                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                req.Method = "POST";
                req.ContentType = "text/plain; charset=utf-8"; // Evita preflight e garante leitura em Google Apps Script doPost(e)
                req.Accept = "application/json";
                req.UserAgent = "VilaYacanto-Android-LicenseClient/1.0";
                req.Timeout = Math.Max(5, Config.RequestTimeoutSeconds) * 1000;
                req.ReadWriteTimeout = Math.Max(5, Config.RequestTimeoutSeconds) * 1000;
                req.AllowAutoRedirect = true;
                req.MaximumAutomaticRedirections = 5;
                req.ContentLength = bytes.Length;

                using (Stream reqStream = req.GetRequestStream())
                {
                    reqStream.Write(bytes, 0, bytes.Length);
                }

                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                {
                    int statusCode = (int)resp.StatusCode;
                    if (statusCode < 200 || statusCode >= 300)
                    {
                        errorStatus = LicenseVerificationStatus.ServerError;
                        errorMessage = "O serviço de licenças retornou erro HTTP " + statusCode + ". Tente novamente.";
                        return false;
                    }

                    using (Stream respStream = resp.GetResponseStream())
                    using (StreamReader reader = new StreamReader(respStream, Encoding.UTF8))
                    {
                        responseBody = reader.ReadToEnd();
                    }
                    return true;
                }
            }
            catch (WebException wex)
            {
                if (wex.Status == WebExceptionStatus.NameResolutionFailure
                    || wex.Status == WebExceptionStatus.ConnectFailure
                    || wex.Status == WebExceptionStatus.Timeout
                    || wex.Status == WebExceptionStatus.ConnectionClosed
                    || wex.Status == WebExceptionStatus.SendFailure
                    || wex.Status == WebExceptionStatus.ReceiveFailure
                    || wex.Status == WebExceptionStatus.ProxyNameResolutionFailure
                    || wex.Response == null)
                {
                    errorStatus = LicenseVerificationStatus.NetworkError;
                    errorMessage = "Não foi possível conectar ao serviço de licenças. Verifique sua conexão com a internet e tente novamente.";
                }
                else
                {
                    errorStatus = LicenseVerificationStatus.ServerError;
                    errorMessage = "O serviço de licenças está temporariamente indisponível. Tente novamente em instantes.";
                }
                return false;
            }
            catch
            {
                errorStatus = LicenseVerificationStatus.NetworkError;
                errorMessage = "Não foi possível verificar a autorização no momento. Verifique sua internet e tente novamente.";
                return false;
            }
        }

        private LicenseVerificationResult ParseAndValidateServerResponse(
            string rawBody,
            string displayName,
            string normName,
            string normEmail,
            string expectedNonce)
        {
            if (string.IsNullOrWhiteSpace(rawBody))
            {
                return new LicenseVerificationResult
                {
                    Status = LicenseVerificationStatus.ServerError,
                    Authorized = false,
                    Code = "EMPTY_RESPONSE",
                    Message = "Resposta vazia do serviço de licenças. Tente novamente."
                };
            }

            string trimmed = rawBody.TrimStart();
            if (!trimmed.StartsWith("{"))
            {
                // Bloqueia páginas HTML de erro, login do Google ou proxies interceptando a requisição
                return new LicenseVerificationResult
                {
                    Status = LicenseVerificationStatus.ServerError,
                    Authorized = false,
                    Code = "INVALID_RESPONSE_FORMAT",
                    Message = "Resposta inesperada do servidor de licenças. Verifique a implantação do serviço."
                };
            }

            LicenseServerResponse resp;
            try
            {
                JavaScriptSerializer ser = new JavaScriptSerializer();
                resp = ser.Deserialize<LicenseServerResponse>(trimmed);
            }
            catch
            {
                return new LicenseVerificationResult
                {
                    Status = LicenseVerificationStatus.ServerError,
                    Authorized = false,
                    Code = "MALFORMED_JSON",
                    Message = "Não foi possível interpretar a resposta do serviço de licenças."
                };
            }

            if (resp == null)
            {
                return new LicenseVerificationResult
                {
                    Status = LicenseVerificationStatus.ServerError,
                    Authorized = false,
                    Code = "NULL_RESPONSE",
                    Message = "Resposta inválida do serviço de licenças."
                };
            }

            string code = (resp.code ?? "").Trim().ToUpperInvariant();
            if (code == "RATE_LIMITED")
            {
                return new LicenseVerificationResult
                {
                    Status = LicenseVerificationStatus.RateLimited,
                    Authorized = false,
                    Code = "RATE_LIMITED",
                    Message = string.IsNullOrWhiteSpace(resp.message)
                        ? "Muitas tentativas de verificação. Aguarde alguns minutos e tente novamente."
                        : resp.message
                };
            }

            if (code == "SERVER_ERROR")
            {
                return new LicenseVerificationResult
                {
                    Status = LicenseVerificationStatus.ServerError,
                    Authorized = false,
                    Code = "SERVER_ERROR",
                    Message = string.IsNullOrWhiteSpace(resp.message)
                        ? "Erro temporário no servidor de licenças. Tente novamente."
                        : resp.message
                };
            }

            // Proteção contra replay: o nonce devolvido deve ser idêntico ao nonce único desta requisição
            if (!string.Equals((resp.nonce ?? "").Trim(), expectedNonce, StringComparison.Ordinal))
            {
                return new LicenseVerificationResult
                {
                    Status = LicenseVerificationStatus.ServerError,
                    Authorized = false,
                    Code = "NONCE_MISMATCH",
                    Message = "Validação de integridade da resposta falhou (nonce inválido). Tente novamente."
                };
            }

            if (!resp.authorized)
            {
                return new LicenseVerificationResult
                {
                    Status = LicenseVerificationStatus.Denied,
                    Authorized = false,
                    Code = string.IsNullOrEmpty(code) ? "DENIED" : code,
                    Message = string.IsNullOrWhiteSpace(resp.message)
                        ? "Licença não encontrada ou não aprovada."
                        : resp.message,
                    DisplayName = displayName,
                    Email = normEmail
                };
            }

            // Validação rigorosa do token assinado pelo servidor (prazo, nonce, usuário, dispositivo e formato)
            long nowUnix = GetUtcUnixSeconds();
            if (!ValidateSignedTokenStructure(resp.token, normName, normEmail, expectedNonce, nowUnix, resp.serverTimestamp, resp.expiresAt))
            {
                return new LicenseVerificationResult
                {
                    Status = LicenseVerificationStatus.ServerError,
                    Authorized = false,
                    Code = "INVALID_TOKEN",
                    Message = "Token de autorização inválido ou expirado. Tente novamente."
                };
            }

            string confirmedName = string.IsNullOrWhiteSpace(resp.playerName) ? displayName : CleanDisplayName(resp.playerName);
            SaveApprovedRegistration(confirmedName, normEmail, resp.token, nowUnix);

            return new LicenseVerificationResult
            {
                Status = LicenseVerificationStatus.Approved,
                Authorized = true,
                Code = "APPROVED",
                Message = string.IsNullOrWhiteSpace(resp.message) ? "Licença aprovada." : resp.message,
                DisplayName = confirmedName,
                Email = normEmail,
                ServerToken = resp.token,
                ServerTimestamp = resp.serverTimestamp,
                ExpiresAt = resp.expiresAt
            };
        }

        private bool ValidateSignedTokenStructure(
            string token,
            string expectedNormName,
            string expectedNormEmail,
            string expectedNonce,
            long nowUnix,
            long serverTs,
            long expiresAt)
        {
            if (string.IsNullOrWhiteSpace(token)) return false;
            string[] parts = token.Split('.');
            if (parts.Length != 3) return false;
            if (!string.Equals(parts[0], "v1", StringComparison.Ordinal)) return false;
            if (!Hex64Regex.IsMatch(parts[2])) return false;

            if (expiresAt <= nowUnix) return false;
            if (serverTs <= 0 || Math.Abs(nowUnix - serverTs) > 900) return false;

            try
            {
                string payloadJson = DecodeBase64UrlToUtf8(parts[1]);
                JavaScriptSerializer ser = new JavaScriptSerializer();
                SignedTokenPayload tp = ser.Deserialize<SignedTokenPayload>(payloadJson);
                if (tp == null) return false;
                if (tp.v != 1 || tp.a != 1) return false;
                if (!string.Equals(tp.nc, expectedNonce, StringComparison.Ordinal)) return false;
                if (!string.Equals(tp.n, expectedNormName, StringComparison.Ordinal)) return false;
                if (!string.Equals(tp.e, expectedNormEmail, StringComparison.Ordinal)) return false;
                if (!string.Equals(tp.d ?? "", _deviceIdHash, StringComparison.Ordinal)) return false;
                if (tp.exp <= nowUnix) return false;
                return true;
            }
            catch
            {
                return false;
            }
        }

        private bool TryValidateOfflineGrace(string normName, string normEmail)
        {
            LicenseVerificationResult localRes;
            bool requiresUpdateReval;
            if (!TryAuthorizeLocally(out localRes, out requiresUpdateReval))
                return false;

            if (!string.Equals(NormalizeName(SavedRegistration.FullName), normName, StringComparison.Ordinal))
                return false;
            if (!string.Equals(NormalizeEmail(SavedRegistration.Email), normEmail, StringComparison.Ordinal))
                return false;

            return true;
        }

        private void SaveApprovedRegistration(string displayName, string normEmail, string serverToken, long verifiedUnix)
        {
            try
            {
                if (!Directory.Exists(_licenseDir))
                    Directory.CreateDirectory(_licenseDir);

                string nowIso = DateTime.UtcNow.ToString("o");
                int epoch = (Config != null && Config.RequiredLicenseEpoch >= 1) ? Config.RequiredLicenseEpoch : 1;
                long offlineUntil = (Config != null && Config.OfflineGraceMinutes > 0)
                    ? verifiedUnix + (Config.OfflineGraceMinutes * 60L)
                    : 0L;

                LicenseRegistrationData data = new LicenseRegistrationData
                {
                    FullName = displayName,
                    Email = normEmail,
                    RegisteredUtcIso = (SavedRegistration != null && !string.IsNullOrEmpty(SavedRegistration.RegisteredUtcIso))
                        ? SavedRegistration.RegisteredUtcIso
                        : nowIso,
                    LastVerifiedUtcIso = nowIso,
                    ServerToken = serverToken,
                    LastVerifiedUnix = verifiedUnix,
                    OfflineValidUntilUnix = offlineUntil,
                    ValidatedLicenseEpoch = epoch,
                    ValidatedAppVersionCode = _appVersionCode,
                    DeviceIdHash = _deviceIdHash
                };
                data.LocalIntegrityHash = ComputeLocalIntegrityHash(data);

                JavaScriptSerializer ser = new JavaScriptSerializer();
                string json = ser.Serialize(data);
                string tmp = _registrationPath + ".tmp";
                File.WriteAllText(tmp, json, Encoding.UTF8);
                if (File.Exists(_registrationPath)) File.Delete(_registrationPath);
                File.Move(tmp, _registrationPath);

                // Backup redundante seguro (no Android: Android Keystore + SharedPreferences, imune à limpeza de cache!)
                if (_secureStore != null)
                {
                    try { _secureStore.WriteProtectedJson(json); } catch { }
                }

                SavedRegistration = data;
            }
            catch { }
        }

        private LicenseRegistrationData LoadSavedRegistration()
        {
            // 1. Tenta ler do armazenamento interno persistente (FilesDir/License)
            LicenseRegistrationData primary = TryDeserializeRegistration(ReadTextSafe(_registrationPath));
            if (primary != null && IsRegistrationStructurallyValid(primary))
                return primary;

            // 2. Fallback automático: restaura do armazenamento seguro (Android Keystore) se o arquivo foi apagado/corrompido
            if (_secureStore != null)
            {
                try
                {
                    string secureJson = _secureStore.ReadProtectedJson();
                    LicenseRegistrationData backup = TryDeserializeRegistration(secureJson);
                    if (backup != null && IsRegistrationStructurallyValid(backup))
                    {
                        try
                        {
                            if (!Directory.Exists(_licenseDir)) Directory.CreateDirectory(_licenseDir);
                            File.WriteAllText(_registrationPath, secureJson, Encoding.UTF8);
                        }
                        catch { }
                        return backup;
                    }
                }
                catch { }
            }
            return null;
        }

        private static string ReadTextSafe(string path)
        {
            try { return File.Exists(path) ? File.ReadAllText(path, Encoding.UTF8) : null; }
            catch { return null; }
        }

        private static LicenseRegistrationData TryDeserializeRegistration(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return null;
            try
            {
                JavaScriptSerializer ser = new JavaScriptSerializer();
                LicenseRegistrationData data = ser.Deserialize<LicenseRegistrationData>(json);
                if (data == null || string.IsNullOrWhiteSpace(data.FullName) || string.IsNullOrWhiteSpace(data.Email))
                    return null;
                return data;
            }
            catch { return null; }
        }

        private bool IsRegistrationStructurallyValid(LicenseRegistrationData d)
        {
            if (d == null || string.IsNullOrWhiteSpace(d.FullName) || string.IsNullOrWhiteSpace(d.Email) || string.IsNullOrWhiteSpace(d.ServerToken))
                return false;
            if (!string.IsNullOrEmpty(d.DeviceIdHash) && !string.Equals(d.DeviceIdHash, _deviceIdHash, StringComparison.Ordinal))
                return false;
            string expected = ComputeLocalIntegrityHash(d);
            string legacy = ComputeLegacyIntegrityHash(d);
            return string.Equals(d.LocalIntegrityHash, expected, StringComparison.Ordinal)
                || string.Equals(d.LocalIntegrityHash, legacy, StringComparison.Ordinal);
        }

        private string ComputeLocalIntegrityHash(LicenseRegistrationData d)
        {
            string raw = string.Format("vy_loc_v2|{0}|{1}|{2}|{3}|{4}|{5}|{6}",
                _deviceIdHash,
                NormalizeName(d.FullName),
                NormalizeEmail(d.Email),
                d.ServerToken ?? "",
                d.LastVerifiedUnix,
                d.ValidatedLicenseEpoch,
                d.OfflineValidUntilUnix);
            byte[] key = Encoding.UTF8.GetBytes("VY_KEY_v2_" + _deviceIdHash);
            using (HMACSHA256 hmac = new HMACSHA256(key))
            {
                byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(raw));
                StringBuilder sb = new StringBuilder(hash.Length * 2);
                for (int i = 0; i < hash.Length; i++) sb.Append(hash[i].ToString("x2"));
                return sb.ToString();
            }
        }

        private string ComputeLegacyIntegrityHash(LicenseRegistrationData d)
        {
            string raw = string.Format("vy_loc_v1|{0}|{1}|{2}|{3}|{4}|{5}",
                _deviceIdHash,
                NormalizeName(d.FullName),
                NormalizeEmail(d.Email),
                d.ServerToken ?? "",
                d.LastVerifiedUnix,
                d.OfflineValidUntilUnix);
            return ComputeSha256Hex(raw);
        }

        private bool ConsumeClientRateLimitSlot()
        {
            lock (_rateLock)
            {
                DateTime now = DateTime.UtcNow;
                while (_recentAttemptsUtc.Count > 0 && (now - _recentAttemptsUtc.Peek()).TotalSeconds > 60.0)
                    _recentAttemptsUtc.Dequeue();

                int limit = (Config != null && Config.MaxClientAttemptsPerMinute > 0) ? Config.MaxClientAttemptsPerMinute : 6;
                if (_recentAttemptsUtc.Count >= limit)
                    return false;

                _recentAttemptsUtc.Enqueue(now);
                return true;
            }
        }

        private LicenseVerificationResult SetLast(LicenseVerificationResult res)
        {
            LastResult = res;
            return res;
        }

        private static long GetUtcUnixSeconds()
        {
            return (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
        }

        private static string GenerateSecureNonceHex(int numBytes)
        {
            byte[] buf = new byte[numBytes];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(buf);
            }
            StringBuilder sb = new StringBuilder(numBytes * 2);
            for (int i = 0; i < buf.Length; i++)
                sb.Append(buf[i].ToString("x2"));
            return sb.ToString();
        }

        private static string ComputeSha256Hex(string input)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(input ?? ""));
                StringBuilder sb = new StringBuilder(hash.Length * 2);
                for (int i = 0; i < hash.Length; i++)
                    sb.Append(hash[i].ToString("x2"));
                return sb.ToString();
            }
        }

        private static string DecodeBase64UrlToUtf8(string b64Url)
        {
            string s = b64Url.Replace('-', '+').Replace('_', '/');
            int mod = s.Length % 4;
            if (mod == 2) s += "==";
            else if (mod == 3) s += "=";
            byte[] bytes = Convert.FromBase64String(s);
            return Encoding.UTF8.GetString(bytes);
        }
    }
}
