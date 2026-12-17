/**
 * Divides two whole numbers and rounds to the nearest whole number, halves going up.
 *
 * It only uses whole-number operations, so it matches the exact decimal arithmetic of the C# services.
 * Math.round(a / b) on floating point can land on the wrong side of an exact half.
 */
export function divRound(numerator: number, denominator: number): number {
  const doubled = 2 * numerator + denominator
  const divisor = 2 * denominator
  return (doubled - (doubled % divisor)) / divisor
}
