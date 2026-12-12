import { useMutation, useQueryClient } from '@tanstack/react-query'
import type { DraftPolygon } from '../../domain/DraftPolygon'
import type { Polygon } from '../../domain/Polygon'
import { errorMessage } from '../errorMessage'
import { useMapStore } from '../store/mapStore'
import { notify } from '../store/toastStore'
import { useGateway } from './useGateway'
import { queryKeys } from './queryKeys'

/**
 * Polygon "Save": sends each draft to the server (POST), one after another.
 * Each saved polygon moves from the drafts into the query cache right away, which updates the table.
 * A draft that fails stays a draft, so the user can fix it or try again.
 */
export function useSavePolygons() {
  const gateway = useGateway()
  const queryClient = useQueryClient()
  const removeDraftPolygons = useMapStore((s) => s.removeDraftPolygons)

  return useMutation({
    mutationFn: async (drafts: DraftPolygon[]) => {
      const saved: Polygon[] = []
      const failures: unknown[] = []

      for (const draft of drafts) {
        try {
          const polygon = await gateway.createPolygon(draft)
          saved.push(polygon)
          queryClient.setQueryData<Polygon[]>(queryKeys.polygons, (old = []) => [...old, polygon])
          removeDraftPolygons([draft.draftId])
        } catch (error) {
          failures.push(error)
        }
      }

      if (failures.length > 0) {
        throw new Error(
          `${failures.length} of ${drafts.length} polygon(s) were not saved: ${errorMessage(failures[0])}`,
        )
      }
      return saved
    },
    onSuccess: (saved) => notify.success(`Saved ${saved.length} polygon(s).`),
    onError: (error) => notify.error(errorMessage(error)),
  })
}
