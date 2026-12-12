import type { SymbolKey } from '../../../domain/SymbolKey'
import type { SymbolOption } from './SymbolOption'

/** Every symbol the user can choose: built-ins first, then library icons alphabetically. */
export interface SymbolCatalog {
  options: SymbolOption[]
  byKey: ReadonlyMap<SymbolKey, SymbolOption>
  /** False until the icon library has loaded (built-ins are available immediately). */
  isComplete: boolean
}
