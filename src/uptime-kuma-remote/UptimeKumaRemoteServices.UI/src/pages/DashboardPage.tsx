import { Link } from 'react-router-dom'
import type { DashboardEvent } from '../hooks/useDashboardEvents'
import { useDashboardEvents } from '../hooks/useDashboardEvents'

const CHANGE_TYPE_LABELS: Record<string, string> = {
  created: 'created',
  updated: 'updated',
  deleted: 'deleted',
  'monitors-changed': 'monitors changed',
}

function describeEvent(event: DashboardEvent) {
  if (event.kind === 'schedule') {
    const label = CHANGE_TYPE_LABELS[event.payload.changeType] ?? event.payload.changeType
    return (
      <>
        Schedule <Link to={`/schedules/${event.payload.scheduleId}`}>#{event.payload.scheduleId}</Link> {label}
      </>
    )
  }

  return (
    <>
      Monitor <Link to={`/monitors/${event.payload.monitorId}`}>{event.payload.monitorName}</Link>{' '}
      <span className={event.payload.result ? 'status-up' : 'status-down'}>{event.payload.result ? 'up' : 'down'}</span>
    </>
  )
}

export function DashboardPage() {
  const { events, status } = useDashboardEvents()

  return (
    <section>
      <div className="section-header">
        <h2>Dashboard</h2>
        <span className={`connection-badge connection-badge--${status}`}>{status}</span>
      </div>

      {events.length === 0 && <p>No events yet. Create or run a monitor or schedule to see activity here.</p>}
      {events.length > 0 && (
        <ul className="event-feed">
          {events.map((event) => (
            <li key={event.id} className={`event-feed__item event-feed__item--${event.kind}`}>
              <span className="event-feed__time">{event.receivedAt.toLocaleTimeString()}</span>
              <span className="event-feed__description">{describeEvent(event)}</span>
            </li>
          ))}
        </ul>
      )}
    </section>
  )
}
