import { useMutation, useQueryClient } from '@tanstack/react-query'
import type { Polygon } from '../../domain/Polygon'
import { errorMessage } from '../errorMessage'
import { NotFoundError } from '../ports/NotFoundError'
import { useMapStore } from '../store/mapStore'
import { notify } from '../store/toastStore'
import { useGateway } from './useGateway'
import { queryKeys } from './queryKeys'

/** Deletes one saved polygon (DELETE). If it was already gone, that counts as success. */
export function useDeletePolygon() {
  const gateway = useGateway()
  const queryClient = useQueryClient()
  const select = useMapStore((s) => s.select)

  return useMutation({
    mutationFn: async (id: string) => {
      try {
        await gateway.deletePolygon(id)
      } catch (error) {
        if (!(error instanceof NotFoundError)) throw error
      }
    },
    onSuccess: (_, id) => {
      queryClient.setQueryData<Polygon[]>(queryKeys.polygons, (old = []) => old.filter((p) => p.id !== id))
      if (useMapStore.getState().selected?.id === id) select(null)
      notify.success('Polygon deleted.')
    },
    onError: (error) => notify.error(errorMessage(error)),
  })
}
