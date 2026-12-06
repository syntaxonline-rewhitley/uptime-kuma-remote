import { Link, useNavigate, useParams } from 'react-router-dom'
import { getMonitor, updateMonitor } from '../api/monitors'
import { MonitorForm } from '../components/MonitorForm'
import { useAsync } from '../hooks/useAsync'

export function EditMonitorPage() {
  const { id } = useParams<{ id: string }>()
  const monitorId = Number(id)
  const navigate = useNavigate()
  const monitor = useAsync(() => getMonitor(monitorId), [monitorId])

  return (
    <section>
      <p>
        <Link to={`/monitors/${id}`}>&larr; Monitor {id}</Link>
      </p>
      <h2>Edit Monitor</h2>
      {monitor.status === 'error' && <p role="alert">Failed to load monitor: {monitor.error}</p>}
      {monitor.status === 'loading' && <p>Loading…</p>}
      {monitor.status === 'success' && (
        <MonitorForm
          initialValue={monitor.data}
          submitLabel="Save changes"
          pendingLabel="Saving…"
          onSubmit={async (input) => {
            await updateMonitor(monitorId, input)
            navigate(`/monitors/${monitorId}`)
          }}
        />
      )}
    </section>
  )
}
