import { useNavigate } from 'react-router-dom'
import { createSchedule } from '../api/schedules'
import { ScheduleForm } from '../components/ScheduleForm'

export function NewSchedulePage() {
  const navigate = useNavigate()

  return (
    <section>
      <h2>New Schedule</h2>
      <ScheduleForm
        submitLabel="Create schedule"
        pendingLabel="Creating…"
        onSubmit={async (input) => {
          const schedule = await createSchedule(input)
          navigate(`/schedules/${schedule.id}`)
        }}
      />
    </section>
  )
}
