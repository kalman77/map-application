import { NotFoundError } from '../../application/ports/NotFoundError'
import type { ProblemDetails } from './dto/ProblemDetails'
import { HttpError } from './HttpError'

/** A small JSON-over-fetch client. Turns error responses into {@link HttpError} or {@link NotFoundError}. */
export class HttpClient {
  private readonly baseUrl: string

  /** @param baseUrl Prefix for every path. Empty means same origin (the dev and nginx proxies forward `/api`). */
  constructor(baseUrl = '') {
    this.baseUrl = baseUrl.replace(/\/$/, '')
  }

  get<T>(path: string): Promise<T> {
    return this.send<T>('GET', path)
  }

  post<T>(path: string, body: unknown): Promise<T> {
    return this.send<T>('POST', path, body)
  }

  delete(path: string): Promise<void> {
    return this.send<void>('DELETE', path)
  }

  private async send<T>(method: string, path: string, body?: unknown): Promise<T> {
    let response: Response
    try {
      response = await fetch(this.baseUrl + path, {
        method,
        headers: body === undefined ? undefined : { 'Content-Type': 'application/json' },
        body: body === undefined ? undefined : JSON.stringify(body),
      })
    } catch {
      throw new Error('Cannot reach the server. Is the API running?')
    }

    if (response.status === 404) throw new NotFoundError()
    if (!response.ok) throw new HttpError(response.status, await readProblem(response))
    if (response.status === 204) return undefined as T
    return (await response.json()) as T
  }
}

async function readProblem(response: Response): Promise<ProblemDetails | undefined> {
  try {
    return (await response.json()) as ProblemDetails
  } catch {
    return undefined
  }
}
