import { useEffect, useState, type CSSProperties } from 'react'
import { formatNumber, formatPercent } from '../format'
import type { CalculationResult } from '../types'

const SIZE = 200
const STROKE = 28
const RADIUS = (SIZE - STROKE) / 2
const CIRCUMFERENCE = 2 * Math.PI * RADIUS
const GAP = 3

interface Segment {
  label: string
  value: number
  color: string
}

export function SplitDonut({ result, index }: { result: CalculationResult; index: number }) {
  const [drawn, setDrawn] = useState(false)
  const total = result.fixedCtcMonthly
  const { deductions } = result

  useEffect(() => {
    const frame = requestAnimationFrame(() => setDrawn(true))
    return () => cancelAnimationFrame(frame)
  }, [])

  const segments: Segment[] = [
    { label: 'Take-home', value: result.takeHomeMonthly, color: '--take' },
    { label: 'Income tax', value: deductions.incomeTax, color: '--tax' },
    { label: 'Employee PF', value: deductions.employeePf, color: '--pf-employee' },
    { label: 'Employer PF', value: deductions.employerPf, color: '--pf-employer' },
  ]

  const arcs = segments.reduce<{ segment: Segment; length: number; offset: number }[]>((all, segment) => {
    const offset = all.reduce((sum, arc) => sum + arc.length, 0)
    const length = total > 0 ? (segment.value / total) * CIRCUMFERENCE : 0
    return [...all, { segment, length, offset }]
  }, [])

  const takeHomeShare = total > 0 ? result.takeHomeMonthly / total : 0

  return (
    <section className="card donut-card rise" style={{ '--i': index } as CSSProperties}>
      <svg
        className="donut"
        viewBox={`0 0 ${SIZE} ${SIZE}`}
        role="img"
        aria-label={`${formatPercent(takeHomeShare)} of your fixed CTC reaches your bank account`}
      >
        <circle className="donut-track" cx={SIZE / 2} cy={SIZE / 2} r={RADIUS} strokeWidth={STROKE} />
        <g transform={`rotate(-90 ${SIZE / 2} ${SIZE / 2})`}>
          {arcs
            .filter((arc) => arc.length > 0)
            .map((arc) => (
              <circle
                key={arc.segment.label}
                className="donut-seg"
                cx={SIZE / 2}
                cy={SIZE / 2}
                r={RADIUS}
                strokeWidth={STROKE}
                style={{ stroke: `var(${arc.segment.color})` }}
                strokeDasharray={`${drawn ? Math.max(arc.length - GAP, 0) : 0} ${CIRCUMFERENCE}`}
                strokeDashoffset={-arc.offset}
              />
            ))}
        </g>
        <text className="donut-center-value" x="50%" y="50%" textAnchor="middle">
          {Math.round(takeHomeShare * 100)}%
        </text>
        <text className="donut-center-label" x="50%" y="63%" textAnchor="middle">
          take-home
        </text>
      </svg>

      <div className="donut-text">
        <h2>Where your fixed CTC goes</h2>
        <p className="muted">Every month, out of ₹{formatNumber(total)}</p>
        <ul className="legend">
          {segments.map((segment) => (
            <li key={segment.label}>
              <i className="dot" style={{ background: `var(${segment.color})` }} />
              <span>{segment.label}</span>
              <strong>₹{formatNumber(segment.value)}</strong>
              <span className="pct">{formatPercent(total > 0 ? segment.value / total : 0)}</span>
            </li>
          ))}
        </ul>
      </div>
    </section>
  )
}
