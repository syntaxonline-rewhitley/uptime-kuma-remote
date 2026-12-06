import { useState } from 'react'
import type { FormEvent } from 'react'
import type { CreateMonitorInput, MonitorType, PingMonitorConfiguration } from '../api/types'

interface MonitorFormProps {
  initialValue?: CreateMonitorInput
  submitLabel: string
  pendingLabel: string
  onSubmit: (input: CreateMonitorInput) => Promise<void>
}

// Keep in sync with "MonitorExecutors" in appsettings.json and api/types.ts's MonitorType.
const MONITOR_TYPE_LABELS: Record<MonitorType, string> = {
  ping: 'Ping',
  kumaRemote: 'Kuma Remote',
}

// Shared by NewMonitorPage and EditMonitorPage.
export function MonitorForm({ initialValue, submitLabel, pendingLabel, onSubmit }: MonitorFormProps) {
  const initialPingConfiguration = initialValue?.configuration as PingMonitorConfiguration | undefined

  const [name, setName] = useState(initialValue?.name ?? '')
  const [notificationUrl, setNotificationUrl] = useState(initialValue?.notificationUrl ?? '')
  const [monitorType, setMonitorType] = useState<MonitorType>((initialValue?.monitorType as MonitorType) ?? 'ping')
  const [host, setHost] = useState(initialPingConfiguration?.host ?? '')
  const [timeoutMs, setTimeoutMs] = useState(initialPingConfiguration?.timeoutMs ?? 5000)
  const [error, setError] = useState<string | null>(null)
  const [submitting, setSubmitting] = useState(false)

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setError(null)
    setSubmitting(true)

    try {
      await onSubmit({
        name,
        monitorType,
        notificationUrl,
        configuration: monitorType === 'ping' ? { host, timeoutMs } : {},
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

      <label>
        Monitor type
        <select value={monitorType} onChange={(e) => setMonitorType(e.target.value as MonitorType)}>
          {Object.entries(MONITOR_TYPE_LABELS).map(([type, label]) => (
            <option key={type} value={type}>
              {label}
            </option>
          ))}
        </select>
      </label>

      {monitorType === 'ping' && (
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
      )}

      {error && <p role="alert">{error}</p>}
      <button type="submit" disabled={submitting}>
        {submitting ? pendingLabel : submitLabel}
      </button>
    </form>
  )
}
