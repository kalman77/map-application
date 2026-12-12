import { afterEach, describe, expect, it, vi } from 'vitest'
import { NotFoundError } from '../../application/ports/NotFoundError'
import { HttpClient } from './HttpClient'
import { HttpError } from './HttpError'

function mockFetch(status: number, body?: unknown) {
  vi.stubGlobal(
    'fetch',
    vi.fn().mockResolvedValue(
      new Response(body === undefined ? null : JSON.stringify(body), {
        status,
        headers: { 'Content-Type': 'application/json' },
      }),
    ),
  )
}

describe('HttpClient', () => {
  afterEach(() => vi.unstubAllGlobals())

  it('returns parsed JSON', async () => {
    mockFetch(200, [{ id: 1 }])
    await expect(new HttpClient().get('/api/x')).resolves.toEqual([{ id: 1 }])
  })

  it('returns undefined for 204', async () => {
    mockFetch(204)
    await expect(new HttpClient().delete('/api/x/1')).resolves.toBeUndefined()
  })

  it('throws NotFoundError for 404', async () => {
    mockFetch(404)
    await expect(new HttpClient().delete('/api/x/1')).rejects.toBeInstanceOf(NotFoundError)
  })

  it('uses validation messages from ProblemDetails', async () => {
    mockFetch(400, { title: 'The request is invalid.', errors: { 'items[1].Symbol': ["Unknown symbol 'tank'."] } })

    const error = await new HttpClient().post('/api/objects', []).catch((e: unknown) => e)

    expect(error).toBeInstanceOf(HttpError)
    expect((error as HttpError).status).toBe(400)
    expect((error as HttpError).message).toBe("Unknown symbol 'tank'.")
  })

  it('explains network failures', async () => {
    vi.stubGlobal('fetch', vi.fn().mockRejectedValue(new TypeError('Failed to fetch')))
    await expect(new HttpClient().get('/api/x')).rejects.toThrow('Cannot reach the server')
  })
})
