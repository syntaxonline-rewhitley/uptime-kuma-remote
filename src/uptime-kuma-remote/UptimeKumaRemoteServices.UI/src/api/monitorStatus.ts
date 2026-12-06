import { apiGet } from './client'
import type { MonitorStatus } from './types'

export function getMonitorStatuses(): Promise<MonitorStatus[]> {
  return apiGet<MonitorStatus[]>('/MonitorStatus')
}
