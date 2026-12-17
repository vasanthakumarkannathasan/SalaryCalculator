/** Thrown when the fixed CTC cannot be used. The message is written for the user and is safe to show. */
export class InvalidCtcError extends Error {
  constructor(message: string) {
    super(message)
    this.name = 'InvalidCtcError'
  }
}
