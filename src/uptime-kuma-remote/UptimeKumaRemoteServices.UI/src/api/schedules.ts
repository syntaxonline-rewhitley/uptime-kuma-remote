import { apiGet, apiPost } from './client'
import type { CreateScheduleInput, MonitorDefinition, ScheduleDefinition } from './types'

export function getSchedules(): Promise<ScheduleDefinition[]> {
  return apiGet<ScheduleDefinition[]>('/Schedule')
}

export function getSchedule(id: number): Promise<ScheduleDefinition> {
  return apiGet<ScheduleDefinition>(`/Schedule/${id}`)
}

export function getScheduleMonitors(id: number): Promise<MonitorDefinition[]> {
  return apiGet<MonitorDefinition[]>(`/Schedule/${id}/monitors`)
}

export function createSchedule(input: CreateScheduleInput): Promise<ScheduleDefinition> {
  return apiPost<ScheduleDefinition>('/Schedule', input)
}
