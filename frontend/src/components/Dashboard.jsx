import { useState } from 'react';
import { ApiError, apiRequest } from '../api.js';

export default function Dashboard({ session, onLogout }) {
  const { claims, token } = session;
  const userId = Number(claims.sub);
  const isAdmin = claims.role === 'Admin';

  const [otherId, setOtherId] = useState(userId === 1 ? 2 : 1);
  const [newLogin, setNewLogin] = useState('');
  const [result, setResult] = useState(null); // { title, status, ok, text }
  const [busy, setBusy] = useState(false);

  async function run(title, path, options) {
    setBusy(true);
    try {
      const { status, data } = await apiRequest(path, options);
      setResult({ title, status, ok: true, text: data === null ? '(пустой ответ)' : JSON.stringify(data, null, 2) });
    } catch (e) {
      if (!(e instanceof ApiError)) throw e;
      if (e.status === 401 && options?.auth !== false && options?.token === undefined) {
        // токен отклонён сервером — сессия недействительна
        setResult({ title, status: 401, ok: false, text: e.message });
        onLogout('Сервер отклонил токен (401) — войдите снова.');
        return;
      }
      setResult({ title, status: e.status, ok: false, kind: e.kind, text: e.message });
    } finally {
      setBusy(false);
    }
  }

  // Попытка повысить себя: берём свой текущий roleId и просим другой. Для User сервер вернёт 403
  // ещё до проверки существования роли, поэтому конкретное значение неважно.
  async function tryEscalate() {
    let roleId;
    try {
      roleId = (await apiRequest('/api/auth/me')).data.roleId;
    } catch (e) {
      if (!(e instanceof ApiError)) throw e;
      setResult({ title: 'GET /api/auth/me', status: e.status, ok: false, kind: e.kind, text: e.message });
      return;
    }
    await run(
      `PATCH /api/users/${userId} {roleId: ${roleId + 1}}`,
      `/api/users/${userId}`,
      { method: 'PATCH', body: { roleId: roleId + 1 } }
    );
  }

  return (
    <>
      <section className="card">
        <div className="row between">
          <h2>Сессия</h2>
          <button className="secondary" onClick={() => onLogout()}>Выйти</button>
        </div>
        <dl className="claims">
          <dt>sub (Id)</dt><dd>{claims.sub}</dd>
          <dt>unique_name</dt><dd>{claims.unique_name}</dd>
          <dt>role</dt><dd><span className={`badge ${isAdmin ? 'admin' : 'user'}`}>{claims.role}</span></dd>
          <dt>exp</dt><dd>{new Date(claims.exp * 1000).toLocaleString()}</dd>
          <dt>токен</dt><dd className="token">{token.slice(0, 40)}…</dd>
        </dl>
      </section>

      <section className="card">
        <h2>Запросы к API</h2>
        <p className="hint">Каждая кнопка показывает свой сценарий; ожидаемый статус зависит от роли.</p>

        <div className="grid">
          <div className="scenario">
            <h3>Публичный (API 1.0)</h3>
            <p>Без токена: <code>GET /api/products?api-version=1.0</code> → 200, плоские товары.</p>
            <button disabled={busy} onClick={() => run('GET /api/products?api-version=1.0', '/api/products?api-version=1.0', { auth: false })}>Отправить</button>
          </div>

          <div className="scenario">
            <h3>Публичный (API 2.0)</h3>
            <p><code>GET /api/products?api-version=2.0</code> → 200, вложенные product / pricing / availability.</p>
            <button disabled={busy} onClick={() => run('GET /api/products?api-version=2.0', '/api/products?api-version=2.0', { auth: false })}>Отправить</button>
          </div>

          <div className="scenario">
            <h3>Без api-version</h3>
            <p><code>GET /api/products</code> → 400 (версия по умолчанию не подставляется).</p>
            <button disabled={busy} onClick={() => run('GET /api/products (без api-version)', '/api/products', { auth: false })}>Отправить</button>
          </div>

          <div className="scenario">
            <h3>Неподдерживаемая версия</h3>
            <p><code>GET /api/products?api-version=3.0</code> → 400.</p>
            <button disabled={busy} onClick={() => run('GET /api/products?api-version=3.0', '/api/products?api-version=3.0', { auth: false })}>Отправить</button>
          </div>

          <div className="scenario">
            <h3>Защищённый</h3>
            <p><code>GET /api/auth/me</code> с токеном → 200.</p>
            <button disabled={busy} onClick={() => run('GET /api/auth/me', '/api/auth/me')}>Отправить</button>
          </div>

          <div className="scenario">
            <h3>Без токена</h3>
            <p>Тот же <code>/api/auth/me</code>, но без заголовка → 401.</p>
            <button disabled={busy} onClick={() => run('GET /api/auth/me (без токена)', '/api/auth/me', { auth: false })}>Отправить</button>
          </div>

          <div className="scenario">
            <h3>Битый токен</h3>
            <p>Подпись не сходится → 401.</p>
            <button disabled={busy} onClick={() => run('GET /api/auth/me (битый токен)', '/api/auth/me', { token: `${token.slice(0, -4)}AAAA` })}>Отправить</button>
          </div>

          <div className="scenario">
            <h3>Только Admin (роль)</h3>
            <p><code>GET /api/users</code> → 200 для Admin, 403 для User.</p>
            <button disabled={busy} onClick={() => run('GET /api/users', '/api/users')}>Отправить</button>
          </div>

          <div className="scenario">
            <h3>Свой профиль (владелец)</h3>
            <p><code>GET /api/users/{userId}</code> → 200.</p>
            <button disabled={busy} onClick={() => run(`GET /api/users/${userId}`, `/api/users/${userId}`)}>Отправить</button>
          </div>

          <div className="scenario">
            <h3>Чужой профиль</h3>
            <p>Id: <input className="num" type="number" min="1" value={otherId} onChange={(e) => setOtherId(Number(e.target.value))} /></p>
            <p>User → 403 (не владелец), Admin → 200 / 404.</p>
            <button disabled={busy} onClick={() => run(`GET /api/users/${otherId}`, `/api/users/${otherId}`)}>Отправить</button>
          </div>

          <div className="scenario">
            <h3>Сменить свой логин</h3>
            <p><input value={newLogin} onChange={(e) => setNewLogin(e.target.value)} placeholder="новый логин" /></p>
            <p><code>PATCH /api/users/{userId}</code> → 204.</p>
            <button disabled={busy || !newLogin} onClick={() => run(`PATCH /api/users/${userId}`, `/api/users/${userId}`, { method: 'PATCH', body: { login: newLogin } })}>Отправить</button>
          </div>

          <div className="scenario">
            <h3>Сменить себе роль</h3>
            <p><code>PATCH</code> с чужим <code>roleId</code> от User → 403. Кнопка только для User.</p>
            <button disabled={busy || isAdmin} onClick={tryEscalate}>Отправить</button>
          </div>
        </div>
      </section>

      {result && (
        <section className={`card result ${result.ok ? 'ok' : 'fail'}`}>
          <h2>
            {result.title}{' '}
            <span className={`status s${Math.floor((result.status || 0) / 100)}`}>{result.status || 'нет ответа'}</span>
          </h2>
          {result.kind === 'network' && <p><strong>CORS / сеть:</strong></p>}
          <pre>{result.text}</pre>
        </section>
      )}
    </>
  );
}
