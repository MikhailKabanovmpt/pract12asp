import { useEffect, useState } from 'react';
import { ApiError, login, register } from '../api.js';

export default function AuthForm({ onLoggedIn }) {
  const [mode, setMode] = useState('login'); // 'login' | 'register'
  const [loginName, setLoginName] = useState('');
  const [password, setPassword] = useState('');
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState(null); // { text, kind }
  const [lockedFor, setLockedFor] = useState(0); // секунды до конца блокировки после 429

  // обратный отсчёт после ответа 429
  useEffect(() => {
    if (lockedFor <= 0) return undefined;
    const timer = setTimeout(() => setLockedFor((s) => s - 1), 1000);
    return () => clearTimeout(timer);
  }, [lockedFor]);

  async function handleSubmit(event) {
    event.preventDefault();
    setBusy(true);
    setError(null);
    try {
      if (mode === 'register') {
        await register(loginName, password);
      }
      const { data } = await login(loginName, password);
      onLoggedIn(data.accessToken);
    } catch (e) {
      if (!(e instanceof ApiError)) throw e;
      if (e.status === 429) setLockedFor(e.retryAfter || 60);
      setError({ text: e.message, kind: e.kind, status: e.status });
    } finally {
      setBusy(false);
    }
  }

  return (
    <section className="card auth">
      <h2>{mode === 'login' ? 'Вход' : 'Регистрация'}</h2>

      <form onSubmit={handleSubmit}>
        <label>
          Логин
          <input value={loginName} onChange={(e) => setLoginName(e.target.value)} autoComplete="username" required />
        </label>
        <label>
          Пароль
          <input
            type="password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            autoComplete={mode === 'login' ? 'current-password' : 'new-password'}
            required
          />
        </label>

        <button type="submit" disabled={busy || lockedFor > 0}>
          {lockedFor > 0
            ? `Повторите через ${lockedFor} с`
            : busy
              ? 'Подождите…'
              : mode === 'login'
                ? 'Войти'
                : 'Зарегистрироваться и войти'}
        </button>
      </form>

      {error && (
        <div className={`alert ${error.kind === 'network' ? 'cors' : 'error'}`}>
          {error.kind === 'network' && <strong>CORS / сеть. </strong>}
          {error.status ? <strong>{error.status}. </strong> : null}
          {error.text}
        </div>
      )}

      <p className="switch">
        {mode === 'login' ? 'Нет аккаунта?' : 'Уже есть аккаунт?'}{' '}
        <button type="button" className="link" onClick={() => { setMode(mode === 'login' ? 'register' : 'login'); setError(null); }}>
          {mode === 'login' ? 'Зарегистрироваться' : 'Войти'}
        </button>
      </p>
      <p className="hint">Администратор из seed: <code>admin</code> / <code>Admin123!</code>. Лимит входа: 5 попыток в минуту.</p>
    </section>
  );
}
