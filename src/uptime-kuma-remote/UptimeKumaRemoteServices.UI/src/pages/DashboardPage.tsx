import { useState } from 'react'
import { Link } from 'react-router-dom'
import { useDashboardEvents } from '../hooks/useDashboardEvents'

const PAGE_SIZE = 10

function formatTimestamp(value: string | null) {
  return value ? new Date(value).toLocaleString() : '—'
}

export function DashboardPage() {
  const { status, monitorStatuses } = useDashboardEvents()
  const monitors = Object.values(monitorStatuses).sort((a, b) => a.monitorName.localeCompare(b.monitorName))
  const pageCount = Math.max(1, Math.ceil(monitors.length / PAGE_SIZE))
  const [page, setPage] = useState(0)
  const currentPage = Math.min(page, pageCount - 1)
  const pagedMonitors = monitors.slice(currentPage * PAGE_SIZE, currentPage * PAGE_SIZE + PAGE_SIZE)

  return (
    <section>
      <div className="section-header">
        <h2>Dashboard</h2>
        <span className={`connection-badge connection-badge--${status}`}>{status}</span>
      </div>

      <h3>Monitors</h3>
      {monitors.length === 0 && <p>No monitors yet.</p>}
      {monitors.length > 0 && (
        <>
          <table>
            <thead>
              <tr>
                <th>Status</th>
                <th>Name</th>
                <th>Last Run</th>
                <th>Next Run</th>
              </tr>
            </thead>
            <tbody>
              {pagedMonitors.map((monitor) => (
                <tr key={monitor.monitorId}>
                  <td>
                    <span className={`status-ball status-ball--${monitor.status}`} aria-label={monitor.status} />
                  </td>
                  <td>
                    <Link to={`/monitors/${monitor.monitorId}`}>{monitor.monitorName || `#${monitor.monitorId}`}</Link>
                  </td>
                  <td>{formatTimestamp(monitor.lastRunAt)}</td>
                  <td>{formatTimestamp(monitor.nextRunAt)}</td>
                </tr>
              ))}
            </tbody>
          </table>
          {pageCount > 1 && (
            <div className="pagination">
              <button type="button" onClick={() => setPage((p) => Math.max(0, p - 1))} disabled={currentPage === 0}>
                Previous
              </button>
              <span>
                Page {currentPage + 1} of {pageCount}
              </span>
              <button type="button" onClick={() => setPage((p) => Math.min(pageCount - 1, p + 1))} disabled={currentPage === pageCount - 1}>
                Next
              </button>
            </div>
          )}
        </>
      )}
    </section>
  )
}
