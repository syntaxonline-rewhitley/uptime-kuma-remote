import * as signalR from '@microsoft/signalr'
import { useEffect, useState } from 'react'
import { getMonitorStatuses } from '../api/monitorStatus'
import type { MonitorExecutionEvent, MonitorStatus, ScheduleChangeEvent } from '../api/types'
import { DASHBOARD_HUB_URL } from '../realtime/dashboardHub'

export type ConnectionStatus = 'connecting' | 'connected' | 'disconnected'

export type DashboardEvent =
  | { id: string; receivedAt: Date; kind: 'schedule'; payload: ScheduleChangeEvent }
  | { id: string; receivedAt: Date; kind: 'execution'; payload: MonitorExecutionEvent }

const MAX_EVENTS = 50

// Connects once per mount to the dashboard SignalR hub and keeps the most recent events
// (newest first), plus each monitor's latest known status (seeded from GET /api/MonitorStatus,
// then kept current from the same connection's MonitorExecuted events). Reconnects
// automatically; the connection itself is the only source of "connected"/"disconnected" status
// shown in the UI.
export function useDashboardEvents() {
  const [events, setEvents] = useState<DashboardEvent[]>([])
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

    connection.on('ScheduleChanged', (payload: ScheduleChangeEvent) => {
      setEvents((prev) =>
        [{ id: crypto.randomUUID(), receivedAt: new Date(), kind: 'schedule' as const, payload }, ...prev].slice(0, MAX_EVENTS),
      )
    })

    connection.on('MonitorExecuted', (payload: MonitorExecutionEvent) => {
      setEvents((prev) =>
        [{ id: crypto.randomUUID(), receivedAt: new Date(), kind: 'execution' as const, payload }, ...prev].slice(0, MAX_EVENTS),
      )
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

  return { events, status, monitorStatuses }
}
