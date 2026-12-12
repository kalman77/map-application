import { DomEvent, type LeafletMouseEvent } from 'leaflet'

/**
 * Stops a click on a layer from also reaching the map's own click handler.
 * Used in idle mode so that selecting an item does not immediately clear the selection again.
 */
export function stopMapClick(event: LeafletMouseEvent): void {
  DomEvent.stopPropagation(event)
}
