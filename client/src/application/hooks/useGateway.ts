import { useContext } from 'react'
import { GatewayContext } from '../ports/GatewayContext'
import type { MapDataGateway } from '../ports/MapDataGateway'

/** Returns the gateway from context. Throws if the app forgot to provide one. */
export function useGateway(): MapDataGateway {
  const gateway = useContext(GatewayContext)
  if (!gateway) throw new Error('GatewayContext is missing. Wrap the app in <AppProviders>.')
  return gateway
}
