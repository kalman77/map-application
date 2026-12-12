/**
 * What a click on the map does:
 * - `idle`: selects items
 * - `drawingPolygon`: adds a vertex, or closes the polygon when clicking its first vertex
 * - `placingObject`: places the chosen symbol
 */
export type InteractionMode = 'idle' | 'drawingPolygon' | 'placingObject'
