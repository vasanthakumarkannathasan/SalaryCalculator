import type { CalculationResult } from './types'

interface ProblemResponse {
  title?: string
  detail?: string
  errors?: Record<string, string[]>
}

/** Sends the fixed CTC to the gateway. Resolves with the result, or rejects with an Error whose message is safe to show. */
export async function calculate(fixedCtc: number): Promise<CalculationResult> {
  let response: Response

  try {
    response = await fetch('/api/calculate', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ fixedCtc }),
    })
  } catch {
    throw new Error('Could not reach the calculator. Make sure the services are running, then try again.')
  }

  if (response.ok) {
    return (await response.json()) as CalculationResult
  }

  throw new Error(await readProblem(response))
}

async function readProblem(response: Response): Promise<string> {
  try {
    const problem = (await response.json()) as ProblemResponse
    const firstFieldError = problem.errors ? Object.values(problem.errors).flat()[0] : undefined
    return firstFieldError ?? problem.detail ?? problem.title ?? 'Something went wrong. Please try again.'
  } catch {
    return response.status >= 500
      ? 'The calculator is not reachable right now. Please try again in a moment.'
      : 'Something went wrong. Please try again.'
  }
}
