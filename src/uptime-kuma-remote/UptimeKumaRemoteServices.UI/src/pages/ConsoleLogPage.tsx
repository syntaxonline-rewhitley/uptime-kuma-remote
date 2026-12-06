import { useState } from 'react'
import { getConsoleLogs } from '../api/consoleLog'
import { useAsync } from '../hooks/useAsync'

export function ConsoleLogPage() {
  const [version, setVersion] = useState(0)
  const logs = useAsync(getConsoleLogs, [version])

  return (
    <section>
      <div className="section-header">
        <h2>Console Log</h2>
        <button type="button" className="button-link" onClick={() => setVersion((v) => v + 1)}>
          Refresh
        </button>
      </div>

      {logs.status === 'error' && <p role="alert">Failed to load console log: {logs.error}</p>}
      {logs.status === 'loading' && <p>Loading console log…</p>}
      {logs.status === 'success' && logs.data.length === 0 && <p>No log entries received since the server started.</p>}
      {logs.status === 'success' && logs.data.length > 0 && (
        <ul className="console-log">
          {logs.data.map((entry, index) => (
            <li key={index} className={`console-log__entry console-log__entry--${entry.level.toLowerCase()}`}>
              <span className="console-log__time">{new Date(entry.timestamp).toLocaleString()}</span>
              <span className="console-log__level">{entry.level}</span>
              <span className="console-log__category">{entry.category}</span>
              <span className="console-log__message">
                {entry.message}
                {entry.exception && <pre className="console-log__exception">{entry.exception}</pre>}
              </span>
            </li>
          ))}
        </ul>
      )}
    </section>
  )
}
