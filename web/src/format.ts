const indianNumber = new Intl.NumberFormat('en-IN', { maximumFractionDigits: 0 })

/** 1234567 -> "12,34,567" (Indian digit grouping). */
export const formatNumber = (value: number): string => indianNumber.format(Math.round(value))

/** 1234567 -> "₹12,34,567". */
export const formatRupees = (value: number): string => `₹${formatNumber(value)}`

/** 2200000 -> "22 lakh", 25000000 -> "2.5 crore". */
export function formatLakhCrore(value: number): string {
  const trim = (n: number) => n.toFixed(2).replace(/\.?0+$/, '')

  if (value >= 10_000_000) return `${trim(value / 10_000_000)} crore`
  if (value >= 100_000) return `${trim(value / 100_000)} lakh`
  return formatNumber(value)
}

/** 0.784 -> "78.4%". */
export const formatPercent = (fraction: number, digits = 1): string => `${(fraction * 100).toFixed(digits)}%`

/** Keeps only the digits of whatever was typed or pasted. */
export const parseAmount = (text: string): number => Number(text.replace(/\D/g, '')) || 0
