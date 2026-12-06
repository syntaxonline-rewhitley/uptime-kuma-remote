// Mirrors UptimeKumaRemoteServices.Repository.MonitorDefinition.
export interface MonitorDefinition {
  id: number
  name: string
  monitorType: string
  notificationUrl: string
  configuration: unknown
}

export type CreateMonitorInput = Omit<MonitorDefinition, 'id'>

// Mirrors UptimeKumaRemoteServices.MonitorExecutors.PingMonitorConfiguration,
// the only monitor type the API currently executes.
export interface PingMonitorConfiguration {
  host: string
  timeoutMs: number
}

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
