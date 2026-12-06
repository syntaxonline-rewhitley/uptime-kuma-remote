import * as signalR from '@microsoft/signalr'
import { useEffect, useState } from 'react'
import { getMonitorStatuses } from '../api/monitorStatus'
import type { MonitorExecutionEvent, MonitorStatus } from '../api/types'
import { DASHBOARD_HUB_URL } from '../realtime/dashboardHub'

export type ConnectionStatus = 'connecting' | 'connected' | 'disconnected'

// Connects once per mount to the dashboard SignalR hub and keeps each monitor's latest known
// status (seeded from GET /api/MonitorStatus, then kept current from MonitorExecuted events on
// the same connection). Reconnects automatically; the connection itself is the only source of
// "connected"/"disconnected" status shown in the UI.
export function useDashboardEvents() {
  const [status, setStatus] = useState<ConnectionStatus>('connecting')
  const [monitorStatuses, setMonitorStatuses] = useState<Record<number, MonitorStatus>>({})

  useEffect(() => {
    let cancelled = false
    getMonitorStatuses().then((data) => {
      if (!cancelled) {
        setMonitorStatuses(Object.fromEntries(data.map((entry) => [entry.monitorId, entry])))
      }
    })
    return () => {
      cancelled = true
    }
  }, [])

  useEffect(() => {
    const connection = new signalR.HubConnectionBuilder()
      .withUrl(DASHBOARD_HUB_URL)
      .withAutomaticReconnect()
      .build()

    connection.on('MonitorExecuted', (payload: MonitorExecutionEvent) => {
      setMonitorStatuses((prev) => ({
        ...prev,
        [payload.monitorId]: {
          monitorId: payload.monitorId,
          monitorName: payload.monitorName,
          status: payload.result ? 'up' : 'down',
          occurredAt: payload.occurredAt,
        },
      }))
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
