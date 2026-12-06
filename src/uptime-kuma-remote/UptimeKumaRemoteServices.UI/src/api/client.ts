// Defaults to the dev-server proxy (see vite.config.ts) so the SPA doesn't
// need the API to configure CORS; set VITE_API_BASE_URL to point elsewhere
// (e.g. when the UI isn't served by Vite's dev server).
const BASE_URL = import.meta.env.VITE_API_BASE_URL ?? '/api'

export async function apiGet<T>(path: string): Promise<T> {
  const response = await fetch(`${BASE_URL}${path}`)
  if (!response.ok) {
    throw new Error(`GET ${path} failed: ${response.status} ${response.statusText}`)
  }

  return response.json() as Promise<T>
}
