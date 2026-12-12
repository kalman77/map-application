/** RFC 7807 error body returned by the API. `errors` is present for validation failures. */
export interface ProblemDetails {
  title?: string
  detail?: string
  status?: number
  errors?: Record<string, string[]>
}
