import { describe, expect, it } from 'vitest'
import { isValidSymbolKey, symbolLabel } from './symbols'

describe('symbols', () => {
  it.each(['marker', 'jeep', 'mdi:truck', 'mdi:truck-delivery'])('accepts %s', (key) => {
    expect(isValidSymbolKey(key)).toBe(true)
  })

  it.each(['', 'Jeep', 'mdi:', 'mdi:truck delivery', 'a:b:c'])('rejects "%s"', (key) => {
    expect(isValidSymbolKey(key)).toBe(false)
  })

  it('derives readable labels like the server', () => {
    expect(symbolLabel('jeep')).toBe('Jeep')
    expect(symbolLabel('mdi:truck-delivery')).toBe('Truck delivery')
  })
})
