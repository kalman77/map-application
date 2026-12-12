import { useQuery } from '@tanstack/react-query'
import { useGateway } from './useGateway'
import { queryKeys } from './queryKeys'

/** Saved polygons from the server. */
export function usePolygons() {
  const gateway = useGateway()
  return useQuery({ queryKey: queryKeys.polygons, queryFn: () => gateway.getPolygons() })
}
