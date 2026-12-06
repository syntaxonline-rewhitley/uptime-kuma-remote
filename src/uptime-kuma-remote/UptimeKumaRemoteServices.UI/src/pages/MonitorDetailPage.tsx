import { useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { deleteMonitor, getMonitor } from '../api/monitors'
import { useAsync } from '../hooks/useAsync'

export function MonitorDetailPage() {
  const { id } = useParams<{ id: string }>()
  const monitorId = Number(id)
  const navigate = useNavigate()
  const monitor = useAsync(() => getMonitor(monitorId), [monitorId])
  const [deleteError, setDeleteError] = useState<string | null>(null)
  const [deleting, setDeleting] = useState(false)

  async function handleDelete() {
    if (!window.confirm('Delete this monitor? This cannot be undone.')) return
    setDeleteError(null)
    setDeleting(true)

    try {
      await deleteMonitor(monitorId)
      navigate('/monitors')
    } catch (err) {
      setDeleteError(err instanceof Error ? err.message : String(err))
      setDeleting(false)
    }
  }

  return (
    <section>
      <p>
        <Link to="/monitors">&larr; Monitors</Link>
      </p>
      <div className="section-header">
        <h2>Monitor {id}</h2>
        {monitor.status === 'success' && (
          <div>
            <Link className="button-link" to={`/monitors/${id}/edit`}>
              Edit
            </Link>{' '}
            <button type="button" onClick={handleDelete} disabled={deleting}>
              {deleting ? 'Deleting…' : 'Delete'}
            </button>
          </div>
        )}
      </div>
      {monitor.status === 'error' && <p role="alert">Failed to load monitor: {monitor.error}</p>}
      {monitor.status === 'loading' && <p>Loading…</p>}
      {monitor.status === 'success' && (
        <dl>
          <dt>Name</dt>
          <dd>{monitor.data.name}</dd>
          <dt>Type</dt>
          <dd>{monitor.data.monitorType}</dd>
          <dt>Notification URL</dt>
          <dd>{monitor.data.notificationUrl}</dd>
          <dt>Configuration</dt>
          <dd>
            <pre>{JSON.stringify(monitor.data.configuration, null, 2)}</pre>
          </dd>
        </dl>
      )}
      {deleteError && <p role="alert">{deleteError}</p>}
    </section>
  )
}
