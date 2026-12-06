import * as signalR from '@microsoft/signalr'
import { useEffect, useState } from 'react'
import { getMonitorStatuses } from '../api/monitorStatus'
import type { MonitorStatus } from '../api/types'
import { DASHBOARD_HUB_URL } from '../realtime/dashboardHub'

export type ConnectionStatus = 'connecting' | 'connected' | 'disconnected'

// How often to re-fetch monitor statuses even without a push, so a monitor whose "Next Run" time
// has passed doesn't sit stale forever if RabbitMQ is down or a MonitorExecuted message is missed.
const POLL_INTERVAL_MS = 5000

// Connects once per mount to the dashboard SignalR hub and keeps each monitor's latest known
// status (seeded from GET /api/MonitorStatus, then refreshed from that same endpoint whenever a
// MonitorExecuted event arrives on the connection, and periodically regardless as a self-healing
// fallback — see POLL_INTERVAL_MS). A refetch — rather than patching the pushed event's fields
// into local state — is what keeps nextRunAt correct, since computing the next run is server-side
// logic the client doesn't duplicate. Reconnects automatically; the connection itself is the only
// source of "connected"/"disconnected" status shown in the UI.
export function useDashboardEvents() {
  const [status, setStatus] = useState<ConnectionStatus>('connecting')
  const [monitorStatuses, setMonitorStatuses] = useState<Record<number, MonitorStatus>>({})

  function refreshMonitorStatuses() {
    getMonitorStatuses().then((data) => {
      setMonitorStatuses(Object.fromEntries(data.map((entry) => [entry.monitorId, entry])))
    })
  }

  useEffect(() => {
    refreshMonitorStatuses()
    const interval = setInterval(refreshMonitorStatuses, POLL_INTERVAL_MS)
    return () => {
      clearInterval(interval)
    }
  }, [])

  useEffect(() => {
    const connection = new signalR.HubConnectionBuilder()
      .withUrl(DASHBOARD_HUB_URL)
      .withAutomaticReconnect()
      .build()

    connection.on('MonitorExecuted', () => {
      refreshMonitorStatuses()
    })

    connection.onreconnecting(() => setStatus('connecting'))
    connection.onreconnected(() => setStatus('connected'))
    connection.onclose(() => setStatus('disconnected'))

    connection
      .start()
      .then(() => setStatus('connected'))
      .catch(() => setStatus('disconnected'))

    return () => {
      connection.stop()
    }
  }, [])

  return { status, monitorStatuses }
}
