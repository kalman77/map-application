import { describe, expect, it } from 'vitest'
import type { MapObjectDto } from './dto/MapObjectDto'
import type { PolygonDto } from './dto/PolygonDto'
import { fromMapObjectDto, fromPolygonDto, toCreateMapObjectRequest, toCreatePolygonRequest } from './mappers'

describe('mappers', () => {
  it('writes GeoJSON longitude first and closes the ring', () => {
    const request = toCreatePolygonRequest({
      draftId: 'd1',
      name: 'Polygon 1',
      vertices: [
        { lat: 32, lng: 34 },
        { lat: 32, lng: 35 },
        { lat: 33, lng: 35 },
      ],
    })

    expect(request.geometry.coordinates[0]).toEqual([
      [34, 32],
      [35, 32],
      [35, 33],
      [34, 32],
    ])
  })

  it('reads a polygon as an open ring with lat/lng', () => {
    const dto: PolygonDto = {
      id: 'p1',
      name: 'A',
      geometry: { type: 'Polygon', coordinates: [[[34, 32], [35, 32], [35, 33], [34, 32]]] },
      centroid: { type: 'Point', coordinates: [34.6, 32.3] },
      createdAtUtc: '2026-01-01T00:00:00Z',
    }

    const polygon = fromPolygonDto(dto)

    expect(polygon.vertices).toEqual([
      { lat: 32, lng: 34 },
      { lat: 32, lng: 35 },
      { lat: 33, lng: 35 },
    ])
    expect(polygon.centroid).toEqual({ lat: 32.3, lng: 34.6 })
  })

  it('round-trips a map object', () => {
    const request = toCreateMapObjectRequest({
      draftId: 'd',
      name: 'Jeep 1',
      symbol: 'jeep',
      location: { lat: 32.1, lng: 34.8 },
    })
    expect(request.geometry.coordinates).toEqual([34.8, 32.1])

    const dto: MapObjectDto = { id: 'o1', createdAtUtc: '', ...request }
    expect(fromMapObjectDto(dto).location).toEqual({ lat: 32.1, lng: 34.8 })
  })

  it('keeps library symbol keys', () => {
    const dto: MapObjectDto = {
      id: 'o1',
      name: 'x',
      symbol: 'mdi:tank',
      geometry: { type: 'Point', coordinates: [0, 0] },
      createdAtUtc: '',
    }
    expect(fromMapObjectDto(dto).symbol).toBe('mdi:tank')
  })
})
