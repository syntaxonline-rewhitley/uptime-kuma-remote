import { apiGet } from './client'
import type { ConsoleLogEntry } from './types'

export function getConsoleLogs(): Promise<ConsoleLogEntry[]> {
  return apiGet<ConsoleLogEntry[]>('/ConsoleLog')
}
