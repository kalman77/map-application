import type { ProblemDetails } from './dto/ProblemDetails'

/** A non-success HTTP response. The message is built from the server's ProblemDetails when available. */
export class HttpError extends Error {
  readonly status: number
  readonly problem?: ProblemDetails

  constructor(status: number, problem?: ProblemDetails) {
    super(HttpError.describe(status, problem))
    this.name = 'HttpError'
    this.status = status
    this.problem = problem
  }

  private static describe(status: number, problem?: ProblemDetails): string {
    const fieldErrors = Object.values(problem?.errors ?? {}).flat()
    if (fieldErrors.length > 0) return fieldErrors.join(' ')
    return problem?.detail ?? problem?.title ?? `Request failed with status ${status}.`
  }
}
