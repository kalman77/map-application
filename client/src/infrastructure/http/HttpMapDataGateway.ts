import type { MapDataGateway } from '../../application/ports/MapDataGateway'
import type { DraftMapObject } from '../../domain/DraftMapObject'
import type { DraftPolygon } from '../../domain/DraftPolygon'
import type { MapObject } from '../../domain/MapObject'
import type { Polygon } from '../../domain/Polygon'
import type { MapObjectDto } from './dto/MapObjectDto'
import type { PolygonDto } from './dto/PolygonDto'
import type { HttpClient } from './HttpClient'
import {
  fromMapObjectDto,
  fromPolygonDto,
  toCreateMapObjectRequest,
  toCreatePolygonRequest,
} from './mappers'

/** {@link MapDataGateway} backed by the REST API. */
export class HttpMapDataGateway implements MapDataGateway {
  private readonly http: HttpClient

  constructor(http: HttpClient) {
    this.http = http
  }

  async getPolygons(): Promise<Polygon[]> {
    return (await this.http.get<PolygonDto[]>('/api/polygons')).map(fromPolygonDto)
  }

  async createPolygon(draft: DraftPolygon): Promise<Polygon> {
    return fromPolygonDto(await this.http.post<PolygonDto>('/api/polygons', toCreatePolygonRequest(draft)))
  }

  deletePolygon(id: string): Promise<void> {
    return this.http.delete(`/api/polygons/${encodeURIComponent(id)}`)
  }

  deleteAllPolygons(): Promise<void> {
    return this.http.delete('/api/polygons')
  }

  async getObjects(): Promise<MapObject[]> {
    return (await this.http.get<MapObjectDto[]>('/api/objects')).map(fromMapObjectDto)
  }

  async createObjects(drafts: DraftMapObject[]): Promise<MapObject[]> {
    const created = await this.http.post<MapObjectDto[]>('/api/objects', drafts.map(toCreateMapObjectRequest))
    return created.map(fromMapObjectDto)
  }

  deleteObject(id: string): Promise<void> {
    return this.http.delete(`/api/objects/${encodeURIComponent(id)}`)
  }
}
