// Mirrors UptimeKumaRemoteServices.Repository.MonitorDefinition.
export interface MonitorDefinition {
  id: number
  name: string
  monitorType: string
  notificationUrl: string
  configuration: unknown
}

export type CreateMonitorInput = Omit<MonitorDefinition, 'id'>

// Mirrors UptimeKumaRemoteServices.Monitors.PingMonitorConfiguration.
export interface PingMonitorConfiguration {
  host: string
  timeoutMs: number
}

// Mirrors UptimeKumaRemoteServices.Monitors.KumaRemoteMonitorConfiguration, which has no fields.
export type KumaRemoteMonitorConfiguration = Record<string, never>

// Keys must match "MonitorExecutors" in appsettings.json.
export type MonitorType = 'ping' | 'kumaRemote'

// Mirrors UptimeKumaRemoteServices.Repository.ScheduleDefinition.
// AllowedDaysOfWeek comes over the wire as System.DayOfWeek's numeric
// value (0 = Sunday .. 6 = Saturday) since the API uses the default
// System.Text.Json enum serialization.
export interface ScheduleDefinition {
  id: number
  name: string
  scheduleType: 'interval' | 'cron' | string
  intervalSeconds: number | null
  cronExpression: string | null
  enabled: boolean
  allowedDaysOfWeek: number[] | null
  allowedTimeStart: string | null
  allowedTimeEnd: string | null
}

export type CreateScheduleInput = Omit<ScheduleDefinition, 'id'>

// Mirrors UptimeKumaRemoteServices.Repository.ScheduleMonitor, the schedule<->monitor link row.
export interface ScheduleMonitorLink {
  scheduleId: number
  monitorId: number
}

// Mirrors UptimeKumaRemoteServices.Messaging.ScheduleChangeMessage, pushed over the dashboard's
// SignalR hub ("ScheduleChanged") whenever ScheduleUnitOfWork writes a change.
export interface ScheduleChangeEvent {
  scheduleId: number
  changeType: 'created' | 'updated' | 'deleted' | 'monitors-changed' | string
}

// Mirrors UptimeKumaRemoteServices.Messaging.MonitorExecutionMessage, pushed over the dashboard's
// SignalR hub ("MonitorExecuted") after every monitor run (manual or scheduled).
export interface MonitorExecutionEvent {
  monitorId: number
  monitorName: string
  result: boolean
  occurredAt: string
}

// Mirrors UptimeKumaRemoteServices.Controllers.MonitorStatusResponse. nextRunAt is the earliest
// upcoming trigger across the monitor's enabled schedules (null if it has none); it ignores each
// schedule's allowed-day/allowed-time-of-day window, so it's a hint, not a guarantee.
export interface MonitorStatus {
  monitorId: number
  monitorName: string
  status: 'up' | 'down' | 'unknown' | string
  lastRunAt: string | null
  nextRunAt: string | null
}

// Mirrors UptimeKumaRemoteServices.Logging.ConsoleLogEntry.
export interface ConsoleLogEntry {
  timestamp: string
  level: string
  category: string
  message: string
  exception: string | null
}
