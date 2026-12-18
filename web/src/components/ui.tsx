import type { ReactNode, InputHTMLAttributes } from 'react'
import { NavLink, useNavigate } from 'react-router-dom'
import { member, formatEgp } from '../mock/data'

/* ------------------------------------------------------------------ brand */

export function Logo({ size = 26 }: { size?: number }) {
  return (
    <span
      className="inline-flex items-center justify-center rounded-[7px] bg-navy"
      style={{ width: size, height: size }}
    >
      <svg viewBox="0 0 24 24" width={size * 0.74} height={size * 0.74} aria-hidden>
        <path d="M2.6 16.6c4.2 2.2 8.9-.6 11-4.8 1.5-3 3.6-5.6 7.3-6.4-1.6 3.4-1.7 7.4-4.6 10.2-3.1 3.1-8.4 4-13.7 1z" fill="#E8D1B5" />
        <circle cx="18.6" cy="5.6" r="2.3" fill="#89C2D9" />
      </svg>
    </span>
  )
}

export function Wordmark({ subtitle }: { subtitle?: string }) {
  return (
    <div className="flex items-center gap-2">
      <Logo />
      <div className="leading-none">
        <div className="text-[17px] font-extrabold tracking-tight text-navy">NileWings</div>
        {subtitle && (
          <div className="mt-[3px] text-[8.5px] font-semibold uppercase tracking-wide2 text-ink-muted">{subtitle}</div>
        )}
      </div>
    </div>
  )
}

/* -------------------------------------------------------------------- nav */

const defaultNav = [
  { to: '/', label: 'Book Flight' },
  { to: '/account/trips', label: 'My Trips' },
  { to: '/loyalty/rewards-ledger', label: 'Loyalty Rewards' },
  { to: '/account/profile', label: 'Profile' },
]

export function PublicNav({ active, items = defaultNav }: { active?: string; items?: { to: string; label: string }[] }) {
  const navigate = useNavigate()
  return (
    <header className="border-b border-line bg-white">
      <div className="mx-auto flex h-[58px] max-w-[1180px] items-center gap-8 px-6">
        <NavLink to="/" className="shrink-0">
          <Wordmark />
        </NavLink>
        <nav className="flex items-center gap-7">
          {items.map((item) => {
            const isActive = active === item.label
            return (
              <NavLink
                key={item.to}
                to={item.to}
                className={`relative py-[19px] text-[12.5px] font-semibold transition-colors ${
                  isActive ? 'text-navy' : 'text-ink-muted hover:text-navy'
                }`}
              >
                {item.label}
                {isActive && <span className="absolute inset-x-0 bottom-0 h-[2.5px] rounded-t bg-navy" />}
              </NavLink>
            )
          })}
        </nav>
        <div className="ml-auto flex items-center gap-3">
          <button
            onClick={() => navigate('/auth/signin')}
            className="rounded-md bg-sand-soft px-3 py-[7px] text-[12px] font-bold text-navy hover:bg-sand"
          >
            {member.name} • {formatEgp(member.points)} pts
          </button>
        </div>
      </div>
    </header>
  )
}

export function AdminNav({ active }: { active?: string }) {
  const items = ['Overview', 'Fleet & Schedules', 'Pricing Rules', 'Loyalty Audit']
  return (
    <header className="border-b border-line bg-white">
      <div className="mx-auto flex h-[58px] max-w-[1180px] items-center gap-7 px-6">
        <div className="flex items-center gap-2">
          <Logo />
          <div className="text-[15px] font-extrabold tracking-tight text-navy">NileWings Ops Control</div>
        </div>
        <nav className="flex items-center gap-6">
          {items.map((label) => {
            const isActive = label === active
            return (
              <span
                key={label}
                className={`relative py-[19px] text-[12.5px] font-semibold ${
                  isActive ? 'text-navy' : 'text-ink-muted'
                }`}
              >
                {label}
                {isActive && <span className="absolute inset-x-0 bottom-0 h-[2.5px] rounded-t bg-navy" />}
              </span>
            )
          })}
        </nav>
        <span className="ml-auto rounded-md bg-navy px-3 py-[7px] text-[12px] font-semibold text-white">
          Ops Manager
        </span>
      </div>
    </header>
  )
}

