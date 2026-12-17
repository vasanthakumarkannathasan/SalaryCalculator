export function HowItWorks() {
  return (
    <details className="card disclosure">
      <summary>How your salary is split</summary>

      <div className="disclosure-body">
        <ol className="rules">
          <li>
            <strong>Monthly total</strong> = fixed CTC ÷ 12.
          </li>
          <li>
            <strong>Basic</strong> = 4/9 of the monthly total. <strong>HRA</strong> = 60% of Basic.{' '}
            <strong>Conveyance</strong> = 10% of Basic. <strong>Education</strong> = ₹6,000.
          </li>
          <li>
            <strong>Provident fund</strong>: PF wage = (monthly total − HRA − conveyance) ÷ 1.12. Employer PF and
            employee PF are each 12% of the PF wage.
          </li>
          <li>
            <strong>Other allowance</strong> = PF wage − Basic − Education, so everything adds up to the monthly total.
          </li>
          <li>
            <strong>Income tax</strong>: new regime slabs for FY 2026-27 on the annual gross pay less the ₹75,000
            standard deduction, no tax up to ₹12 lakh taxable income, plus 4% cess, spread over 12 months.
          </li>
          <li>
            <strong>Take-home</strong> = gross pay − employee PF − monthly income tax.
          </li>
        </ol>
      </div>
    </details>
  )
}
