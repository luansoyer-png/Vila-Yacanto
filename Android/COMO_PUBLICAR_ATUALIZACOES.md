# Como Publicar Atualizações Silenciosas pelo Google Drive — Vila Yacanto (PC e Android)

O Vila Yacanto verifica automaticamente novas versões em segundo plano pelo **Google Drive** sem abrir navegador, sem pedir login Google ao jogador e sem exibir erros em modo offline.

---

## 1. Configurar o Manifesto no Google Drive (`Assets/Config/update_config.json`)

Hospede um arquivo JSON público (*"Qualquer pessoa com o link pode ver"*) no Google Drive e informe o link de compartilhamento ou apenas o ID do arquivo em `Assets/Config/update_config.json`:

```json
{
  "AndroidManifestUrl": "https://drive.google.com/file/d/SEU_ID_MANIFESTO_ANDROID/view?usp=drive_link",
  "PcManifestUrl": "https://drive.google.com/file/d/SEU_ID_MANIFESTO_PC/view?usp=drive_link",
  "GoogleDriveAndroidManifestFileId": "",
  "GoogleDrivePcManifestFileId": "",
  "TimeoutSeconds": 12
}
```

> O jogo converte automaticamente links `/file/d/<ID>/view` em downloads diretos do Google Drive (`drive.usercontent.google.com`) e resolve a página de confirmação de arquivos grandes silenciosamente.

---

## 2. Formato do Arquivo de Manifesto JSON no Google Drive

```json
{
  "AppName": "Vila Yacanto",
  "VersionCode": 30,
  "VersionName": "3.6.0",
  "DownloadUrl": "https://drive.google.com/file/d/SEU_ID_DO_ARQUIVO/view?usp=drive_link",
  "ApkUrl": "https://drive.google.com/file/d/1WbhtadQc2uoKCsZI3q-QrYwXgNsNMXbR/view?usp=drive_link",
  "FileSizeBytes": 70870000,
  "Sha256": "HASH_SHA256_EM_MAIUSCULAS",
  "ReleaseNotes": "Correções e novidades da versão.",
  "Mandatory": false,
  "RequiresLicenseRevalidation": false
}
```

### Regras de segurança garantidas pelo atualizador:
- **Versão igual ou inferior:** não faz nada e não oferece downgrade.
- **Versão superior:** exibe *"Uma nova atualização do Vila Yacanto está disponível! Deseja atualizar agora?"* com as opções **Atualizar agora** e **Atualizar depois**.
- **Atualizar depois:** fecha o aviso e não pergunta novamente durante a mesma sessão.
- **Integridade:** valida tamanho e hash **SHA-256** antes de instalar; downloads corrompidos ou incompletos são descartados mantendo a versão anterior funcionando.
- **Backup automático:** todos os saves (`savegame.json`, `save_admin.json`, `settings.json`) são copiados para `Assets/Data/Backup_PreUpdate/` antes da instalação.
- **Modo offline:** nunca exibe erro de conexão e nunca bloqueia a abertura do jogo.

---

## 3. Regras Obrigatórias para Preservar Salvamentos no Android
1. Mantenha sempre o pacote `com.vilayacanto.game`.
2. Assine sempre com `Android/vilayacanto.keystore` (alias `vilayacanto`).
3. Incremente `ApplicationVersion` / `android:versionCode` e `ApplicationDisplayVersion` / `android:versionName` antes de compilar.
