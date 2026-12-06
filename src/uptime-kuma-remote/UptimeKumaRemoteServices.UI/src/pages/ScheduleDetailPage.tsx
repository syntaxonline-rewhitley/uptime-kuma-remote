import { useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { getMonitors } from '../api/monitors'
import {
  addMonitorToSchedule,
  deleteSchedule,
  getSchedule,
  getScheduleMonitors,
  removeMonitorFromSchedule,
} from '../api/schedules'
import { useAsync } from '../hooks/useAsync'

const DAY_NAMES = ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday']

export function ScheduleDetailPage() {
  const { id } = useParams<{ id: string }>()
  const scheduleId = Number(id)
  const navigate = useNavigate()
  const schedule = useAsync(() => getSchedule(scheduleId), [scheduleId])
  const [deleteError, setDeleteError] = useState<string | null>(null)
  const [deleting, setDeleting] = useState(false)

  async function handleDeleteSchedule() {
    if (!window.confirm('Delete this schedule? This cannot be undone.')) return
    setDeleteError(null)
    setDeleting(true)

    try {
      await deleteSchedule(scheduleId)
      navigate('/schedules')
    } catch (err) {
      setDeleteError(err instanceof Error ? err.message : String(err))
      setDeleting(false)
    }
  }

  // Bumped after attach/remove to force the monitors list to refetch.
  const [monitorsVersion, setMonitorsVersion] = useState(0)
  const monitors = useAsync(() => getScheduleMonitors(scheduleId), [scheduleId, monitorsVersion])
  const allMonitors = useAsync(getMonitors, [])

  const [selectedMonitorId, setSelectedMonitorId] = useState('')
  const [attachError, setAttachError] = useState<string | null>(null)
  const [attaching, setAttaching] = useState(false)

  const attachedIds = new Set(monitors.status === 'success' ? monitors.data.map((m) => m.id) : [])
  const availableMonitors =
    allMonitors.status === 'success' ? allMonitors.data.filter((m) => !attachedIds.has(m.id)) : []

  async function handleAttach() {
    if (!selectedMonitorId) return
    setAttachError(null)
    setAttaching(true)

    try {
      await addMonitorToSchedule(scheduleId, Number(selectedMonitorId))
      setSelectedMonitorId('')
      setMonitorsVersion((v) => v + 1)
    } catch (err) {
      setAttachError(err instanceof Error ? err.message : String(err))
    } finally {
      setAttaching(false)
    }
  }

  async function handleRemove(monitorId: number) {
    setAttachError(null)
    try {
      await removeMonitorFromSchedule(scheduleId, monitorId)
      setMonitorsVersion((v) => v + 1)
    } catch (err) {
      setAttachError(err instanceof Error ? err.message : String(err))
    }
  }

  return (
    <section>
      <p>
        <Link to="/schedules">&larr; Schedules</Link>
      </p>
      <div className="section-header">
        <h2>Schedule {id}</h2>
        {schedule.status === 'success' && (
          <div>
            <Link className="button-link" to={`/schedules/${id}/edit`}>
              Edit
            </Link>{' '}
            <button type="button" onClick={handleDeleteSchedule} disabled={deleting}>
              {deleting ? 'Deleting…' : 'Delete'}
            </button>
          </div>
        )}
      </div>
      {deleteError && <p role="alert">{deleteError}</p>}
      {schedule.status === 'error' && <p role="alert">Failed to load schedule: {schedule.error}</p>}
      {schedule.status === 'loading' && <p>Loading…</p>}
      {schedule.status === 'success' && (
        <dl>
          <dt>Name</dt>
          <dd>{schedule.data.name}</dd>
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
              <Link to={`/monitors/${monitor.id}`}>{monitor.name}</Link>{' '}
              <button type="button" onClick={() => handleRemove(monitor.id)}>
                Remove
              </button>
            </li>
          ))}
        </ul>
      )}

      {allMonitors.status === 'success' && availableMonitors.length > 0 && (
        <p>
          <label>
            Attach monitor
            <select value={selectedMonitorId} onChange={(e) => setSelectedMonitorId(e.target.value)}>
              <option value="">Select a monitor…</option>
              {availableMonitors.map((monitor) => (
                <option key={monitor.id} value={monitor.id}>
                  {monitor.name}
                </option>
              ))}
            </select>
          </label>{' '}
          <button type="button" disabled={!selectedMonitorId || attaching} onClick={handleAttach}>
            {attaching ? 'Attaching…' : 'Attach'}
          </button>
        </p>
      )}
      {attachError && <p role="alert">{attachError}</p>}
    </section>
  )
}
