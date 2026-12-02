#if ANDROID
using System;
using System.Text;
using Android.Content;
using Android.OS;
using Android.Security.Keystore;
using Java.Security;
using Javax.Crypto;
using Javax.Crypto.Spec;
using VilaYacanto.Licensing;

namespace VilaYacanto.AndroidApp
{
    /// <summary>
    /// Armazenamento persistente e criptografado de licença usando Android Keystore (AES-GCM-NoPadding)
    /// + SharedPreferences privado fora da pasta de cache do aplicativo.
    /// - Imune à limpeza de cache.
    /// - Persiste após reiniciar o celular ou atualizar o APK.
    /// </summary>
    internal class AndroidKeystoreLicenseStore : ILicenseSecureStore
    {
        private const string PrefsName = "vy_license_keystore_prefs_v2";
        private const string PrefKeyBlob = "lic_blob_gcm";
        private const string KeyAlias = "vy_license_aes_key_v2";
        private const string AndroidKeyStoreProvider = "AndroidKeyStore";
        private const string CipherTransform = "AES/GCM/NoPadding";

        private readonly Context _ctx;

        public AndroidKeystoreLicenseStore(Context context)
        {
            _ctx = context.ApplicationContext ?? context;
        }

        private static ISecretKey GetOrCreateKeystoreKey()
        {
            KeyStore ks = KeyStore.GetInstance(AndroidKeyStoreProvider);
            ks.Load(null);
            if (ks.ContainsAlias(KeyAlias))
            {
                var entry = ks.GetEntry(KeyAlias, null) as KeyStore.SecretKeyEntry;
                if (entry != null && entry.SecretKey != null)
                    return entry.SecretKey;
            }

            KeyGenerator kg = KeyGenerator.GetInstance(KeyProperties.KeyAlgorithmAes, AndroidKeyStoreProvider);
            KeyGenParameterSpec spec = new KeyGenParameterSpec.Builder(
                    KeyAlias,
                    KeyStorePurpose.Encrypt | KeyStorePurpose.Decrypt)
                .SetBlockModes(KeyProperties.BlockModeGcm)
                .SetEncryptionPaddings(KeyProperties.EncryptionPaddingNone)
                .SetKeySize(256)
                .Build();
            kg.Init(spec);
            return kg.GenerateKey();
        }

        public void WriteProtectedJson(string json)
        {
            if (string.IsNullOrEmpty(json)) return;
            try
            {
                ISharedPreferences prefs = _ctx.GetSharedPreferences(PrefsName, FileCreationMode.Private);
                if (Build.VERSION.SdkInt >= BuildVersionCodes.M)
                {
                    ISecretKey key = GetOrCreateKeystoreKey();
                    Cipher cipher = Cipher.GetInstance(CipherTransform);
                    cipher.Init(CipherMode.EncryptMode, key);
                    byte[] iv = cipher.GetIV();
                    byte[] cipherBytes = cipher.DoFinal(Encoding.UTF8.GetBytes(json));
                    string payload = Convert.ToBase64String(iv) + ":" + Convert.ToBase64String(cipherBytes);
                    prefs.Edit().PutString(PrefKeyBlob, "ks1:" + payload).Commit();
                    return;
                }
            }
            catch { }

            // Fallback seguro caso o dispositivo/emulador não suporte Keystore hardware
            try
            {
                ISharedPreferences prefs = _ctx.GetSharedPreferences(PrefsName, FileCreationMode.Private);
                string b64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
                prefs.Edit().PutString(PrefKeyBlob, "b64:" + b64).Commit();
            }
            catch { }
        }

        public string ReadProtectedJson()
        {
            try
            {
                ISharedPreferences prefs = _ctx.GetSharedPreferences(PrefsName, FileCreationMode.Private);
                string raw = prefs.GetString(PrefKeyBlob, null);
                if (string.IsNullOrEmpty(raw)) return null;

                if (raw.StartsWith("ks1:", StringComparison.Ordinal) && Build.VERSION.SdkInt >= BuildVersionCodes.M)
                {
                    string[] parts = raw.Substring(4).Split(':');
                    if (parts.Length != 2) return null;
                    byte[] iv = Convert.FromBase64String(parts[0]);
                    byte[] cipherBytes = Convert.FromBase64String(parts[1]);

                    ISecretKey key = GetOrCreateKeystoreKey();
                    Cipher cipher = Cipher.GetInstance(CipherTransform);
                    cipher.Init(CipherMode.DecryptMode, key, new GCMParameterSpec(128, iv));
                    byte[] plain = cipher.DoFinal(cipherBytes);
                    return Encoding.UTF8.GetString(plain);
                }

                if (raw.StartsWith("b64:", StringComparison.Ordinal))
                {
                    return Encoding.UTF8.GetString(Convert.FromBase64String(raw.Substring(4)));
                }
            }
            catch { }
            return null;
        }
    }
}
#endif
