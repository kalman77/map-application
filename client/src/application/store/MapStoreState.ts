import type { DraftMapObject } from '../../domain/DraftMapObject'
import type { DraftPolygon } from '../../domain/DraftPolygon'
import type { InteractionMode } from '../../domain/InteractionMode'
import type { LatLng } from '../../domain/LatLng'
import type { Selection } from '../../domain/Selection'
import type { SymbolKey } from '../../domain/SymbolKey'
import type { FlyRequest } from './FlyRequest'

/** UI state that the server does not know about: mode, drafts, selection. */
export interface MapStoreState {
  mode: InteractionMode
  /** Vertices of the polygon being drawn right now. */
  drawingVertices: LatLng[]
  /** Symbols the user picked from the icon catalog (the multiselect). Never empty. Saved across reloads. */
  palette: SymbolKey[]
  /** The palette symbol the next "Add" places. Always one of {@link palette}. Saved across reloads. */
  activeSymbol: SymbolKey
  draftPolygons: DraftPolygon[]
  draftObjects: DraftMapObject[]
  selected: Selection | null
  flyRequest: FlyRequest | null

  /** Polygon "Add": the next map clicks add vertices. */
  startDrawingPolygon(): void
  addVertex(position: LatLng): void
  /** Removes the last vertex (Backspace). */
  undoVertex(): void
  /** Closes the ring into a draft polygon. Ignored with fewer than 3 vertices. */
  closePolygon(name: string): void

  /** Replaces the palette. An empty selection falls back to the default palette. */
  setPalette(symbols: SymbolKey[]): void
  setActiveSymbol(symbol: SymbolKey): void
  /** Objects "Add": the next map click places the active symbol. */
  startPlacingObject(): void
  placeObject(location: LatLng, name: string): void

  /** Leaves the current mode and discards any polygon in progress (Esc). */
  cancel(): void

  removeDraftPolygons(draftIds: readonly string[]): void
  removeDraftObjects(draftIds: readonly string[]): void

  select(selection: Selection | null): void
  flyTo(position: LatLng): void
}
