import { useEffect, useRef, useState } from 'react'

/** Animates a number from the last value shown up to `target`. Jumps straight there when the user prefers reduced motion. */
export function useCountUp(target: number, durationMs = 900): number {
  const [value, setValue] = useState(0)
  const shown = useRef(0)

  useEffect(() => {
    const reduceMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches
    const from = shown.current
    const startedAt = performance.now()
    let frame = 0

    const step = (now: number) => {
      const progress = reduceMotion ? 1 : Math.min((now - startedAt) / durationMs, 1)
      const eased = 1 - Math.pow(1 - progress, 3)

      shown.current = from + (target - from) * eased
      setValue(shown.current)

      if (progress < 1) {
        frame = requestAnimationFrame(step)
      }
    }

    frame = requestAnimationFrame(step)
    return () => cancelAnimationFrame(frame)
  }, [target, durationMs])

  return value
}
