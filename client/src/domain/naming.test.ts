import { describe, expect, it } from 'vitest'
import { nextName } from './naming'

describe('nextName', () => {
  it('starts at 1', () => {
    expect(nextName('Polygon', [])).toBe('Polygon 1')
  })

  it('fills the first gap', () => {
    expect(nextName('Polygon', ['Polygon 1', 'Polygon 3'])).toBe('Polygon 2')
  })

  it('ignores names with a different base', () => {
    expect(nextName('Jeep', ['Polygon 1', 'Marker 1'])).toBe('Jeep 1')
  })
})
