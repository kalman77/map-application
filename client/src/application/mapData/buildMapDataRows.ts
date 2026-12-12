import type { MapDataRow } from '../../domain/MapDataRow'
import type { MapObject } from '../../domain/MapObject'
import type { Polygon } from '../../domain/Polygon'

/**
 * Builds the Map Data table from saved data only (drafts are not listed), oldest first.
 * A polygon becomes one row at its centroid that carries its vertices for the expanded view.
 */
export function buildMapDataRows(polygons: readonly Polygon[], objects: readonly MapObject[]): MapDataRow[] {
  const polygonRows: MapDataRow[] = polygons.map((p) => ({
    kind: 'polygon',
    id: p.id,
    name: p.name,
    position: p.centroid,
    vertices: p.vertices,
    createdAtUtc: p.createdAtUtc,
  }))

  const objectRows: MapDataRow[] = objects.map((o) => ({
    kind: 'object',
    id: o.id,
    name: o.name,
    position: o.location,
    symbol: o.symbol,
    createdAtUtc: o.createdAtUtc,
  }))

  return [...polygonRows, ...objectRows].sort((a, b) => a.createdAtUtc.localeCompare(b.createdAtUtc))
}
