import type { SymbolKey } from './SymbolKey'

/** Symbols drawn by the app itself, always available. */
export const BUILT_IN_SYMBOLS: readonly SymbolKey[] = ['marker', 'jeep']

/** The palette a new user starts with. */
export const DEFAULT_PALETTE: readonly SymbolKey[] = ['marker', 'jeep']

/** Same rule as the server's `SymbolKey`: lowercase kebab-case with an optional `library:` prefix. */
const SYMBOL_KEY_PATTERN = /^(?:[a-z0-9]+:)?[a-z0-9]+(?:-[a-z0-9]+)*$/
const SYMBOL_KEY_MAX_LENGTH = 64

export function isValidSymbolKey(key: string): key is SymbolKey {
  return key.length <= SYMBOL_KEY_MAX_LENGTH && SYMBOL_KEY_PATTERN.test(key)
}

/** A readable name for a key: `mdi:truck-delivery` becomes "Truck delivery". Matches the server. */
export function symbolLabel(key: SymbolKey): string {
  const name = key.slice(key.indexOf(':') + 1).replaceAll('-', ' ')
  return name.charAt(0).toUpperCase() + name.slice(1)
}