/* ---------------------------------------------------------------- surface */

export function Page({ children, className = '' }: { children: ReactNode; className?: string }) {
  return <div className={`mx-auto max-w-[1180px] px-6 py-6 ${className}`}>{children}</div>
}

export function Card({ children, className = '' }: { children: ReactNode; className?: string }) {
  return <div className={`rounded-lg border border-line bg-white shadow-card ${className}`}>{children}</div>
}

export function CreamPanel({ children, className = '' }: { children: ReactNode; className?: string }) {
  return <div className={`rounded-lg border border-sand-line bg-sand-soft ${className}`}>{children}</div>
}

export function CardTitle({ children, className = '' }: { children: ReactNode; className?: string }) {
  return <h2 className={`text-[14.5px] font-bold text-navy ${className}`}>{children}</h2>
}

export function Label({ children, className = '' }: { children: ReactNode; className?: string }) {
  return <div className={`lbl ${className}`}>{children}</div>
}

/* ----------------------------------------------------------------- forms */

export function TextField({
  label,
  value,
  onChange,
  placeholder,
  type = 'text',
  trailing,
  className = '',
  ...rest
}: {
  label?: string
  value: string
  onChange?: (v: string) => void
  placeholder?: string
  type?: string
  trailing?: ReactNode
  className?: string
} & Omit<InputHTMLAttributes<HTMLInputElement>, 'value' | 'onChange'>) {
  return (
    <div className={className}>
      {(label || trailing) && (
        <div className="mb-[6px] flex items-end justify-between">
          {label && <Label>{label}</Label>}
          {trailing}
        </div>
      )}
      <input
        className="field-input"
        type={type}
        value={value}
        placeholder={placeholder}
        onChange={(e) => onChange?.(e.target.value)}
        {...rest}
      />
    </div>
  )
}

export function DisplayField({ label, value, sub }: { label: string; value: string; sub?: string }) {
  return (
    <div className="rounded-md border border-line bg-white px-3 py-[9px]">
      <Label className="mb-[5px]">{label}</Label>
      <div className="text-[13px] font-bold text-navy">{value}</div>
      {sub && <div className="mt-[2px] text-[11px] text-ink-muted">{sub}</div>}
    </div>
  )
}

export function Checkbox({
  checked,
  onChange,
  children,
}: {
  checked: boolean
  onChange: (v: boolean) => void
  children: ReactNode
}) {
  return (
    <label className="flex cursor-pointer items-center gap-2 text-[11.5px] font-medium text-ink">
      <span
        onClick={() => onChange(!checked)}
        className={`flex h-[15px] w-[15px] shrink-0 items-center justify-center rounded-[3px] border ${
          checked ? 'border-navy bg-navy' : 'border-ink-faint bg-white'
        }`}
      >
        {checked && (
          <svg viewBox="0 0 12 12" width="9" height="9" aria-hidden>
            <path d="M2 6.2 4.6 8.8 10 3.4" fill="none" stroke="#fff" strokeWidth="1.9" strokeLinecap="round" strokeLinejoin="round" />
          </svg>
        )}
      </span>
      <span>{children}</span>
    </label>
  )
}

/* --------------------------------------------------------------- buttons */

type BtnVariant = 'navy' | 'terracotta' | 'outline' | 'ghost' | 'white-outline'

const btnStyles: Record<BtnVariant, string> = {
  navy: 'bg-navy text-white hover:bg-navy-deep',
  terracotta: 'bg-terracotta text-white hover:bg-terracotta-deep',
  outline: 'border border-navy/25 bg-white text-navy hover:border-navy hover:bg-sky-tint',
  ghost: 'text-navy hover:bg-sky-tint',
  'white-outline': 'border border-white/45 text-white hover:bg-white/10',
}

