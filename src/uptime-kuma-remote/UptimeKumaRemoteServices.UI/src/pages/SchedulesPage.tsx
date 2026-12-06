import { Link } from 'react-router-dom'
import { getSchedules } from '../api/schedules'
import { useAsync } from '../hooks/useAsync'

export function SchedulesPage() {
  const schedules = useAsync(getSchedules, [])

  return (
    <section>
      <div className="section-header">
        <h2>Schedules</h2>
        <Link className="button-link" to="/schedules/new">
          New Schedule
        </Link>
      </div>
      {schedules.status === 'error' && <p role="alert">Failed to load schedules: {schedules.error}</p>}
      {schedules.status === 'loading' && <p>Loading schedules…</p>}
      {schedules.status === 'success' && schedules.data.length === 0 && <p>No schedules yet.</p>}
      {schedules.status === 'success' && schedules.data.length > 0 && (
        <table>
          <thead>
            <tr>
              <th>Id</th>
              <th>Name</th>
              <th>Type</th>
              <th>Trigger</th>
              <th>Enabled</th>
            </tr>
          </thead>
          <tbody>
            {schedules.data.map((schedule) => (
              <tr key={schedule.id}>
                <td>{schedule.id}</td>
                <td>
                  {/* Name was added after schedules already existed in some deployments; fall back to
                      the id so an unnamed schedule still has a visible, clickable link. */}
                  <Link to={`/schedules/${schedule.id}`}>{schedule.name || `#${schedule.id}`}</Link>
                </td>
                <td>{schedule.scheduleType}</td>
                <td>
                  {schedule.scheduleType === 'cron'
                    ? schedule.cronExpression
                    : `every ${schedule.intervalSeconds}s`}
                </td>
                <td>{schedule.enabled ? 'Yes' : 'No'}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </section>
  )
}
