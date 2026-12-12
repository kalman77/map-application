import type { PathOptions } from 'leaflet'

/** Path styles for polygons in each state. */
export const polygonStyles = {
  saved: { color: '#2563eb', weight: 2, fillOpacity: 0.2 },
  draft: { color: '#f59e0b', weight: 2, dashArray: '6 6', fillOpacity: 0.15 },
  selected: { color: '#dc2626', weight: 4, fillOpacity: 0.3 },
  drawing: { color: '#f59e0b', weight: 2 },
  rubberBand: { color: '#f59e0b', weight: 1.5, dashArray: '4 6' },
} satisfies Record<string, PathOptions>