export function Btn({
  children,
  variant = 'navy',
  size = 'md',
  className = '',
  onClick,
  type = 'button',
  disabled,
}: {
  children: ReactNode
  variant?: BtnVariant
  size?: 'sm' | 'md' | 'lg'
  className?: string
  onClick?: () => void
  type?: 'button' | 'submit'
  disabled?: boolean
}) {
  const sizes = { sm: 'px-3 py-[6px] text-[11.5px]', md: 'px-4 py-[9px] text-[12.5px]', lg: 'px-5 py-[11px] text-[13px]' }
  return (
    <button
      type={type}
      onClick={onClick}
      disabled={disabled}
      className={`inline-flex items-center justify-center gap-1.5 rounded-md font-bold transition-colors disabled:cursor-not-allowed disabled:opacity-50 ${sizes[size]} ${btnStyles[variant]} ${className}`}
    >
      {children}
    </button>
  )
}

/* ----------------------------------------------------------------- table */

export function Th({ children, className = '' }: { children: ReactNode; className?: string }) {
  return <th className={`tbl-head px-3 py-[9px] text-left ${className}`}>{children}</th>
}

export function Td({ children, className = '' }: { children: ReactNode; className?: string }) {
  return <td className={`px-3 py-[11px] align-middle ${className}`}>{children}</td>
}

export function Badge({
  children,
  tone = 'sky',
  className = '',
}: {
  children: ReactNode
  tone?: 'sky' | 'sand' | 'terracotta' | 'navy' | 'green'
  className?: string
}) {
  const tones = {
    sky: 'bg-sky-soft text-navy',
    sand: 'bg-sand-soft text-navy',
    terracotta: 'bg-terracotta-soft text-terracotta-deep',
    navy: 'bg-navy text-white',
    green: 'bg-emerald-50 text-emerald-700',
  }
  return (
    <span className={`inline-flex items-center rounded px-2 py-[3px] text-[10px] font-bold uppercase tracking-label ${tones[tone]} ${className}`}>
      {children}
    </span>
  )
}

/* -------------------------------------------------------------------- qr */

/** Deterministic QR-style matrix with real finder patterns (visual placeholder). */
export function QrBlock({ value, size = 132 }: { value: string; size?: number }) {
  const modules = 25
  const cell = size / modules
  let seed = 0
  for (let i = 0; i < value.length; i++) seed = (seed * 31 + value.charCodeAt(i)) >>> 0

  const isFinder = (r: number, c: number) => {
    const inBox = (r0: number, c0: number) => r >= r0 && r < r0 + 7 && c >= c0 && c < c0 + 7
    return inBox(0, 0) || inBox(0, modules - 7) || inBox(modules - 7, 0)
  }
  const finderOn = (r: number, c: number) => {
    const rr = r < 7 ? r : r - (modules - 7)
    const cc = c < 7 ? c : c - (modules - 7)
    const edge = rr === 0 || rr === 6 || cc === 0 || cc === 6
    const core = rr >= 2 && rr <= 4 && cc >= 2 && cc <= 4
    return edge || core
  }

  const cells: ReactNode[] = []
  for (let r = 0; r < modules; r++) {
    for (let c = 0; c < modules; c++) {
      const on = isFinder(r, c) ? finderOn(r, c) : ((seed >> ((r * 7 + c) % 29)) ^ (r * 13 + c * 7)) % 3 === 0
      if (!on) continue
      cells.push(
        <rect key={`${r}-${c}`} x={c * cell} y={r * cell} width={cell} height={cell} fill="#0D3B66" />,
      )
    }
  }
  return (
    <svg width={size} height={size} viewBox={`0 0 ${size} ${size}`} role="img" aria-label={`QR code ${value}`}>
      <rect width={size} height={size} fill="#fff" />
      {cells}
    </svg>
  )
}
