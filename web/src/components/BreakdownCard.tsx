import type { CSSProperties } from 'react'
import { formatNumber } from '../format'

export interface BreakdownRow {
  label: string
  amount: number
  /** Name of a CSS colour variable, e.g. "--tax". Draws a coloured dot before the label. */
  dotColor?: string
  /** Fraction of the whole (0 to 1). Draws a thin bar under the row. */
  share?: number
  /** Muted style for a subtotal that sits between normal rows. */
  subtotal?: boolean
}

interface BreakdownCardProps {
  index: number
  tone: 'earn' | 'deduct'
  title: string
  subtitle: string
  rows: BreakdownRow[]
  totalLabel: string
  total: number
}

export function BreakdownCard({ index, tone, title, subtitle, rows, totalLabel, total }: BreakdownCardProps) {
  return (
    <section className="card breakdown rise" style={{ '--i': index } as CSSProperties}>
      <div className="card-head">
        <h2>{title}</h2>
        <span>{subtitle}</span>
      </div>

      <ul className="rows">
        {rows.map((row) => (
          <li key={row.label} className={row.subtotal ? 'row subtotal' : 'row'}>
            <span className="label">
              {row.dotColor && <i className="dot" style={{ background: `var(${row.dotColor})` }} />}
              {row.label}
            </span>
            <span className="amount">₹{formatNumber(row.amount)}</span>
            {row.share !== undefined && (
              <span className="bar" aria-hidden="true">
                <i style={{ width: `${Math.max(row.share * 100, 2)}%` }} />
              </span>
            )}
          </li>
        ))}
      </ul>

      <div className={`total ${tone}`}>
        <span>{totalLabel}</span>
        <span>₹{formatNumber(total)}</span>
      </div>
    </section>
  )
}
