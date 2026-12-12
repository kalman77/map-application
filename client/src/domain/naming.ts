/**
 * Returns the first free name of the form "<base> <n>", starting at 1.
 * For example, with "Polygon 1" and "Polygon 3" taken, returns "Polygon 2".
 */
export function nextName(base: string, takenNames: Iterable<string>): string {
  const taken = new Set(takenNames)
  for (let n = 1; ; n++) {
    const candidate = `${base} ${n}`
    if (!taken.has(candidate)) return candidate
  }
}
