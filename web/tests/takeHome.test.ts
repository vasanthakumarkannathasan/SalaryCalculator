import assert from 'node:assert/strict'
import { describe, it } from 'node:test'
import { calculateTakeHome } from '../src/calculation/takeHome.ts'

// The same take-home figures as CalculationServiceTests in the C# tests.
// fixed CTC, monthly take-home
const cases = [
  [2_200_000, 139_584],
  [1_800_000, 117_560],
  [600_000, 42_618],
  [1_500_000, 99_862],
  [3_000_000, 179_203],
  [6_000_000, 309_441],
] as const

describe('take-home', () => {
  for (const [fixedCtc, expectedTakeHome] of cases) {
    it(`gives a monthly take-home of ${expectedTakeHome} for a fixed CTC of ${fixedCtc}`, () => {
      const result = calculateTakeHome(fixedCtc)

      assert.equal(result.takeHomeMonthly, expectedTakeHome)
      assert.equal(result.fixedCtcMonthly - result.deductions.totalDeductions, result.takeHomeMonthly)
      assert.equal(result.takeHomeAnnual, expectedTakeHome * 12)
    })
  }

  it('shows the 22 lakh example the way the page does', () => {
    const result = calculateTakeHome(2_200_000)

    assert.equal(result.fixedCtcAnnual, 2_200_000)
    assert.equal(result.fixedCtcMonthly, 183_333)
    assert.equal(result.earnings.grossPay, 169_801)
    assert.equal(result.deductions.totalPf, 27_064)
    assert.equal(result.deductions.incomeTax, 16_685)
    assert.equal(result.deductions.totalDeductions, 43_749)
    assert.equal(result.taxDetails.annualGrossSalary, 169_801 * 12)
    assert.equal(result.taxDetails.annualTax, 200_223)
  })
})
