import type { CalculationResult } from '../types'
import { BreakdownCard } from './BreakdownCard'
import { SplitDonut } from './SplitDonut'
import { TakeHomeHero } from './TakeHomeHero'
import { TaxWorking } from './TaxWorking'

export function Results({ result }: { result: CalculationResult }) {
  const { earnings, deductions } = result
  const shareOfGross = (amount: number) => (earnings.grossPay > 0 ? amount / earnings.grossPay : 0)

  return (
    <section className="results" aria-label="Your results">
      <TakeHomeHero result={result} />
      <SplitDonut result={result} index={1} />

      <div className="split">
        <BreakdownCard
          index={2}
          tone="earn"
          title="Earnings"
          subtitle="per month"
          rows={[
            { label: 'Basic Salary', amount: earnings.basic, share: shareOfGross(earnings.basic) },
            { label: 'House Rent Allowance', amount: earnings.houseRentAllowance, share: shareOfGross(earnings.houseRentAllowance) },
            { label: 'Conveyance Allowance', amount: earnings.conveyanceAllowance, share: shareOfGross(earnings.conveyanceAllowance) },
            { label: 'Education Allowance', amount: earnings.educationAllowance, share: shareOfGross(earnings.educationAllowance) },
            { label: 'Other Allowance', amount: earnings.otherAllowance, share: shareOfGross(earnings.otherAllowance) },
          ]}
          totalLabel="Gross pay"
          total={earnings.grossPay}
        />

        <BreakdownCard
          index={3}
          tone="deduct"
          title="Deductions"
          subtitle="per month"
          rows={[
            { label: 'Provident Fund: Employer', amount: deductions.employerPf, dotColor: '--pf-employer' },
            { label: 'Provident Fund: Employee', amount: deductions.employeePf, dotColor: '--pf-employee' },
            { label: 'Provident Fund total', amount: deductions.totalPf, subtotal: true },
            { label: 'Income tax (new regime)', amount: deductions.incomeTax, dotColor: '--tax' },
          ]}
          totalLabel="Total deductions"
          total={deductions.totalDeductions}
        />
      </div>

      <p className="split-note">
        The employer's PF is part of your CTC, but it goes into your PF account, not into your pay.
      </p>

      <TaxWorking tax={result.taxDetails} index={4} />
    </section>
  )
}
