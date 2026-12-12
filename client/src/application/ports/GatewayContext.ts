import { createContext } from 'react'
import type { MapDataGateway } from './MapDataGateway'

/** Provides the {@link MapDataGateway} to the hooks. Set in `app/AppProviders`. */
export const GatewayContext = createContext<MapDataGateway | null>(null)
