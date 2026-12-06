import { apiGet } from './client'
import type { ScheduleDefinition } from './types'

export function getSchedules(): Promise<ScheduleDefinition[]> {
  return apiGet<ScheduleDefinition[]>('/Schedule')
}
