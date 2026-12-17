export interface TaxSlabLine {
  from: number
  to?: number | null
  ratePercent: number
  taxableAmount: number
  tax: number
}

export interface TaxDetails {
  annualGrossSalary: number
  standardDeduction: number
  taxableIncome: number
  slabs: TaxSlabLine[]
  slabTax: number
  rebate: number
  surcharge: number
  cess: number
  annualTax: number
  monthlyTax: number
}

export interface Earnings {
  basic: number
  houseRentAllowance: number
  conveyanceAllowance: number
  educationAllowance: number
  otherAllowance: number
  grossPay: number
}

export interface Deductions {
  employerPf: number
  employeePf: number
  totalPf: number
  incomeTax: number
  totalDeductions: number
}

/** What the gateway returns for one fixed CTC. Every amount is in rupees. */
export interface CalculationResult {
  fixedCtcAnnual: number
  fixedCtcMonthly: number
  earnings: Earnings
  deductions: Deductions
  takeHomeMonthly: number
  takeHomeAnnual: number
  taxDetails: TaxDetails
}
