import { useMutation, useQueryClient } from '@tanstack/react-query'
import type { Polygon } from '../../domain/Polygon'
import { errorMessage } from '../errorMessage'
import { useMapStore } from '../store/mapStore'
import { notify } from '../store/toastStore'
import { useGateway } from './useGateway'
import { queryKeys } from './queryKeys'

/** Deletes every polygon: saved ones on the server (DELETE) and unsaved drafts. */
export function useDeleteAllPolygons() {
  const gateway = useGateway()
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: () => gateway.deleteAllPolygons(),
    onSuccess: () => {
      queryClient.setQueryData<Polygon[]>(queryKeys.polygons, [])
      const store = useMapStore.getState()
      store.removeDraftPolygons(store.draftPolygons.map((d) => d.draftId))
      if (store.selected?.kind === 'polygon') store.select(null)
      if (store.mode === 'drawingPolygon') store.cancel()
      notify.success('All polygons deleted.')
    },
    onError: (error) => notify.error(errorMessage(error)),
  })
}
