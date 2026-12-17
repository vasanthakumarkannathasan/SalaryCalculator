import { useEffect, useRef, useState } from 'react'
import { calculate, usesGateway } from './calculator'
import { CtcForm } from './components/CtcForm'
import { HowItWorks } from './components/HowItWorks'
import { Results } from './components/Results'
import { parseAmount } from './format'
import type { CalculationResult } from './types'

export default function App() {
  const [digits, setDigits] = useState('')
  const [result, setResult] = useState<CalculationResult | null>(null)
  const [error, setError] = useState<string | null>(null)
  const [loading, setLoading] = useState(false)
  const latestRequest = useRef(0)
  const resultsAnchor = useRef<HTMLDivElement>(null)

  // On small screens the results start below the fold, so bring them into view.
  useEffect(() => {
    const anchor = resultsAnchor.current
    if (!result || !anchor) return

    if (anchor.getBoundingClientRect().top > window.innerHeight * 0.6) {
      const reduceMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches
      anchor.scrollIntoView({ behavior: reduceMotion ? 'auto' : 'smooth', block: 'start' })
    }
  }, [result])

  async function handleSubmit() {
    const amount = parseAmount(digits)
    if (amount <= 0) {
      setResult(null)
      setError('Enter your annual fixed CTC to see your take-home.')
      return
    }

    const requestId = ++latestRequest.current
    setLoading(true)
    setError(null)

    try {
      const data = await calculate(amount)
      if (requestId === latestRequest.current) setResult(data)
    } catch (failure) {
      if (requestId === latestRequest.current) {
        setResult(null)
        setError(failure instanceof Error ? failure.message : 'Something went wrong. Please try again.')
      }
    } finally {
      if (requestId === latestRequest.current) setLoading(false)
    }
  }

  return (
    <div className="page">
      <header className="banner">
        <div className="banner-inner">
          <div className="brand">
            <span className="logo" aria-hidden="true">
              ₹
            </span>
            <span>Salary Calculator</span>
          </div>
          <h1>Know your real take-home</h1>
          <p>
            Enter your fixed CTC. We split it into salary components, provident fund and income tax, and show what
            reaches your bank account every month.
          </p>
          <div className="tags">
            <span className="tag">India</span>
            <span className="tag">New tax regime · FY 2026-27</span>
            <span className="tag">Fixed pay only</span>
            {!usesGateway && <span className="tag">Runs in your browser</span>}
          </div>
        </div>
      </header>

      <main className="container">
        <CtcForm digits={digits} loading={loading} onDigitsChange={setDigits} onSubmit={handleSubmit} />

        {error && (
          <div className="alert" role="alert">
            <span aria-hidden="true">⚠</span>
            <span>{error}</span>
          </div>
        )}

        <div ref={resultsAnchor} className="results-anchor">
          {result && <Results result={result} />}
        </div>

        <HowItWorks />
      </main>

      <footer className="footer">
        {!usesGateway && <p>Everything is calculated in your browser. Nothing you type is sent anywhere.</p>}
        <p>
          Estimates for a full year with the same pay each month, no Professional Tax and no other income. Payroll
          rounding can differ by a few rupees.
        </p>
      </footer>
    </div>
  )
}
