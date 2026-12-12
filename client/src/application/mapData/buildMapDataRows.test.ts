import { describe, expect, it } from 'vitest'
import type { MapObject } from '../../domain/MapObject'
import type { Polygon } from '../../domain/Polygon'
import { buildMapDataRows } from './buildMapDataRows'

const polygon: Polygon = {
  id: 'p1',
  name: 'Polygon 1',
  vertices: [
    { lat: 0, lng: 0 },
    { lat: 0, lng: 2 },
    { lat: 2, lng: 2 },
  ],
  centroid: { lat: 0.66, lng: 1.33 },
  createdAtUtc: '2026-01-01T10:00:00Z',
}

const jeep: MapObject = {
  id: 'o1',
  name: 'Jeep 1',
  symbol: 'jeep',
  location: { lat: 32, lng: 34 },
  createdAtUtc: '2026-01-01T09:00:00Z',
}

describe('buildMapDataRows', () => {
  it('lists polygons at their centroid with vertices, and objects at their location', () => {
    const rows = buildMapDataRows([polygon], [jeep])

    expect(rows.find((r) => r.id === 'p1')).toMatchObject({
      kind: 'polygon',
      position: polygon.centroid,
      vertices: polygon.vertices,
    })
    expect(rows.find((r) => r.id === 'o1')).toMatchObject({ kind: 'object', position: jeep.location, symbol: 'jeep' })
  })

  it('orders rows oldest first across both kinds', () => {
    expect(buildMapDataRows([polygon], [jeep]).map((r) => r.id)).toEqual(['o1', 'p1'])
  })
})
