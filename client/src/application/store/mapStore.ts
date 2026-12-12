import { create } from 'zustand'
import { createJSONStorage, persist } from 'zustand/middleware'
import { canClosePolygon } from '../../domain/geo'
import { DEFAULT_PALETTE, isValidSymbolKey } from '../../domain/symbols'
import type { MapStoreState } from './MapStoreState'

/** Creates a fresh id for a draft. */
const newDraftId = (): string => crypto.randomUUID()

/** The initial values, also used to reset the store in tests. */
export const initialMapState = {
  mode: 'idle',
  drawingVertices: [],
  palette: [...DEFAULT_PALETTE],
  activeSymbol: DEFAULT_PALETTE[0],
  draftPolygons: [],
  draftObjects: [],
  selected: null,
  flyRequest: null,
} satisfies Partial<MapStoreState>

/**
 * The UI store. Server data is not kept here: it lives in the TanStack Query cache.
 * Components read slices with `useMapStore(s => s.field)` so they re-render only when that field changes.
 * Only the symbol palette is saved to localStorage; drafts and selection reset on reload.
 */
export const useMapStore = create<MapStoreState>()(
  persist(
    (set, get) => ({
      ...initialMapState,

      startDrawingPolygon: () => set({ mode: 'drawingPolygon', drawingVertices: [], selected: null }),

      addVertex: (position) => {
        if (get().mode !== 'drawingPolygon') return
        set((s) => ({ drawingVertices: [...s.drawingVertices, position] }))
      },

      undoVertex: () => set((s) => ({ drawingVertices: s.drawingVertices.slice(0, -1) })),

      closePolygon: (name) => {
        const { mode, drawingVertices } = get()
        if (mode !== 'drawingPolygon' || !canClosePolygon(drawingVertices)) return
        const draftId = newDraftId()
        set((s) => ({
          mode: 'idle',
          drawingVertices: [],
          draftPolygons: [...s.draftPolygons, { draftId, name, vertices: drawingVertices }],
          selected: { kind: 'polygon', id: draftId, isDraft: true },
        }))
      },

      setPalette: (symbols) => {
        const valid = [...new Set(symbols.filter(isValidSymbolKey))]
        const palette = valid.length > 0 ? valid : [...DEFAULT_PALETTE]
        set((s) => ({ palette, activeSymbol: palette.includes(s.activeSymbol) ? s.activeSymbol : palette[0] }))
      },

      setActiveSymbol: (symbol) => {
        if (get().palette.includes(symbol)) set({ activeSymbol: symbol })
      },

      startPlacingObject: () => set({ mode: 'placingObject', drawingVertices: [], selected: null }),

      placeObject: (location, name) => {
        const { mode, activeSymbol } = get()
        if (mode !== 'placingObject') return
        const draftId = newDraftId()
        set((s) => ({
          mode: 'idle',
          draftObjects: [...s.draftObjects, { draftId, name, symbol: activeSymbol, location }],
          selected: { kind: 'object', id: draftId, isDraft: true },
        }))
      },

      cancel: () => set({ mode: 'idle', drawingVertices: [] }),

      removeDraftPolygons: (draftIds) =>
        set((s) => ({
          draftPolygons: s.draftPolygons.filter((d) => !draftIds.includes(d.draftId)),
          selected: s.selected?.isDraft && draftIds.includes(s.selected.id) ? null : s.selected,
        })),

      removeDraftObjects: (draftIds) =>
        set((s) => ({
          draftObjects: s.draftObjects.filter((d) => !draftIds.includes(d.draftId)),
          selected: s.selected?.isDraft && draftIds.includes(s.selected.id) ? null : s.selected,
        })),

      select: (selection) => set({ selected: selection }),

      flyTo: (position) =>
        set((s) => ({ flyRequest: { position, requestId: (s.flyRequest?.requestId ?? 0) + 1 } })),
    }),
    {
      name: 'map-app:symbols',
      storage: createJSONStorage(() => localStorage),
      partialize: (s) => ({ palette: s.palette, activeSymbol: s.activeSymbol }),
    },
  ),
)
