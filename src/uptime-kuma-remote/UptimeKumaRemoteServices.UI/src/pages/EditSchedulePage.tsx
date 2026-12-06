import { Link, useNavigate, useParams } from 'react-router-dom'
import { getSchedule, updateSchedule } from '../api/schedules'
import { ScheduleForm } from '../components/ScheduleForm'
import { useAsync } from '../hooks/useAsync'

export function EditSchedulePage() {
  const { id } = useParams<{ id: string }>()
  const scheduleId = Number(id)
  const navigate = useNavigate()
  const schedule = useAsync(() => getSchedule(scheduleId), [scheduleId])

  return (
    <section>
      <p>
        <Link to={`/schedules/${id}`}>&larr; Schedule {id}</Link>
      </p>
      <h2>Edit Schedule</h2>
      {schedule.status === 'error' && <p role="alert">Failed to load schedule: {schedule.error}</p>}
      {schedule.status === 'loading' && <p>Loading…</p>}
      {schedule.status === 'success' && (
        <ScheduleForm
          initialValue={schedule.data}
          submitLabel="Save changes"
          pendingLabel="Saving…"
          onSubmit={async (input) => {
            await updateSchedule(scheduleId, input)
            navigate(`/schedules/${scheduleId}`)
          }}
        />
      )}
    </section>
  )
}
