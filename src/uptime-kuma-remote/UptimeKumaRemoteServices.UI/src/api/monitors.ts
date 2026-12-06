import { apiGet, apiPost } from './client'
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
