# Configuração da Planilha Oficial e Implantação do Google Apps Script — Vila Yacanto

Este guia explica passo a passo como configurar a planilha oficial de licenças e publicar o serviço de validação HTTPS utilizado pelo APK Android de **Vila Yacanto**.

---

## 1. Estrutura da Planilha Oficial

Planilha oficial:
`https://docs.google.com/spreadsheets/d/1SVJYescj9Hriy6kCXpIZF0NvOkMc42pwyCxDl4TxLYg/edit?usp=drive_link`

Na **primeira aba** da planilha, mantenha a linha 1 com os cabeçalhos:

| Nome | Licença | Status |
| :--- | :--- | :--- |
| João da Silva | joao@exemplo.com | OK |
| Maria Oliveira | maria@exemplo.com | Pendente |
| Carlos Souza | carlos@exemplo.com | Cancelado |

### Regras de validação aplicadas no servidor
- **Nome** e **Licença** (e-mail) precisam estar na **mesma linha**.
- **Status** precisa ser exatamente `OK` (maiúsculas/minúsculas e espaços extras nas pontas são normalizados automaticamente).
- Qualquer outro valor (`Pendente`, `Cancelado`, vazio, etc.) **bloqueia o acesso**.
- A planilha permanece **privada** — não é necessário compartilhá-la publicamente! O Apps Script acessa a planilha no servidor com a sua conta e retorna ao APK **somente** se aquele usuário está autorizado ou não.

---

## 2. Configurar e Vincular o Google Apps Script

1. Abra a planilha oficial no navegador (logado com a conta Google proprietária da planilha).
2. No menu superior, clique em **Extensões → Apps Script**.
3. Apague o conteúdo padrão do arquivo `Código.gs`.
4. Copie todo o conteúdo do arquivo [`LicenseService.gs`](./LicenseService.gs) e cole no editor do Apps Script.
5. Clique em **Salvar projeto** (`Ctrl+S`) e dê um nome como `Vila Yacanto License Service`.

### (Opcional) Definir chave secreta personalizada de assinatura
- Na primeira execução, o script gera automaticamente uma chave aleatória forte em `Propriedades do script` (`LICENSE_SIGNING_SECRET`).
- Caso deseje definir manualmente: vá em **Configurações do projeto (engrenagem) → Propriedades do script → Adicionar propriedade de script**:
  - Propriedade: `LICENSE_SIGNING_SECRET`
  - Valor: uma string secreta longa (mínimo 32 caracteres).
- **Nunca** coloque essa chave no APK nem nas células da planilha.

---

## 3. Implantar o Serviço como Web App (HTTPS)

1. No canto superior direito do editor do Apps Script, clique em **Implantar → Nova implantação**.
2. Em **Selecionar tipo**, clique na engrenagem e escolha **App da Web**.
3. Configure os campos exatamente assim:
   - **Descrição:** `Vila Yacanto License Service v1`
   - **Executar como:** **Eu** *(sua conta Google, que tem acesso à planilha)*
   - **Quem pode acessar:** **Qualquer pessoa** *(necessário para o APK consultar via HTTPS sem exigir login do Google do jogador; a planilha continua privada)*
4. Clique em **Implantar**.
5. Na primeira implantação, clique em **Autorizar acesso**, escolha sua conta Google e conceda permissão somente ao seu próprio script para ler a planilha.
6. Ao concluir, copie a **URL do App da Web** gerada (ela terá o formato `https://script.google.com/macros/s/SEU_ID_REAL/exec`).

---

## 4. Configurar a URL Real no Projeto Vila Yacanto

Abra o arquivo [`Assets/Config/license_config.json`](../../Assets/Config/license_config.json) e preencha os campos reais:

```json
{
  "ValidationEndpointUrl": "https://script.google.com/macros/s/COLE_SUA_URL_REAL_AQUI/exec",
  "PurchaseUrl": "https://SEU_LINK_OFICIAL_DE_COMPRA_AQUI",
  "SpreadsheetId": "1SVJYescj9Hriy6kCXpIZF0NvOkMc42pwyCxDl4TxLYg",
  "RequestTimeoutSeconds": 15,
  "MaxClientAttemptsPerMinute": 6,
  "OfflineGraceMinutes": 0
}
```

- `ValidationEndpointUrl`: cole a URL HTTPS real gerada no passo 3.
- `PurchaseUrl`: cole o link oficial de compra da licença (quando o jogador clicar em **Comprar licença**, o APK abrirá esse endereço no navegador).
- `OfflineGraceMinutes`: mantenha `0` para exigir validação online em toda abertura (comportamento padrão exigido). Se algum dia quiser permitir tolerância offline limitada baseada em token assinado anterior, defina um valor em minutos (ex.: `60`).

Depois de atualizar `Assets/Config/license_config.json`, recompile o APK Android para embutir a configuração.

---

## 5. Teste Rápido do Endpoint Publicado (PowerShell)

Após implantar, teste a URL real antes de distribuir o APK:

```powershell
$url = "https://script.google.com/macros/s/COLE_SUA_URL_REAL_AQUI/exec"
$body = @{
  name = "João da Silva"
  email = "joao@exemplo.com"
  nonce = "0123456789abcdef0123456789abcdef"
  deviceId = "teste-local"
} | ConvertTo-Json
Invoke-RestMethod -Uri $url -Method Post -Body $body -ContentType "text/plain; charset=utf-8"
```

Resposta esperada para registro com Status `OK`:
```json
{
  "authorized": true,
  "code": "APPROVED",
  "message": "Licença aprovada.",
  "playerName": "João da Silva",
  "nonce": "0123456789abcdef0123456789abcdef",
  "serverTimestamp": 1763910000,
  "expiresAt": 1763910600,
  "token": "v1...."
}
```
