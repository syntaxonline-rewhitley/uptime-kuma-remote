import { useState } from 'react'
import type { FormEvent } from 'react'
import { useNavigate } from 'react-router-dom'
import { createMonitor } from '../api/monitors'

export function NewMonitorPage() {
  const navigate = useNavigate()
  const [name, setName] = useState('')
  const [notificationUrl, setNotificationUrl] = useState('')
  const [host, setHost] = useState('')
  const [timeoutMs, setTimeoutMs] = useState(5000)
  const [error, setError] = useState<string | null>(null)
  const [submitting, setSubmitting] = useState(false)

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setError(null)
    setSubmitting(true)

    try {
      const monitor = await createMonitor({
        name,
        monitorType: 'ping',
        notificationUrl,
        configuration: { host, timeoutMs },
      })
      navigate(`/monitors/${monitor.id}`)
    } catch (err) {
      setError(err instanceof Error ? err.message : String(err))
      setSubmitting(false)
    }
  }

  return (
    <section>
      <h2>New Monitor</h2>
      <form onSubmit={handleSubmit}>
        <label>
          Name
          <input value={name} onChange={(e) => setName(e.target.value)} required />
        </label>

        <label>
          Notification URL (Uptime Kuma push URL)
          <input
            type="url"
            value={notificationUrl}
            onChange={(e) => setNotificationUrl(e.target.value)}
            required
          />
        </label>

        <fieldset>
          {/* Type is fixed: "ping" is the only monitor executor registered today
              (see appsettings.json MonitorExecutors). */}
          <legend>Ping configuration</legend>
          <label>
            Host
            <input value={host} onChange={(e) => setHost(e.target.value)} required />
          </label>
          <label>
            Timeout (ms)
            <input
              type="number"
              min={1}
              max={60000}
              value={timeoutMs}
              onChange={(e) => setTimeoutMs(Number(e.target.value))}
              required
            />
          </label>
        </fieldset>

        {error && <p role="alert">{error}</p>}
        <button type="submit" disabled={submitting}>
          {submitting ? 'Creating…' : 'Create monitor'}
        </button>
      </form>
    </section>
  )
}
