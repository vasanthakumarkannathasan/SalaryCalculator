import type { CSSProperties } from 'react'
import { formatRupees } from '../format'
import type { TaxDetails, TaxSlabLine } from '../types'

function slabLabel(slab: TaxSlabLine): string {
  if (slab.to == null) return `Above ${formatRupees(slab.from)}`
  if (slab.from === 0) return `Up to ${formatRupees(slab.to)}`
  return `${formatRupees(slab.from)} – ${formatRupees(slab.to)}`
}

export function TaxWorking({ tax, index }: { tax: TaxDetails; index: number }) {
  return (
    <details className="card disclosure rise" style={{ '--i': index } as CSSProperties}>
      <summary>How the income tax was calculated</summary>

      <div className="disclosure-body">
        <dl className="steps">
          <div>
            <dt>Annual gross pay (monthly gross × 12)</dt>
            <dd>{formatRupees(tax.annualGrossSalary)}</dd>
          </div>
          <div>
            <dt>Less: standard deduction</dt>
            <dd>−{formatRupees(tax.standardDeduction)}</dd>
          </div>
          <div className="strong">
            <dt>Taxable income</dt>
            <dd>{formatRupees(tax.taxableIncome)}</dd>
          </div>
        </dl>

        {tax.slabs.length > 0 && (
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Slab</th>
                  <th>Rate</th>
                  <th>Income in slab</th>
                  <th>Tax</th>
                </tr>
              </thead>
              <tbody>
                {tax.slabs.map((slab) => (
                  <tr key={slab.from}>
                    <td>{slabLabel(slab)}</td>
                    <td>{slab.ratePercent}%</td>
                    <td>{formatRupees(slab.taxableAmount)}</td>
                    <td>{formatRupees(slab.tax)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}

        <dl className="steps">
          <div>
            <dt>Slab tax</dt>
            <dd>{formatRupees(tax.slabTax)}</dd>
          </div>
          {tax.rebate > 0 && (
            <div>
              <dt>Less: rebate under section 87A</dt>
              <dd>−{formatRupees(tax.rebate)}</dd>
            </div>
          )}
          {tax.surcharge > 0 && (
            <div>
              <dt>Add: surcharge</dt>
              <dd>{formatRupees(tax.surcharge)}</dd>
            </div>
          )}
          <div>
            <dt>Add: health and education cess</dt>
            <dd>{formatRupees(tax.cess)}</dd>
          </div>
          <div className="strong">
            <dt>Annual income tax</dt>
            <dd>{formatRupees(tax.annualTax)}</dd>
          </div>
          <div className="strong">
            <dt>Monthly income tax (annual ÷ 12)</dt>
            <dd>{formatRupees(tax.monthlyTax)}</dd>
          </div>
        </dl>

        <p className="footnote">
          New tax regime: your own PF and allowances such as HRA, conveyance and education get no exemption, so the
          whole gross pay is taxed after the standard deduction.
        </p>
      </div>
    </details>
  )
}
