import type { TaxDetails, TaxSlabLine } from '../types.ts'
import { divRound } from './money.ts'
import { taxRules, type TaxRules } from './rules.ts'

const MONTHS_PER_YEAR = 12

/** Tax for each slab that the taxable income reaches into. */
function slabLines(taxableIncome: number, rules: TaxRules): TaxSlabLine[] {
  const lines: TaxSlabLine[] = []
  let lower = 0

  for (const slab of rules.slabs) {
    const upper = slab.upTo ?? Number.POSITIVE_INFINITY
    const amountInSlab = Math.min(taxableIncome, upper) - lower

    if (amountInSlab > 0) {
      lines.push({
        from: lower,
        to: slab.upTo,
        ratePercent: slab.ratePercent,
        taxableAmount: amountInSlab,
        tax: divRound(amountInSlab * slab.ratePercent, 100),
      })
    }

    if (taxableIncome <= upper) break
    lower = upper
  }

  return lines
}

const totalTax = (lines: TaxSlabLine[]): number => lines.reduce((sum, line) => sum + line.tax, 0)

/** Section 87A rebate. Just above the income limit it turns into marginal relief, so tax never rises faster than income. */
function rebate(taxableIncome: number, slabTax: number, rules: TaxRules): number {
  if (taxableIncome <= rules.rebateIncomeLimit) {
    return Math.min(slabTax, rules.rebateMaximum)
  }

  const incomeAboveLimit = taxableIncome - rules.rebateIncomeLimit
  return slabTax > incomeAboveLimit ? slabTax - incomeAboveLimit : 0
}

/** The surcharge rate for an income. An income exactly on a threshold still belongs to the lower band. */
function surchargeRateAt(income: number, rules: TaxRules): number {
  let rate = 0
  for (const band of rules.surcharges) {
    if (income > band.incomeAbove) rate = band.ratePercent
  }
  return rate
}

/** Surcharge with marginal relief at each threshold. It works in hundredths of a rupee so the percentages stay exact. */
function surcharge(taxableIncome: number, taxAfterRebate: number, rules: TaxRules): number {
  let taxWithSurchargeHundredths = taxAfterRebate * (100 + surchargeRateAt(taxableIncome, rules))

  for (const { incomeAbove: threshold } of rules.surcharges) {
    if (taxableIncome > threshold) {
      // Tax plus surcharge may not exceed the tax at the threshold plus the income earned above it.
      const taxAtThreshold = totalTax(slabLines(threshold, rules))
      const capHundredths =
        taxAtThreshold * (100 + surchargeRateAt(threshold, rules)) + (taxableIncome - threshold) * 100
      taxWithSurchargeHundredths = Math.min(taxWithSurchargeHundredths, capHundredths)
    }
  }

  return divRound(taxWithSurchargeHundredths - taxAfterRebate * 100, 100)
}

/** New-regime income tax for an annual gross salary, with the full working. */
export function calculateIncomeTax(annualGrossSalary: number, rules: TaxRules = taxRules): TaxDetails {
  const taxableIncome = Math.max(0, annualGrossSalary - rules.standardDeduction)
  const slabs = slabLines(taxableIncome, rules)
  const slabTax = totalTax(slabs)

  const rebateAmount = rebate(taxableIncome, slabTax, rules)
  const taxAfterRebate = slabTax - rebateAmount
  const surchargeAmount = surcharge(taxableIncome, taxAfterRebate, rules)

  const taxBeforeCess = taxAfterRebate + surchargeAmount
  const cess = divRound(taxBeforeCess * rules.cessPercent, 100)
  const annualTax = taxBeforeCess + cess

  return {
    annualGrossSalary,
    standardDeduction: rules.standardDeduction,
    taxableIncome,
    slabs,
    slabTax,
    rebate: rebateAmount,
    surcharge: surchargeAmount,
    cess,
    annualTax,
    monthlyTax: divRound(annualTax, MONTHS_PER_YEAR),
  }
}
