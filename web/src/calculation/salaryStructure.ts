import { formatRupees } from '../format.ts'
import { InvalidCtcError } from './errors.ts'
import { divRound } from './money.ts'
import { salaryRules, type SalaryRules } from './rules.ts'

const MONTHS_PER_YEAR = 12

/** Monthly salary structure for a fixed annual CTC. Every amount is in rupees per month. */
export interface SalaryStructure {
  fixedCtc: number
  /** Fixed CTC divided by 12 (gross pay plus the employer's PF). */
  monthlyTotal: number
  basic: number
  houseRentAllowance: number
  conveyanceAllowance: number
  educationAllowance: number
  /** Balancing allowance that makes the parts add up to the monthly total. */
  otherAllowance: number
  /** Basic, HRA, conveyance, education and other allowance added together. */
  grossPay: number
  /** Provident fund the employer pays on top of gross pay. */
  employerPf: number
  /** Provident fund deducted from the employee's gross pay. */
  employeePf: number
}

/** Throws an InvalidCtcError with a message for the user when the amount cannot be used. */
export function validateFixedCtc(fixedCtc: number, rules: SalaryRules = salaryRules): void {
  if (!Number.isFinite(fixedCtc) || fixedCtc <= 0) {
    throw new InvalidCtcError('Enter your annual fixed CTC.')
  }
  if (!Number.isInteger(fixedCtc)) {
    throw new InvalidCtcError('Enter the amount in whole rupees.')
  }
  if (fixedCtc < rules.minimumFixedCtc) {
    throw new InvalidCtcError(
      `Fixed CTC must be at least ${formatRupees(rules.minimumFixedCtc)} a year for this salary structure.`,
    )
  }
  if (fixedCtc > rules.maximumFixedCtc) {
    throw new InvalidCtcError(`Fixed CTC must not be more than ${formatRupees(rules.maximumFixedCtc)} a year.`)
  }
}

/**
 * Employer PF, which is the same amount as the employee PF.
 * Total = HRA + conveyance + PF wage + PF, and PF = rate x PF wage,
 * so PF = rate x (total - HRA - conveyance) / (1 + rate).
 */
export function providentFund(monthlyTotal: number, houseRent: number, conveyance: number, pfPercent: number): number {
  return divRound(pfPercent * (monthlyTotal - houseRent - conveyance), 100 + pfPercent)
}

export function calculateSalaryStructure(fixedCtc: number, rules: SalaryRules = salaryRules): SalaryStructure {
  validateFixedCtc(fixedCtc, rules)

  const monthlyTotal = divRound(fixedCtc, MONTHS_PER_YEAR)
  const basic = divRound(monthlyTotal * rules.basicNumerator, rules.basicDenominator)
  const houseRentAllowance = divRound(basic * rules.hraPercentOfBasic, 100)
  const conveyanceAllowance = divRound(basic * rules.conveyancePercentOfBasic, 100)
  const educationAllowance = rules.educationAllowancePerMonth
  const employerPf = providentFund(monthlyTotal, houseRentAllowance, conveyanceAllowance, rules.pfPercent)

  // Other Allowance is the balancing figure, so the parts always add up to the monthly total.
  const otherAllowance =
    monthlyTotal - basic - houseRentAllowance - conveyanceAllowance - educationAllowance - employerPf
  if (otherAllowance < 0) {
    throw new Error(`Other Allowance came out negative for a fixed CTC of ${fixedCtc}. Check minimumFixedCtc in the rules.`)
  }

  return {
    fixedCtc,
    monthlyTotal,
    basic,
    houseRentAllowance,
    conveyanceAllowance,
    educationAllowance,
    otherAllowance,
    grossPay: basic + houseRentAllowance + conveyanceAllowance + educationAllowance + otherAllowance,
    employerPf,
    employeePf: employerPf,
  }
}
