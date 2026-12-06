import { useNavigate } from 'react-router-dom'
import { createMonitor } from '../api/monitors'
import { MonitorForm } from '../components/MonitorForm'

export function NewMonitorPage() {
  const navigate = useNavigate()

  return (
    <section>
      <h2>New Monitor</h2>
      <MonitorForm
        submitLabel="Create monitor"
        pendingLabel="Creating…"
        onSubmit={async (input) => {
          const monitor = await createMonitor(input)
          navigate(`/monitors/${monitor.id}`)
        }}
      />
    </section>
  )
}
