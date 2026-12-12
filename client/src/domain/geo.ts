import type { LatLng } from './LatLng'
import type { ScreenPoint } from './ScreenPoint'

/** Decimal places shown for coordinates (6 places is about 10 cm). */
export const COORDINATE_DECIMALS = 6

/** Formats one coordinate for display. */
export function formatCoordinate(value: number): string {
  return value.toFixed(COORDINATE_DECIMALS)
}

/** True if two screen points are at most `tolerancePx` pixels apart. */
export function isWithinPixels(a: ScreenPoint, b: ScreenPoint, tolerancePx: number): boolean {
  return Math.hypot(a.x - b.x, a.y - b.y) <= tolerancePx
}

/** True if a polygon can be closed: it needs at least 3 vertices. */
export function canClosePolygon(vertices: readonly LatLng[]): boolean {
  return vertices.length >= 3
}
