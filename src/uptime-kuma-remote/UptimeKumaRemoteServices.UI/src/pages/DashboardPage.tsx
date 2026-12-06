import { Link } from 'react-router-dom'
import { useDashboardEvents } from '../hooks/useDashboardEvents'

export function DashboardPage() {
  const { status, monitorStatuses } = useDashboardEvents()
  const monitors = Object.values(monitorStatuses).sort((a, b) => a.monitorName.localeCompare(b.monitorName))

  return (
    <section>
      <div className="section-header">
        <h2>Dashboard</h2>
        <span className={`connection-badge connection-badge--${status}`}>{status}</span>
      </div>

      <h3>Monitors</h3>
      {monitors.length === 0 && <p>No monitors yet.</p>}
      {monitors.length > 0 && (
        <ul className="monitor-status-list">
          {monitors.map((monitor) => (
            <li key={monitor.monitorId}>
              <span className={`status-ball status-ball--${monitor.status}`} aria-label={monitor.status} />
              <Link to={`/monitors/${monitor.monitorId}`}>{monitor.monitorName || `#${monitor.monitorId}`}</Link>
            </li>
          ))}
        </ul>
      )}
    </section>
  )
}
