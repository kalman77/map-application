import type { ItemKind } from './ItemKind'

/** The item the user selected, on the map or in the table. */
export interface Selection {
  kind: ItemKind
  /** Server id for saved items, draft id for drafts. */
  id: string
  isDraft: boolean
}
