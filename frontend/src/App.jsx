import { useCallback, useEffect, useState } from 'react';
import { decodeJwt, tokenStore } from './api.js';
import AuthForm from './components/AuthForm.jsx';
import Dashboard from './components/Dashboard.jsx';
import RequestLog from './components/RequestLog.jsx';
import { API_URL } from './api.js';

function readSession() {
  const token = tokenStore.get();
  if (!token) return null;
  const claims = decodeJwt(token);
  if (!claims || (claims.exp && claims.exp * 1000 <= Date.now())) {
    tokenStore.clear();
    return null;
  }
  return { token, claims };
}

export default function App() {
  const [session, setSession] = useState(readSession);
  const [notice, setNotice] = useState('');

  const handleLoggedIn = useCallback((token) => {
    tokenStore.set(token);
    setNotice('');
    setSession(readSession());
  }, []);

  const handleLogout = useCallback((reason = '') => {
    tokenStore.clear();
    setSession(null);
    setNotice(reason);
  }, []);

  // автоматический выход, когда токен истёк
  useEffect(() => {
    if (!session?.claims?.exp) return undefined;
    const left = session.claims.exp * 1000 - Date.now();
    const timer = setTimeout(() => handleLogout('Срок действия токена истёк — войдите снова.'), Math.max(left, 0));
    return () => clearTimeout(timer);
  }, [session, handleLogout]);

  return (
    <div className="page">
      <header className="header">
        <h1>OnlineStore · клиент</h1>
        <div className="origins">
          <span>origin фронтенда: <code>{window.location.origin}</code></span>
          <span>API: <code>{API_URL}</code></span>
        </div>
      </header>

      {notice && <div className="alert warn">{notice}</div>}

      {session ? (
        <Dashboard session={session} onLogout={handleLogout} />
      ) : (
        <AuthForm onLoggedIn={handleLoggedIn} />
      )}

      <RequestLog />
    </div>
  );
}
