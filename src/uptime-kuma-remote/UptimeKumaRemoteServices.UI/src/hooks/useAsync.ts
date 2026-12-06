import { useEffect, useState } from 'react'

type AsyncState<T> =
  | { status: 'loading' }
  | { status: 'error'; error: string }
  | { status: 'success'; data: T }

// Shared loading/error/data pattern for the list and detail pages, which all
// fetch once on mount (or when `deps` changes) and render one of three states.
export function useAsync<T>(fetcher: () => Promise<T>, deps: unknown[]): AsyncState<T> {
  const [state, setState] = useState<AsyncState<T>>({ status: 'loading' })

  useEffect(() => {
    let cancelled = false
    setState({ status: 'loading' })

    fetcher()
      .then((data) => {
        if (!cancelled) setState({ status: 'success', data })
      })
      .catch((err: unknown) => {
        if (!cancelled) setState({ status: 'error', error: err instanceof Error ? err.message : String(err) })
      })

    return () => {
      cancelled = true
    }
    // deps is caller-provided and drives when this effect should re-run.
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, deps)

  return state
}
