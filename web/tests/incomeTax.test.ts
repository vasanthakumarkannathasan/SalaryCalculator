import assert from 'node:assert/strict'
import { describe, it } from 'node:test'
import { calculateIncomeTax } from '../src/calculation/incomeTax.ts'

// The same cases as NewRegimeTaxCalculatorTests in the C# tests.
// annual gross, taxable income, slab tax, rebate, surcharge, cess, annual tax, monthly tax
const workedExamples = [
  [2_037_612, 1_962_612, 192_522, 0, 0, 7_701, 200_223, 16_685], // fixed CTC 22,00,000
  [1_667_148, 1_592_148, 118_822, 0, 0, 4_753, 123_575, 10_298], // fixed CTC 18,00,000
  [555_708, 480_708, 4_035, 4_035, 0, 0, 0, 0], // fixed CTC 6,00,000: the rebate makes it tax free
  [1_389_288, 1_314_288, 77_143, 0, 0, 3_086, 80_229, 6_686], // fixed CTC 15,00,000
  [2_778_576, 2_703_576, 391_073, 0, 0, 15_643, 406_716, 33_893], // fixed CTC 30,00,000
  [5_557_140, 5_482_140, 1_224_642, 0, 122_464, 53_884, 1_400_990, 116_749], // fixed CTC 60,00,000: surcharge applies
] as const

// annual gross, slab tax, surcharge, annual tax
const surchargeCases = [
  [5_075_000, 1_080_000, 0, 1_123_200], // taxable exactly 50,00,000: no surcharge yet
  [5_175_000, 1_110_000, 70_000, 1_227_200], // 51,00,000: surcharge capped by marginal relief
  [10_075_000, 2_580_000, 258_000, 2_951_520], // 1,00,00,000: 10% surcharge
  [10_175_000, 2_610_000, 328_000, 3_055_520], // 1,01,00,000: 15% surcharge capped by marginal relief
] as const

describe('new regime income tax', () => {
  for (const [gross, taxable, slabTax, rebate, surcharge, cess, annualTax, monthlyTax] of workedExamples) {
    it(`works out the tax for an annual gross of ${gross}`, () => {
      const result = calculateIncomeTax(gross)

      assert.equal(result.standardDeduction, 75_000)
      assert.equal(result.taxableIncome, taxable)
      assert.equal(result.slabTax, slabTax)
      assert.equal(result.rebate, rebate)
      assert.equal(result.surcharge, surcharge)
      assert.equal(result.cess, cess)
      assert.equal(result.annualTax, annualTax)
      assert.equal(result.monthlyTax, monthlyTax)
    })
  }

  it('lists the slabs the income reaches into', () => {
    const result = calculateIncomeTax(2_037_612)

    assert.deepEqual(result.slabs.map((slab) => slab.tax), [0, 20_000, 40_000, 60_000, 72_522])
    assert.deepEqual(result.slabs.map((slab) => slab.ratePercent), [0, 5, 10, 15, 20])
    assert.equal(result.slabs.reduce((sum, slab) => sum + slab.taxableAmount, 0), 1_962_612)
    assert.equal(result.slabs.at(-1)?.from, 1_600_000)
    assert.equal(result.slabs.at(-1)?.to, 2_000_000)
  })

  it('gives the top slab no upper limit', () => {
    const result = calculateIncomeTax(2_778_576)

    assert.equal(result.slabs.at(-1)?.to, null)
    assert.equal(result.slabs.at(-1)?.ratePercent, 30)
  })

  it('charges no tax on small incomes', () => {
    for (const gross of [0, 75_000, 400_000, 1_000_000]) {
      const result = calculateIncomeTax(gross)

      assert.equal(result.annualTax, 0)
      assert.equal(result.monthlyTax, 0)
    }
  })

  it('makes a gross pay of 12.75 lakh tax free because of the rebate', () => {
    const result = calculateIncomeTax(1_275_000)

    assert.equal(result.taxableIncome, 1_200_000)
    assert.equal(result.slabTax, 60_000)
    assert.equal(result.rebate, 60_000)
    assert.equal(result.annualTax, 0)
  })

  it('limits the tax to the income above the rebate limit (marginal relief)', () => {
    // Taxable income 12,50,000: slab tax 67,500, but only 50,000 is above the 12,00,000 limit.
    const result = calculateIncomeTax(1_325_000)

    assert.equal(result.slabTax, 67_500)
    assert.equal(result.rebate, 17_500)
    assert.equal(result.cess, 2_000)
    assert.equal(result.annualTax, 52_000)
    assert.equal(result.monthlyTax, 4_333)
  })

  for (const [gross, slabTax, surcharge, annualTax] of surchargeCases) {
    it(`applies surcharge with marginal relief for an annual gross of ${gross}`, () => {
      const result = calculateIncomeTax(gross)

      assert.equal(result.slabTax, slabTax)
      assert.equal(result.surcharge, surcharge)
      assert.equal(result.annualTax, annualTax)
    })
  }

  it('adds the components up to the annual tax', () => {
    for (let gross = 0; gross <= 12_000_000; gross += 7_919) {
      const result = calculateIncomeTax(gross)

      if (result.slabTax - result.rebate + result.surcharge + result.cess !== result.annualTax || result.annualTax < 0) {
        assert.fail(`The tax components do not add up for an annual gross of ${gross}.`)
      }
    }
  })
})
