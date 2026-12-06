import { Link, useParams } from 'react-router-dom'
import { getMonitor } from '../api/monitors'
import { useAsync } from '../hooks/useAsync'

export function MonitorDetailPage() {
  const { id } = useParams<{ id: string }>()
  const monitorId = Number(id)
  const monitor = useAsync(() => getMonitor(monitorId), [monitorId])

  return (
    <section>
      <p>
        <Link to="/monitors">&larr; Monitors</Link>
      </p>
      <h2>Monitor {id}</h2>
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
    </section>
  )
}
