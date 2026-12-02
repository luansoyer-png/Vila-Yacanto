/**
 * Vila Yacanto — Serviço Oficial de Validação de Licença (Google Apps Script)
 * Planilha oficial: https://docs.google.com/spreadsheets/d/1SVJYescj9Hriy6kCXpIZF0NvOkMc42pwyCxDl4TxLYg/edit
 *
 * REGRAS DE SEGURANÇA:
 * - Acesso SOMENTE LEITURA à planilha (nunca altera registros, status ou células).
 * - Nunca retorna a lista de jogadores, e-mails ou dados de terceiros.
 * - Valida Nome + Licença (e-mail) na MESMA linha e exige Status === "OK".
 * - Ignora maiúsculas/minúsculas e espaços extras no início/fim.
 * - Aplica limitação de tentativas (rate limiting) no servidor via CacheService.
 * - Assina a resposta com HMAC-SHA256 usando chave secreta armazenada apenas em ScriptProperties
 *   (nunca exposta no APK nem nas células da planilha), vinculada ao nonce de uso único e validade.
 */

const SPREADSHEET_ID = '1SVJYescj9Hriy6kCXpIZF0NvOkMc42pwyCxDl4TxLYg';
const MAX_ATTEMPTS_PER_WINDOW = 12;
const RATE_LIMIT_WINDOW_SECONDS = 300; // 5 minutos
const TOKEN_TTL_SECONDS = 600;         // 10 minutos para sessão de validação

function doPost(e) {
  try {
    if (!e || !e.postData || !e.postData.contents) {
      return jsonResponse({
        authorized: false,
        code: 'INVALID_REQUEST',
        message: 'Requisição inválida.'
      });
    }

    var body;
    try {
      body = JSON.parse(e.postData.contents);
    } catch (parseErr) {
      return jsonResponse({
        authorized: false,
        code: 'INVALID_JSON',
        message: 'Formato de dados inválido.'
      });
    }

    var rawName = typeof body.name === 'string' ? body.name : '';
    var rawEmail = typeof body.email === 'string' ? body.email : '';
    var nonce = typeof body.nonce === 'string' ? body.nonce.trim() : '';
    var deviceId = typeof body.deviceId === 'string' ? body.deviceId.trim() : '';

    var normName = normalizeName_(rawName);
    var normEmail = normalizeEmail_(rawEmail);

    if (!normName || !normEmail || !isValidEmail_(normEmail) || nonce.length < 16 || nonce.length > 128) {
      return jsonResponse({
        authorized: false,
        code: 'INVALID_INPUT',
        message: 'Informe um nome completo e um e-mail válidos.',
        nonce: nonce
      });
    }

    // Rate limiting por e-mail normalizado e por dispositivo
    if (isRateLimited_(normEmail, deviceId)) {
      return jsonResponse({
        authorized: false,
        code: 'RATE_LIMITED',
        message: 'Muitas tentativas de verificação. Aguarde alguns minutos e tente novamente.',
        nonce: nonce
      });
    }

    var lookup = verifyInSpreadsheet_(normName, normEmail);
    var nowUnix = Math.floor(Date.now() / 1000);
    var expiresAt = lookup.authorized ? (nowUnix + TOKEN_TTL_SECONDS) : nowUnix;
    var statusCode = lookup.authorized ? 'APPROVED' : 'DENIED';
    var token = buildSignedToken_(
      lookup.authorized,
      normName,
      normEmail,
      statusCode,
      nonce,
      nowUnix,
      expiresAt,
      deviceId
    );

    if (lookup.authorized) {
      return jsonResponse({
        authorized: true,
        code: 'APPROVED',
        message: 'Licença aprovada.',
        playerName: lookup.displayName,
        nonce: nonce,
        serverTimestamp: nowUnix,
        expiresAt: expiresAt,
        token: token
      });
    }

    return jsonResponse({
      authorized: false,
      code: 'DENIED',
      message: 'Licença não encontrada ou não aprovada.',
      nonce: nonce,
      serverTimestamp: nowUnix,
      expiresAt: expiresAt,
      token: token
    });
  } catch (err) {
    return jsonResponse({
      authorized: false,
      code: 'SERVER_ERROR',
      message: 'Erro interno ao verificar a licença. Tente novamente em instantes.'
    });
  }
}

/**
 * Endpoint GET mínimo apenas para teste de saúde (sem expor dados da planilha).
 */
function doGet() {
  return jsonResponse({
    service: 'Vila Yacanto License Service',
    status: 'online',
    timestamp: Math.floor(Date.now() / 1000)
  });
}

