import { useMutation, useQueryClient } from '@tanstack/react-query'
import type { MapObject } from '../../domain/MapObject'
import { errorMessage } from '../errorMessage'
import { NotFoundError } from '../ports/NotFoundError'
import { useMapStore } from '../store/mapStore'
import { notify } from '../store/toastStore'
import { useGateway } from './useGateway'
import { queryKeys } from './queryKeys'

/** Deletes one saved object (DELETE). If it was already gone, that counts as success. */
export function useDeleteObject() {
  const gateway = useGateway()
  const queryClient = useQueryClient()
  const select = useMapStore((s) => s.select)

  return useMutation({
    mutationFn: async (id: string) => {
      try {
        await gateway.deleteObject(id)
      } catch (error) {
        if (!(error instanceof NotFoundError)) throw error
      }
    },
    onSuccess: (_, id) => {
      queryClient.setQueryData<MapObject[]>(queryKeys.objects, (old = []) => old.filter((o) => o.id !== id))
      if (useMapStore.getState().selected?.id === id) select(null)
      notify.success('Object deleted.')
    },
    onError: (error) => notify.error(errorMessage(error)),
  })
}
