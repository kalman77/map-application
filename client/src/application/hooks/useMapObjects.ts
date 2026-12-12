import { useQuery } from '@tanstack/react-query'
import { useGateway } from './useGateway'
import { queryKeys } from './queryKeys'

/** Saved map objects from the server. */
export function useMapObjects() {
  const gateway = useGateway()
  return useQuery({ queryKey: queryKeys.objects, queryFn: () => gateway.getObjects() })
}
