/**
 * Thrown by a gateway when the item to delete no longer exists on the server.
 * The app treats it as "already deleted" rather than as a failure.
 */
export class NotFoundError extends Error {
  constructor(message = 'The item no longer exists.') {
    super(message)
    this.name = 'NotFoundError'
  }
}
