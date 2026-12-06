import { apiDelete, apiGet, apiPost, apiPut } from './client'
import type { CreateMonitorInput, MonitorDefinition } from './types'

export function getMonitors(): Promise<MonitorDefinition[]> {
  return apiGet<MonitorDefinition[]>('/Monitor')
}

export function getMonitor(id: number): Promise<MonitorDefinition> {
  return apiGet<MonitorDefinition>(`/Monitor/${id}`)
}

export function createMonitor(input: CreateMonitorInput): Promise<MonitorDefinition> {
  return apiPost<MonitorDefinition>('/Monitor', input)
}

export function updateMonitor(id: number, input: CreateMonitorInput): Promise<MonitorDefinition> {
  return apiPut<MonitorDefinition>(`/Monitor/${id}`, input)
}

export function deleteMonitor(id: number): Promise<void> {
  return apiDelete(`/Monitor/${id}`)
}
