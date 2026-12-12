import { describe, expect, it } from 'vitest'
import { canClosePolygon, formatCoordinate, isWithinPixels } from './geo'

describe('geo', () => {
  it('formats coordinates with 6 decimals', () => {
    expect(formatCoordinate(32.1)).toBe('32.100000')
  })

  it('checks pixel distance inclusively', () => {
    expect(isWithinPixels({ x: 0, y: 0 }, { x: 3, y: 4 }, 5)).toBe(true)
    expect(isWithinPixels({ x: 0, y: 0 }, { x: 3, y: 4.1 }, 5)).toBe(false)
  })

  it('needs three vertices to close a polygon', () => {
    const p = { lat: 0, lng: 0 }
    expect(canClosePolygon([p, p])).toBe(false)
    expect(canClosePolygon([p, p, p])).toBe(true)
  })
})
