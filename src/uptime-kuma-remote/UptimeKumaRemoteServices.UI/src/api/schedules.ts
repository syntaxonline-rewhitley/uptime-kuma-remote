import { apiDelete, apiGet, apiPost, apiPut } from './client'
import type { CreateScheduleInput, MonitorDefinition, ScheduleDefinition, ScheduleMonitorLink } from './types'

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

export function updateSchedule(id: number, input: CreateScheduleInput): Promise<ScheduleDefinition> {
  return apiPut<ScheduleDefinition>(`/Schedule/${id}`, input)
}

export function deleteSchedule(id: number): Promise<void> {
  return apiDelete(`/Schedule/${id}`)
}

// monitorId is a plain int action parameter on the API (not a route segment), so ASP.NET Core
// model-binds it from the query string rather than a JSON body.
export function addMonitorToSchedule(scheduleId: number, monitorId: number): Promise<ScheduleMonitorLink> {
  return apiPost<ScheduleMonitorLink>(`/Schedule/${scheduleId}/monitors?monitorId=${monitorId}`)
}

export function removeMonitorFromSchedule(scheduleId: number, monitorId: number): Promise<void> {
  return apiDelete(`/Schedule/${scheduleId}/monitors/${monitorId}`)
}
