import { useEffect, useState } from 'react'
import { getSchedules } from '../api/schedules'
import type { ScheduleDefinition } from '../api/types'

export function SchedulesPage() {
  const [schedules, setSchedules] = useState<ScheduleDefinition[] | null>(null)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    let cancelled = false

    getSchedules()
      .then((result) => {
        if (!cancelled) setSchedules(result)
      })
      .catch((err: unknown) => {
        if (!cancelled) setError(err instanceof Error ? err.message : String(err))
      })

    return () => {
      cancelled = true
    }
  }, [])

  return (
    <section>
      <h2>Schedules</h2>
      {error && <p role="alert">Failed to load schedules: {error}</p>}
      {!error && !schedules && <p>Loading schedules…</p>}
      {!error && schedules && schedules.length === 0 && <p>No schedules yet.</p>}
      {!error && schedules && schedules.length > 0 && (
        <table>
          <thead>
            <tr>
              <th>Id</th>
              <th>Type</th>
              <th>Trigger</th>
              <th>Enabled</th>
            </tr>
          </thead>
          <tbody>
            {schedules.map((schedule) => (
              <tr key={schedule.id}>
                <td>{schedule.id}</td>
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
