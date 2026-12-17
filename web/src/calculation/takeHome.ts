import type { CalculationResult } from '../types.ts'
import { calculateIncomeTax } from './incomeTax.ts'
import { salaryRules, taxRules, type SalaryRules, type TaxRules } from './rules.ts'
import { calculateSalaryStructure } from './salaryStructure.ts'

const MONTHS_PER_YEAR = 12

/** Fixed CTC to monthly take-home: the salary split, the provident fund and the new-regime income tax. */
export function calculateTakeHome(
  fixedCtc: number,
  salary: SalaryRules = salaryRules,
  tax: TaxRules = taxRules,
): CalculationResult {
  const structure = calculateSalaryStructure(fixedCtc, salary)
  const taxDetails = calculateIncomeTax(structure.grossPay * MONTHS_PER_YEAR, tax)

  const totalPf = structure.employerPf + structure.employeePf
  const takeHomeMonthly = structure.grossPay - structure.employeePf - taxDetails.monthlyTax

  return {
    fixedCtcAnnual: structure.fixedCtc,
    fixedCtcMonthly: structure.monthlyTotal,
    earnings: {
      basic: structure.basic,
      houseRentAllowance: structure.houseRentAllowance,
      conveyanceAllowance: structure.conveyanceAllowance,
      educationAllowance: structure.educationAllowance,
      otherAllowance: structure.otherAllowance,
      grossPay: structure.grossPay,
    },
    deductions: {
      employerPf: structure.employerPf,
      employeePf: structure.employeePf,
      totalPf,
      incomeTax: taxDetails.monthlyTax,
      totalDeductions: totalPf + taxDetails.monthlyTax,
    },
    takeHomeMonthly,
    takeHomeAnnual: takeHomeMonthly * MONTHS_PER_YEAR,
    taxDetails,
  }
}
