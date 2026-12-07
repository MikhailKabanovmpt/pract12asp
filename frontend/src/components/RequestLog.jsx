import { useEffect, useState } from 'react';
import { subscribeToLog } from '../api.js';

export default function RequestLog() {
  const [entries, setEntries] = useState([]);

  useEffect(
    () => subscribeToLog((entry) => setEntries((prev) => [entry, ...prev].slice(0, 30))),
    []
  );

  return (
    <section className="card">
      <div className="row between">
        <h2>Журнал запросов</h2>
        <button className="secondary" onClick={() => setEntries([])} disabled={entries.length === 0}>Очистить</button>
      </div>

      {entries.length === 0 ? (
        <p className="hint">Пока пусто.</p>
      ) : (
        <table>
          <thead>
            <tr><th>Время</th><th>Запрос</th><th>Статус</th><th>мс</th><th>Пояснение</th></tr>
          </thead>
          <tbody>
            {entries.map((e) => (
              <tr key={e.id}>
                <td>{e.time}</td>
                <td><code>{e.method} {e.path}</code></td>
                <td><span className={`status s${Math.floor(e.status / 100)}`}>{e.status || 'CORS?'}</span></td>
                <td>{e.ms}</td>
                <td>{e.note}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </section>
  );
}
