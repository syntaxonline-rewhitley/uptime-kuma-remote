import { useState } from 'react'
import type { FormEvent } from 'react'
import type { CreateMonitorInput, PingMonitorConfiguration } from '../api/types'

interface MonitorFormProps {
  initialValue?: CreateMonitorInput
  submitLabel: string
  pendingLabel: string
  onSubmit: (input: CreateMonitorInput) => Promise<void>
}

// Shared by NewMonitorPage and EditMonitorPage. Type is fixed: "ping" is the only
// monitor executor registered today (see appsettings.json MonitorExecutors).
export function MonitorForm({ initialValue, submitLabel, pendingLabel, onSubmit }: MonitorFormProps) {
  const initialConfiguration = initialValue?.configuration as PingMonitorConfiguration | undefined

  const [name, setName] = useState(initialValue?.name ?? '')
  const [notificationUrl, setNotificationUrl] = useState(initialValue?.notificationUrl ?? '')
  const [host, setHost] = useState(initialConfiguration?.host ?? '')
  const [timeoutMs, setTimeoutMs] = useState(initialConfiguration?.timeoutMs ?? 5000)
  const [error, setError] = useState<string | null>(null)
  const [submitting, setSubmitting] = useState(false)

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setError(null)
    setSubmitting(true)

    try {
      await onSubmit({
        name,
        monitorType: 'ping',
        notificationUrl,
        configuration: { host, timeoutMs },
      })
    } catch (err) {
      setError(err instanceof Error ? err.message : String(err))
      setSubmitting(false)
    }
  }

  return (
    <form onSubmit={handleSubmit}>
      <label>
        Name
        <input value={name} onChange={(e) => setName(e.target.value)} required />
      </label>

      <label>
        Notification URL (Uptime Kuma push URL)
        <input type="url" value={notificationUrl} onChange={(e) => setNotificationUrl(e.target.value)} required />
      </label>

      <fieldset>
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
        {submitting ? pendingLabel : submitLabel}
      </button>
    </form>
  )
}
