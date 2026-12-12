import { useMutation, useQueryClient } from '@tanstack/react-query'
import type { DraftMapObject } from '../../domain/DraftMapObject'
import type { MapObject } from '../../domain/MapObject'
import { errorMessage } from '../errorMessage'
import { useMapStore } from '../store/mapStore'
import { notify } from '../store/toastStore'
import { useGateway } from './useGateway'
import { queryKeys } from './queryKeys'

/**
 * Objects "Save": sends the whole list of drafts in one request (POST).
 * The server saves all or nothing, so on failure every draft is kept.
 */
export function useSaveObjects() {
  const gateway = useGateway()
  const queryClient = useQueryClient()
  const removeDraftObjects = useMapStore((s) => s.removeDraftObjects)

  return useMutation({
    mutationFn: (drafts: DraftMapObject[]) => gateway.createObjects(drafts),
    onSuccess: (saved, drafts) => {
      queryClient.setQueryData<MapObject[]>(queryKeys.objects, (old = []) => [...old, ...saved])
      removeDraftObjects(drafts.map((d) => d.draftId))
      notify.success(`Saved ${saved.length} object(s).`)
    },
    onError: (error) => notify.error(errorMessage(error)),
  })
}
