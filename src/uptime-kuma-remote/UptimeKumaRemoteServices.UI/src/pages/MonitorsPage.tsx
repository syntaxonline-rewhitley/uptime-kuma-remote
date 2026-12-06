import { Link } from 'react-router-dom'
import { getMonitors } from '../api/monitors'
import { useAsync } from '../hooks/useAsync'

export function MonitorsPage() {
  const monitors = useAsync(getMonitors, [])

  return (
    <section>
      <div className="section-header">
        <h2>Monitors</h2>
        <Link className="button-link" to="/monitors/new">
          New Monitor
        </Link>
      </div>
      {monitors.status === 'error' && <p role="alert">Failed to load monitors: {monitors.error}</p>}
      {monitors.status === 'loading' && <p>Loading monitors…</p>}
      {monitors.status === 'success' && monitors.data.length === 0 && <p>No monitors yet.</p>}
      {monitors.status === 'success' && monitors.data.length > 0 && (
        <table>
          <thead>
            <tr>
              <th>Id</th>
              <th>Name</th>
              <th>Type</th>
            </tr>
          </thead>
          <tbody>
            {monitors.data.map((monitor) => (
              <tr key={monitor.id}>
                <td>{monitor.id}</td>
                <td>
                  {/* Name was added after monitors already existed in some deployments; fall back to
                      the id so an unnamed monitor still has a visible, clickable link. */}
                  <Link to={`/monitors/${monitor.id}`}>{monitor.name || `#${monitor.id}`}</Link>
                </td>
                <td>{monitor.monitorType}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </section>
  )
}
