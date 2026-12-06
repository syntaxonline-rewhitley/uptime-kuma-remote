import { Link, useParams } from 'react-router-dom'
import { getSchedule, getScheduleMonitors } from '../api/schedules'
import { useAsync } from '../hooks/useAsync'

const DAY_NAMES = ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday']

export function ScheduleDetailPage() {
  const { id } = useParams<{ id: string }>()
  const scheduleId = Number(id)
  const schedule = useAsync(() => getSchedule(scheduleId), [scheduleId])
  const monitors = useAsync(() => getScheduleMonitors(scheduleId), [scheduleId])

  return (
    <section>
      <p>
        <Link to="/schedules">&larr; Schedules</Link>
      </p>
      <h2>Schedule {id}</h2>
      {schedule.status === 'error' && <p role="alert">Failed to load schedule: {schedule.error}</p>}
      {schedule.status === 'loading' && <p>Loading…</p>}
      {schedule.status === 'success' && (
        <dl>
          <dt>Type</dt>
          <dd>{schedule.data.scheduleType}</dd>
          <dt>Trigger</dt>
          <dd>
            {schedule.data.scheduleType === 'cron'
              ? schedule.data.cronExpression
              : `every ${schedule.data.intervalSeconds}s`}
          </dd>
          <dt>Enabled</dt>
          <dd>{schedule.data.enabled ? 'Yes' : 'No'}</dd>
          <dt>Allowed days</dt>
          <dd>
            {schedule.data.allowedDaysOfWeek?.length
              ? schedule.data.allowedDaysOfWeek.map((day) => DAY_NAMES[day]).join(', ')
              : 'Every day'}
          </dd>
          <dt>Allowed time window</dt>
          <dd>
            {schedule.data.allowedTimeStart && schedule.data.allowedTimeEnd
              ? `${schedule.data.allowedTimeStart}–${schedule.data.allowedTimeEnd}`
              : 'All day'}
          </dd>
        </dl>
      )}

      <h3>Monitors</h3>
      {monitors.status === 'error' && <p role="alert">Failed to load monitors: {monitors.error}</p>}
      {monitors.status === 'loading' && <p>Loading…</p>}
      {monitors.status === 'success' && monitors.data.length === 0 && <p>No monitors attached.</p>}
      {monitors.status === 'success' && monitors.data.length > 0 && (
        <ul>
          {monitors.data.map((monitor) => (
            <li key={monitor.id}>
              <Link to={`/monitors/${monitor.id}`}>{monitor.name}</Link>
            </li>
          ))}
        </ul>
      )}
    </section>
  )
}
