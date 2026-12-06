import { useState } from 'react'
import type { FormEvent } from 'react'
import { useNavigate } from 'react-router-dom'
import { createSchedule } from '../api/schedules'

const DAYS = [
  { value: 0, label: 'Sun' },
  { value: 1, label: 'Mon' },
  { value: 2, label: 'Tue' },
  { value: 3, label: 'Wed' },
  { value: 4, label: 'Thu' },
  { value: 5, label: 'Fri' },
  { value: 6, label: 'Sat' },
]

export function NewSchedulePage() {
  const navigate = useNavigate()
  const [name, setName] = useState('')
  const [scheduleType, setScheduleType] = useState<'interval' | 'cron'>('interval')
  const [intervalSeconds, setIntervalSeconds] = useState(60)
  const [cronExpression, setCronExpression] = useState('')
  const [enabled, setEnabled] = useState(true)
  const [selectedDays, setSelectedDays] = useState<number[]>([])
  const [useTimeWindow, setUseTimeWindow] = useState(false)
  const [timeStart, setTimeStart] = useState('00:00')
  const [timeEnd, setTimeEnd] = useState('23:59')
  const [error, setError] = useState<string | null>(null)
  const [submitting, setSubmitting] = useState(false)

  function toggleDay(day: number) {
    setSelectedDays((days) => (days.includes(day) ? days.filter((d) => d !== day) : [...days, day].sort()))
  }

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setError(null)
    setSubmitting(true)

    try {
      const schedule = await createSchedule({
        name,
        scheduleType,
        intervalSeconds: scheduleType === 'interval' ? intervalSeconds : null,
        cronExpression: scheduleType === 'cron' ? cronExpression : null,
        enabled,
        allowedDaysOfWeek: selectedDays.length > 0 ? selectedDays : null,
        allowedTimeStart: useTimeWindow ? `${timeStart}:00` : null,
        allowedTimeEnd: useTimeWindow ? `${timeEnd}:00` : null,
      })
      navigate(`/schedules/${schedule.id}`)
    } catch (err) {
      setError(err instanceof Error ? err.message : String(err))
      setSubmitting(false)
    }
  }

  return (
    <section>
      <h2>New Schedule</h2>
      <form onSubmit={handleSubmit}>
        <label>
          Name
          <input value={name} onChange={(e) => setName(e.target.value)} required />
        </label>

        <fieldset>
          <legend>Trigger</legend>
          <label>
            <input
              type="radio"
              name="scheduleType"
              checked={scheduleType === 'interval'}
              onChange={() => setScheduleType('interval')}
            />
            Fixed interval
          </label>
          <label>
            <input
              type="radio"
              name="scheduleType"
              checked={scheduleType === 'cron'}
              onChange={() => setScheduleType('cron')}
            />
            Cron expression
          </label>

          {scheduleType === 'interval' ? (
            <label>
              Interval (seconds)
              <input
                type="number"
                min={1}
                max={86400}
                value={intervalSeconds}
                onChange={(e) => setIntervalSeconds(Number(e.target.value))}
                required
              />
            </label>
          ) : (
            <label>
              Cron expression
              <input
                value={cronExpression}
                onChange={(e) => setCronExpression(e.target.value)}
                placeholder="*/5 * * * *"
                required
              />
            </label>
          )}
        </fieldset>

        <label>
          <input type="checkbox" checked={enabled} onChange={(e) => setEnabled(e.target.checked)} />
          Enabled
        </label>

        <fieldset>
          <legend>Allowed days (leave all unchecked for every day)</legend>
          {DAYS.map((day) => (
            <label key={day.value}>
              <input
                type="checkbox"
                checked={selectedDays.includes(day.value)}
                onChange={() => toggleDay(day.value)}
              />
              {day.label}
            </label>
          ))}
        </fieldset>

        <fieldset>
          <legend>Allowed time window</legend>
          <label>
            <input type="checkbox" checked={useTimeWindow} onChange={(e) => setUseTimeWindow(e.target.checked)} />
            Restrict to a time window
          </label>
          {useTimeWindow && (
            <>
              <label>
                Start
                <input type="time" value={timeStart} onChange={(e) => setTimeStart(e.target.value)} required />
              </label>
              <label>
                End
                <input type="time" value={timeEnd} onChange={(e) => setTimeEnd(e.target.value)} required />
              </label>
            </>
          )}
        </fieldset>

        {error && <p role="alert">{error}</p>}
        <button type="submit" disabled={submitting}>
          {submitting ? 'Creating…' : 'Create schedule'}
        </button>
      </form>
    </section>
  )
}
