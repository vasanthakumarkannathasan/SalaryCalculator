import { calculate as calculateWithGateway } from './api'
import { calculateTakeHome } from './calculation/index.ts'
import type { CalculationResult } from './types'

/**
 * The default page works everything out in the browser, so it can be hosted as plain static files.
 * `npm run build:api` builds the other version, which sends the fixed CTC to the C# gateway instead.
 */
export const usesGateway = import.meta.env.MODE === 'api'

/** Resolves with the result, or rejects with an Error whose message is safe to show. */
export async function calculate(fixedCtc: number): Promise<CalculationResult> {
  return usesGateway ? calculateWithGateway(fixedCtc) : calculateTakeHome(fixedCtc)
}
