// Тонкая обёртка над fetch: токен в заголовке, разбор ошибок 400/401/403/404/409/429
// и журнал запросов для наглядности (CORS-отказ отличается от HTTP-ошибок).

export const API_URL = (import.meta.env.VITE_API_URL || 'http://localhost:5080').replace(/\/$/, '');

const TOKEN_KEY = 'onlinestore.jwt';

export const tokenStore = {
  get: () => localStorage.getItem(TOKEN_KEY),
  set: (token) => localStorage.setItem(TOKEN_KEY, token),
  clear: () => localStorage.removeItem(TOKEN_KEY),
};

// ---------- журнал запросов ----------
const logListeners = new Set();
let logCounter = 0;

export function subscribeToLog(listener) {
  logListeners.add(listener);
  return () => logListeners.delete(listener);
}

function writeLog(entry) {
  logCounter += 1;
  const record = { id: logCounter, time: new Date().toLocaleTimeString(), ...entry };
  logListeners.forEach((listener) => listener(record));
}

// ---------- ошибки ----------
export class ApiError extends Error {
  constructor({ kind, status = 0, message, body = null, retryAfter = null }) {
    super(message);
    this.kind = kind; // 'network' (CORS / сервер недоступен) | 'http'
    this.status = status;
    this.body = body;
    this.retryAfter = retryAfter;
  }
}

const STATUS_HINTS = {
  400: 'Некорректный запрос (ошибка валидации).',
  401: 'Не авторизован: токена нет, он недействителен или истёк.',
  403: 'Доступ запрещён: токен верный, но роли или принадлежности ресурса недостаточно.',
  404: 'Не найдено.',
  409: 'Конфликт данных.',
  429: 'Слишком много запросов (сработал rate limiting).',
};

function errorText(body, status) {
  if (typeof body === 'string' && body) return body;
  if (body && typeof body === 'object') {
    if (body.error) return body.error;
    if (body.errors) return Object.values(body.errors).flat().join(' ');
    if (body.title) return body.title;
  }
  return STATUS_HINTS[status] || `Ошибка ${status}`;
}

async function readBody(response) {
  const text = await response.text();
  if (!text) return null;
  try {
    return JSON.parse(text);
  } catch {
    return text;
  }
}

/**
 * @param {string} path  например '/api/auth/me'
 * @param {{method?: string, body?: any, auth?: boolean, token?: string}} options
 *   auth=false — не отправлять токен; token — подменить токен (для демонстрации «битого» токена)
 */
export async function apiRequest(path, { method = 'GET', body, auth = true, token } = {}) {
  const headers = {};
  if (body !== undefined) headers['Content-Type'] = 'application/json';

  const bearer = token ?? (auth ? tokenStore.get() : null);
  if (bearer) headers.Authorization = `Bearer ${bearer}`;

  const started = performance.now();
  let response;
  try {
    response = await fetch(API_URL + path, {
      method,
      headers,
      body: body !== undefined ? JSON.stringify(body) : undefined,
    });
  } catch {
    // fetch отклоняется без статуса, когда браузер заблокировал запрос по CORS
    // или сервер недоступен — отличить их из JS нельзя, детали только в консоли браузера.
    writeLog({ method, path, status: 0, ok: false, ms: Math.round(performance.now() - started), note: 'сеть / CORS' });
    throw new ApiError({
      kind: 'network',
      message:
        `Запрос к ${API_URL} не получил ответа. Либо браузер заблокировал его из-за CORS ` +
        `(origin ${window.location.origin} не разрешён сервером), либо API не запущен. ` +
        'Подробности — в консоли браузера (Console / Network).',
    });
  }

  const data = await readBody(response);
  const ms = Math.round(performance.now() - started);
  const retryAfter = response.headers.get('Retry-After');

  writeLog({ method, path, status: response.status, ok: response.ok, ms, note: response.ok ? '' : STATUS_HINTS[response.status] || '' });

  if (!response.ok) {
    throw new ApiError({
      kind: 'http',
      status: response.status,
      body: data,
      message: errorText(data, response.status),
      retryAfter: retryAfter ? Number(retryAfter) : null,
    });
  }

  return { status: response.status, data };
}

// ---------- JWT (только для отображения; проверяет подпись сервер) ----------
export function decodeJwt(token) {
  try {
    const payload = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/');
    const bytes = Uint8Array.from(atob(payload), (c) => c.charCodeAt(0));
    return JSON.parse(new TextDecoder().decode(bytes));
  } catch {
    return null;
  }
}

export const login = (loginName, password) =>
  apiRequest('/api/auth/login', { method: 'POST', body: { login: loginName, password }, auth: false });

export const register = (loginName, password) =>
  apiRequest('/api/auth/register', { method: 'POST', body: { login: loginName, password }, auth: false });
