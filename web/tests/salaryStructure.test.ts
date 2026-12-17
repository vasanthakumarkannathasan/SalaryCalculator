import assert from 'node:assert/strict'
import { describe, it } from 'node:test'
import { InvalidCtcError } from '../src/calculation/errors.ts'
import { salaryRules } from '../src/calculation/rules.ts'
import { calculateSalaryStructure } from '../src/calculation/salaryStructure.ts'

// The same cases as SalaryStructureCalculatorTests in the C# tests.
// fixed CTC, monthly total, basic, HRA, conveyance, other, gross pay, PF
const cases = [
  [2_200_000, 183_333, 81_481, 48_889, 8_148, 25_283, 169_801, 13_532],
  [1_800_000, 150_000, 66_667, 40_000, 6_667, 19_595, 138_929, 11_071],
  [600_000, 50_000, 22_222, 13_333, 2_222, 2_532, 46_309, 3_691],
  [1_500_000, 125_000, 55_556, 33_334, 5_556, 15_328, 115_774, 9_226],
  [3_000_000, 250_000, 111_111, 66_667, 11_111, 36_659, 231_548, 18_452],
  [6_000_000, 500_000, 222_222, 133_333, 22_222, 79_318, 463_095, 36_905],
] as const

describe('salary structure', () => {
  for (const [fixedCtc, monthlyTotal, basic, hra, conveyance, other, grossPay, pf] of cases) {
    it(`splits a fixed CTC of ${fixedCtc}`, () => {
      const result = calculateSalaryStructure(fixedCtc)

      assert.equal(result.monthlyTotal, monthlyTotal)
      assert.equal(result.basic, basic)
      assert.equal(result.houseRentAllowance, hra)
      assert.equal(result.conveyanceAllowance, conveyance)
      assert.equal(result.educationAllowance, 6000)
      assert.equal(result.otherAllowance, other)
      assert.equal(result.grossPay, grossPay)
      assert.equal(result.employerPf, pf)
      assert.equal(result.employeePf, pf)
    })
  }

  it('makes PF 12% of basic plus education plus other allowance', () => {
    const result = calculateSalaryStructure(2_200_000)
    const pfWage = result.basic + result.educationAllowance + result.otherAllowance

    assert.equal(Math.round(pfWage * 0.12), result.employerPf)
  })

  it('keeps the parts adding up, with Other Allowance never negative, from the minimum CTC upwards', () => {
    for (let fixedCtc = salaryRules.minimumFixedCtc; fixedCtc <= 1_200_000; fixedCtc++) {
      const result = calculateSalaryStructure(fixedCtc)

      if (result.otherAllowance < 0 || result.grossPay + result.employerPf !== result.monthlyTotal) {
        assert.fail(`The structure is inconsistent for a fixed CTC of ${fixedCtc}.`)
      }
    }
  })

  it('keeps the parts adding up for larger salaries', () => {
    for (let fixedCtc = 1_200_000; fixedCtc <= 100_000_000; fixedCtc += 9_973) {
      const result = calculateSalaryStructure(fixedCtc)

      if (result.otherAllowance < 0 || result.grossPay + result.employerPf !== result.monthlyTotal) {
        assert.fail(`The structure is inconsistent for a fixed CTC of ${fixedCtc}.`)
      }
    }
  })

  it('rejects an empty, zero or negative amount', () => {
    for (const amount of [0, -1, Number.NaN]) {
      assert.throws(
        () => calculateSalaryStructure(amount),
        (error) => error instanceof InvalidCtcError && error.message === 'Enter your annual fixed CTC.',
      )
    }
  })

  it('rejects an amount below the minimum with an Indian-formatted message', () => {
    assert.throws(
      () => calculateSalaryStructure(424_999),
      (error) => error instanceof InvalidCtcError && error.message.includes('₹4,25,000'),
    )
  })

  it('accepts the minimum amount', () => {
    assert.doesNotThrow(() => calculateSalaryStructure(425_000))
  })

  it('rejects an amount above the maximum', () => {
    assert.throws(
      () => calculateSalaryStructure(1_000_000_001),
      (error) => error instanceof InvalidCtcError && error.message.includes('₹1,00,00,00,000'),
    )
  })

  it('rejects amounts that are not whole rupees', () => {
    assert.throws(() => calculateSalaryStructure(2_200_000.5), InvalidCtcError)
  })
})
