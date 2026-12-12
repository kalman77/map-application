import type { DraftMapObject } from '../../domain/DraftMapObject'
import type { DraftPolygon } from '../../domain/DraftPolygon'
import type { LatLng } from '../../domain/LatLng'
import type { MapObject } from '../../domain/MapObject'
import type { Polygon } from '../../domain/Polygon'
import type { CreateMapObjectRequest } from './dto/CreateMapObjectRequest'
import type { CreatePolygonRequest } from './dto/CreatePolygonRequest'
import type { MapObjectDto } from './dto/MapObjectDto'
import type { PolygonDto } from './dto/PolygonDto'
import type { Position } from './dto/Position'

/*
 * The only place in the client where GeoJSON [lng, lat] and Leaflet {lat, lng} are converted.
 */

export function toPosition({ lat, lng }: LatLng): Position {
  return [lng, lat]
}

export function toLatLng([lng, lat]: Position): LatLng {
  return { lat, lng }
}

/** Builds the request for a draft. The ring is closed here, as GeoJSON requires. */
export function toCreatePolygonRequest(draft: DraftPolygon): CreatePolygonRequest {
  const ring = draft.vertices.map(toPosition)
  return {
    name: draft.name,
    geometry: { type: 'Polygon', coordinates: [[...ring, ring[0]]] },
  }
}

/** Reads a polygon. The closing position is dropped, because the domain uses open rings. */
export function fromPolygonDto(dto: PolygonDto): Polygon {
  const ring = dto.geometry.coordinates[0].map(toLatLng)
  return {
    id: dto.id,
    name: dto.name,
    vertices: ring.slice(0, -1),
    centroid: toLatLng(dto.centroid.coordinates),
    createdAtUtc: dto.createdAtUtc,
  }
}

export function toCreateMapObjectRequest(draft: DraftMapObject): CreateMapObjectRequest {
  return {
    name: draft.name,
    symbol: draft.symbol,
    geometry: { type: 'Point', coordinates: toPosition(draft.location) },
  }
}

/** Reads a map object. The symbol key is kept as is; the icon registry draws unknown keys as a marker. */
export function fromMapObjectDto(dto: MapObjectDto): MapObject {
  return {
    id: dto.id,
    name: dto.name,
    symbol: dto.symbol,
    location: toLatLng(dto.geometry.coordinates),
    createdAtUtc: dto.createdAtUtc,
  }
}
