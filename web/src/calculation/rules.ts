// The same rules as src/Salary.Api/appsettings.json and src/Tax.Api/appsettings.json.
// Everything is a whole number, so the arithmetic stays exact. Change a rule here and in those files together.

export interface SalaryRules {
  /** Basic is the monthly total times basicNumerator / basicDenominator (4/9 of the total). */
  basicNumerator: number
  basicDenominator: number
  /** House rent allowance as a percentage of Basic. */
  hraPercentOfBasic: number
  /** Conveyance allowance as a percentage of Basic. */
  conveyancePercentOfBasic: number
  /** Education allowance, a fixed amount per month. */
  educationAllowancePerMonth: number
  /** Provident fund percentage. Employer and employee each pay it on the same PF wage. */
  pfPercent: number
  /** Lowest annual fixed CTC the structure supports. Below it Other Allowance would go negative. */
  minimumFixedCtc: number
  /** Highest annual fixed CTC accepted. */
  maximumFixedCtc: number
}

export interface TaxSlabRule {
  /** Upper limit of the slab, or null for the top slab. */
  upTo: number | null
  ratePercent: number
}

export interface SurchargeRule {
  /** The surcharge applies once taxable income goes above this amount. */
  incomeAbove: number
  ratePercent: number
}

export interface TaxRules {
  /** Standard deduction for salaried employees, per year. */
  standardDeduction: number
  /** Section 87A: no tax up to this taxable income. */
  rebateIncomeLimit: number
  /** Section 87A: largest rebate that can be given. */
  rebateMaximum: number
  /** Health and education cess, in percent of tax plus surcharge. */
  cessPercent: number
  /** Income slabs in ascending order. The last slab has no upper limit. */
  slabs: TaxSlabRule[]
  /** Surcharge bands in ascending order of the income they start above. */
  surcharges: SurchargeRule[]
}

export const salaryRules: SalaryRules = {
  basicNumerator: 4,
  basicDenominator: 9,
  hraPercentOfBasic: 60,
  conveyancePercentOfBasic: 10,
  educationAllowancePerMonth: 6_000,
  pfPercent: 12,
  minimumFixedCtc: 425_000,
  maximumFixedCtc: 1_000_000_000,
}

/** New tax regime, FY 2026-27. */
export const taxRules: TaxRules = {
  standardDeduction: 75_000,
  rebateIncomeLimit: 1_200_000,
  rebateMaximum: 60_000,
  cessPercent: 4,
  slabs: [
    { upTo: 400_000, ratePercent: 0 },
    { upTo: 800_000, ratePercent: 5 },
    { upTo: 1_200_000, ratePercent: 10 },
    { upTo: 1_600_000, ratePercent: 15 },
    { upTo: 2_000_000, ratePercent: 20 },
    { upTo: 2_400_000, ratePercent: 25 },
    { upTo: null, ratePercent: 30 },
  ],
  surcharges: [
    { incomeAbove: 5_000_000, ratePercent: 10 },
    { incomeAbove: 10_000_000, ratePercent: 15 },
    { incomeAbove: 20_000_000, ratePercent: 25 },
  ],
}