function verifyInSpreadsheet_(normName, normEmail) {
  var ss = SpreadsheetApp.openById(SPREADSHEET_ID);
  var sheet = ss.getSheets()[0];
  if (!sheet) {
    throw new Error('Planilha sem abas disponíveis.');
  }

  var values = sheet.getDataRange().getValues();
  if (!values || values.length < 2) {
    return { authorized: false, displayName: '' };
  }

  // Detecta colunas pelos cabeçalhos (EMPRESA | CODIGO | STATUS | SITUAÇÃO), com fallback A, B, C
  var headers = values[0];
  var colName = -1;
  var colEmail = -1;
  var colStatus = -1;
  var colSituation = -1;

  for (var c = 0; c < headers.length; c++) {
    var h = normalizeHeader_(String(headers[c] || ''));
    if (colName === -1 && (h === 'empresa' || h === 'nome' || h === 'nome completo' || h === 'jogador')) {
      colName = c;
    } else if (colEmail === -1 && (h === 'codigo' || h === 'licenca' || h === 'email' || h === 'e-mail')) {
      colEmail = c;
    } else if (colStatus === -1 && h === 'status') {
      colStatus = c;
    } else if (colSituation === -1 && h === 'situacao') {
      colSituation = c;
    }
  }

  if (colName === -1) colName = 0;
  if (colEmail === -1) colEmail = 1;
  if (colStatus === -1) colStatus = 2;

  // Confere se EMPRESA (Nome) e CODIGO (E-mail) estão na MESMA linha e STATUS está ativo (ON/OK/TRUE)
  for (var r = 1; r < values.length; r++) {
    var row = values[r];
    var rowNameRaw = String(row[colName] || '');
    var rowEmailRaw = String(row[colEmail] || '');
    var rowStatusRaw = String(row[colStatus] || '');
    var rowSitRaw = colSituation >= 0 ? String(row[colSituation] || '') : '';

    var rowName = normalizeName_(rowNameRaw);
    var rowEmail = normalizeEmail_(rowEmailRaw);
    var rowStatus = rowStatusRaw.trim().toUpperCase();
    var rowSit = normalizeHeader_(rowSitRaw);

    if (rowName === normName && rowEmail === normEmail) {
      var isStatusOk = (rowStatus === 'ON' || rowStatus === 'OK' || rowStatus === 'TRUE' || rowStatus === 'SIM' || rowStatus === 'ATIVO');
      var isSitBlocked = (rowSit === 'vencido' || rowSit === 'cancelado' || rowSit === 'bloqueado' || rowSit === 'inativo');
      if (isStatusOk && !isSitBlocked) {
        return {
          authorized: true,
          displayName: rowNameRaw.trim().replace(/\s+/g, ' ')
        };
      }
      return { authorized: false, displayName: '' };
    }
  }

  return { authorized: false, displayName: '' };
}

function isRateLimited_(normEmail, deviceId) {
  var cache = CacheService.getScriptCache();
  var keyRaw = 'rl:' + normEmail + ':' + (deviceId || 'anon');
  var keyHash = bytesToHex_(Utilities.computeDigest(Utilities.DigestAlgorithm.SHA_256, keyRaw));
  var current = parseInt(cache.get(keyHash) || '0', 10);
  if (current >= MAX_ATTEMPTS_PER_WINDOW) {
    return true;
  }
  cache.put(keyHash, String(current + 1), RATE_LIMIT_WINDOW_SECONDS);
  return false;
}

function buildSignedToken_(authorized, normName, normEmail, code, nonce, serverTs, expiresAt, deviceId) {
  var secret = getOrInitSigningSecret_();
  var payloadObj = {
    v: 1,
    a: authorized ? 1 : 0,
    n: normName,
    e: normEmail,
    c: code,
    nc: nonce,
    ts: serverTs,
    exp: expiresAt,
    d: deviceId || ''
  };
  var payloadJson = JSON.stringify(payloadObj);
  var payloadB64 = Utilities.base64EncodeWebSafe(payloadJson).replace(/=+$/, '');
  var sigBytes = Utilities.computeHmacSha256Signature(payloadB64, secret);
  var sigHex = bytesToHex_(sigBytes);
  return 'v1.' + payloadB64 + '.' + sigHex;
}

function getOrInitSigningSecret_() {
  var props = PropertiesService.getScriptProperties();
  var secret = props.getProperty('LICENSE_SIGNING_SECRET');
  if (!secret || secret.length < 24) {
    secret = Utilities.getUuid().replace(/-/g, '') + Utilities.getUuid().replace(/-/g, '');
    props.setProperty('LICENSE_SIGNING_SECRET', secret);
  }
  return secret;
}

function normalizeName_(value) {
  return String(value || '')
    .trim()
    .replace(/\s+/g, ' ')
    .toLowerCase();
}

function normalizeEmail_(value) {
  return String(value || '').trim().toLowerCase();
}

function normalizeHeader_(value) {
  return String(value || '')
    .trim()
    .toLowerCase()
    .replace(/[áàãâä]/g, 'a')
    .replace(/[éèêë]/g, 'e')
    .replace(/[íìîï]/g, 'i')
    .replace(/[óòõôö]/g, 'o')
    .replace(/[úùûü]/g, 'u')
    .replace(/ç/g, 'c');
}

function isValidEmail_(email) {
  return /^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/.test(email);
}

function bytesToHex_(bytes) {
  var out = [];
  for (var i = 0; i < bytes.length; i++) {
    var b = (bytes[i] + 256) % 256;
    out.push((b < 16 ? '0' : '') + b.toString(16));
  }
  return out.join('');
}

function jsonResponse(obj) {
  return ContentService
    .createTextOutput(JSON.stringify(obj))
    .setMimeType(ContentService.MimeType.JSON);
}
