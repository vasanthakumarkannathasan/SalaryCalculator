import type { CSSProperties } from 'react'
import { formatLakhCrore, formatNumber, formatPercent } from '../format'
import { useCountUp } from '../hooks/useCountUp'
import type { CalculationResult } from '../types'

export function TakeHomeHero({ result }: { result: CalculationResult }) {
  const animated = useCountUp(result.takeHomeMonthly)
  const share = result.fixedCtcMonthly > 0 ? result.takeHomeMonthly / result.fixedCtcMonthly : 0
  const { deductions } = result

  return (
    <section className="card hero rise" style={{ '--i': 0 } as CSSProperties}>
      <p className="hero-label">Your monthly take-home</p>

      <p className="hero-amount" aria-label={`₹${formatNumber(result.takeHomeMonthly)} per month`}>
        <span aria-hidden="true">₹{formatNumber(animated)}</span>
        <small aria-hidden="true">/ month</small>
      </p>

      <div className="hero-badges">
        <span className="badge">{formatPercent(share)} of your fixed CTC</span>
        <span className="badge">about ₹{formatLakhCrore(result.takeHomeAnnual)} a year</span>
      </div>

      <p className="equation">
        <span>₹{formatNumber(result.fixedCtcMonthly)} CTC</span>
        <span className="op">−</span>
        <span>₹{formatNumber(deductions.totalPf)} provident fund</span>
        <span className="op">−</span>
        <span>₹{formatNumber(deductions.incomeTax)} income tax</span>
        <span className="op">=</span>
        <strong>₹{formatNumber(result.takeHomeMonthly)}</strong>
      </p>
    </section>
  )
}
