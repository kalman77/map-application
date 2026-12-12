import { beforeEach, describe, expect, it } from 'vitest'
import { initialMapState, useMapStore } from './mapStore'

const a = { lat: 0, lng: 0 }
const b = { lat: 0, lng: 1 }
const c = { lat: 1, lng: 1 }

const store = () => useMapStore.getState()

describe('mapStore', () => {
  beforeEach(() => useMapStore.setState(initialMapState))

  describe('drawing a polygon', () => {
    it('adds vertices only while drawing', () => {
      store().addVertex(a)
      expect(store().drawingVertices).toEqual([])

      store().startDrawingPolygon()
      store().addVertex(a)
      store().addVertex(b)
      expect(store().drawingVertices).toEqual([a, b])
    })

    it('does not close with fewer than 3 vertices', () => {
      store().startDrawingPolygon()
      store().addVertex(a)
      store().addVertex(b)
      store().closePolygon('Polygon 1')

      expect(store().mode).toBe('drawingPolygon')
      expect(store().draftPolygons).toEqual([])
    })

    it('closing creates a selected draft and returns to idle', () => {
      store().startDrawingPolygon()
      ;[a, b, c].forEach((v) => store().addVertex(v))
      store().closePolygon('Polygon 1')

      const [draft] = store().draftPolygons
      expect(draft).toMatchObject({ name: 'Polygon 1', vertices: [a, b, c] })
      expect(store().mode).toBe('idle')
      expect(store().drawingVertices).toEqual([])
      expect(store().selected).toEqual({ kind: 'polygon', id: draft.draftId, isDraft: true })
    })

    it('undo removes the last vertex, cancel discards everything', () => {
      store().startDrawingPolygon()
      store().addVertex(a)
      store().addVertex(b)
      store().undoVertex()
      expect(store().drawingVertices).toEqual([a])

      store().cancel()
      expect(store().mode).toBe('idle')
      expect(store().drawingVertices).toEqual([])
    })
  })

  describe('placing an object', () => {
    it('places the active symbol once and returns to idle', () => {
      store().setPalette(['marker', 'mdi:truck'])
      store().setActiveSymbol('mdi:truck')
      store().startPlacingObject()
      store().placeObject(a, 'Truck 1')
      store().placeObject(b, 'Truck 2') // ignored: no longer placing

      expect(store().draftObjects).toHaveLength(1)
      expect(store().draftObjects[0]).toMatchObject({ name: 'Truck 1', symbol: 'mdi:truck', location: a })
      expect(store().mode).toBe('idle')
    })
  })

  describe('symbol palette', () => {
    it('keeps the active symbol when it is still in the palette', () => {
      store().setPalette(['jeep', 'mdi:tank'])
      store().setActiveSymbol('mdi:tank')
      store().setPalette(['mdi:tank', 'mdi:truck'])
      expect(store().activeSymbol).toBe('mdi:tank')
    })

    it('moves the active symbol to the first entry when it is removed', () => {
      store().setPalette(['jeep', 'mdi:tank'])
      store().setActiveSymbol('jeep')
      store().setPalette(['mdi:tank', 'mdi:truck'])
      expect(store().activeSymbol).toBe('mdi:tank')
    })

    it('falls back to the default palette when emptied, and drops invalid keys', () => {
      store().setPalette(['Bad Key', 'mdi:tank', 'mdi:tank'])
      expect(store().palette).toEqual(['mdi:tank'])

      store().setPalette([])
      expect(store().palette).toEqual(['marker', 'jeep'])
    })

    it('ignores activating a symbol outside the palette', () => {
      store().setActiveSymbol('mdi:helicopter')
      expect(store().activeSymbol).toBe('marker')
    })
  })

  describe('removing drafts', () => {
    it('clears the selection when the selected draft is removed', () => {
      store().startPlacingObject()
      store().placeObject(a, 'Marker 1')
      const { draftId } = store().draftObjects[0]

      store().removeDraftObjects([draftId])

      expect(store().draftObjects).toEqual([])
      expect(store().selected).toBeNull()
    })
  })

  it('flyTo issues a new request each time', () => {
    store().flyTo(a)
    const first = store().flyRequest?.requestId
    store().flyTo(a)
    expect(store().flyRequest?.requestId).toBe((first ?? 0) + 1)
  })
})
