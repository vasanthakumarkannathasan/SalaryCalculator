import { useId } from 'react'
import { formatLakhCrore, formatNumber, parseAmount } from '../format'

const EXAMPLE_LAKHS = [10, 15, 18, 22, 30]

interface CtcFormProps {
  /** The digits typed so far, without any formatting. */
  digits: string
  loading: boolean
  onDigitsChange: (digits: string) => void
  onSubmit: () => void
}

export function CtcForm({ digits, loading, onDigitsChange, onSubmit }: CtcFormProps) {
  const inputId = useId()
  const amount = parseAmount(digits)

  return (
    <form
      className="card input-card"
      onSubmit={(event) => {
        event.preventDefault()
        onSubmit()
      }}
    >
      <label className="field-label" htmlFor={inputId}>
        Fixed CTC <span>per year, without variable pay</span>
      </label>

      <div className="amount-field">
        <span className="currency" aria-hidden="true">
          ₹
        </span>
        <input
          id={inputId}
          inputMode="numeric"
          autoComplete="off"
          placeholder="22,00,000"
          value={amount > 0 ? formatNumber(amount) : ''}
          onChange={(event) => onDigitsChange(event.target.value.replace(/\D/g, '').slice(0, 10))}
        />
      </div>

      <p className="hint" aria-live="polite">
        {amount > 0
          ? `₹${formatLakhCrore(amount)} a year · ₹${formatNumber(amount / 12)} a month`
          : 'Type your annual fixed salary, or pick an example below.'}
      </p>

      <div className="chips" role="group" aria-label="Example amounts">
        {EXAMPLE_LAKHS.map((lakhs) => {
          const value = lakhs * 100_000
          return (
            <button
              key={lakhs}
              type="button"
              className="chip"
              aria-pressed={amount === value}
              onClick={() => onDigitsChange(String(value))}
            >
              ₹{lakhs} lakh
            </button>
          )
        })}
      </div>

      <button className="primary" type="submit" disabled={loading}>
        {loading ? (
          <>
            <span className="spinner" aria-hidden="true" />
            Calculating…
          </>
        ) : (
          'Calculate take-home'
        )}
      </button>
    </form>
  )
}
