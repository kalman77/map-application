import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { useState, type ReactNode } from 'react'
import { GatewayContext } from '../application/ports/GatewayContext'
import type { MapDataGateway } from '../application/ports/MapDataGateway'
import { HttpClient } from '../infrastructure/http/HttpClient'
import { HttpMapDataGateway } from '../infrastructure/http/HttpMapDataGateway'

interface AppProvidersProps {
  children: ReactNode
  /** Replaces the HTTP gateway, for tests. */
  gateway?: MapDataGateway
}

/**
 * The composition root: the only place that picks concrete implementations.
 * `VITE_API_BASE_URL` is empty by default, so requests go to the same origin and the
 * Vite dev server (or nginx in Docker) forwards `/api` to the server.
 */
export function AppProviders({ children, gateway }: AppProvidersProps) {
  const [queryClient] = useState(
    () =>
      new QueryClient({
        defaultOptions: {
          queries: { staleTime: 30_000, retry: 1, refetchOnWindowFocus: false },
          mutations: { retry: 0 },
        },
      }),
  )
  const [resolvedGateway] = useState(
    () => gateway ?? new HttpMapDataGateway(new HttpClient(import.meta.env.VITE_API_BASE_URL ?? '')),
  )

  return (
    <QueryClientProvider client={queryClient}>
      <GatewayContext.Provider value={resolvedGateway}>{children}</GatewayContext.Provider>
    </QueryClientProvider>
  )
}
