import { Link } from 'react-router-dom'
import { Badge, Card, Label, Td, Th } from '../components/ui'
import { ledger, member, formatEgp } from '../mock/data'

export default function Rewards() {
  const goldTarget = 20000
  const toGold = goldTarget - member.points
  const progress = Math.min(100, Math.round((member.points / goldTarget) * 100))

  return (
    <div className="min-h-screen bg-[#FAFBFC]">
      <header className="border-b border-line bg-white">
        <div className="mx-auto flex h-[58px] max-w-[1180px] items-center gap-7 px-6">
          <Link to="/" className="text-[16px] font-extrabold tracking-tight text-navy">
            NileWings <span className="text-ink-muted">Rewards</span>
          </Link>
          <nav className="flex items-center gap-6">
            {['Tier Benefits', 'Points Ledger', 'Redeem Flights'].map((item) => {
              const isActive = item === 'Points Ledger'
              return (
                <span
                  key={item}
                  className={`relative py-[19px] text-[12.5px] font-semibold ${isActive ? 'text-navy' : 'text-ink-muted'}`}
                >
                  {item}
                  {isActive && <span className="absolute inset-x-0 bottom-0 h-[2.5px] rounded-t bg-navy" />}
                </span>
              )
            })}
          </nav>
          <span className="ml-auto rounded-md bg-sand-soft px-3 py-[7px] text-[11px] font-bold text-navy">
            1.25× Silver Multiplier Active
          </span>
        </div>
      </header>

      <div className="mx-auto max-w-[1180px] px-6 py-6">
        {/* Status */}
        <Card className="p-5">
          <div className="flex items-start justify-between">
            <div>
              <Label>Current Status: Silver Tier</Label>
              <div className="mt-1 text-[24px] font-extrabold leading-none text-navy">
                {formatEgp(member.points)}{' '}
                <span className="text-[12px] font-bold text-ink-muted">Redeemable Points</span>
              </div>
            </div>
            <Badge tone="sand">Silver Tier</Badge>
          </div>

          <div className="mt-6">
            <div className="h-[8px] w-full overflow-hidden rounded-full bg-[#EDF1F5]">
              <div className="h-full rounded-full bg-navy" style={{ width: `${progress}%` }} />
            </div>
            <div className="mt-3 flex items-center justify-between text-[10.5px]">
              <span className="font-semibold text-ink-muted">Blue (0)</span>
              <span className="font-bold text-navy">
                Silver (10,000) — Unlocked <span className="text-emerald-600">✓</span>
              </span>
              <span className="text-ink-muted">Gold (20,000) — Priority Boarding + Lounge</span>
            </div>
          </div>

          <p className="mt-3 text-[11px] font-semibold text-terracotta">
            {formatEgp(toGold)} Tier Points needed to reach Gold Tier
          </p>
        </Card>

        {/* Ledger */}
        <div className="mt-6 flex items-end justify-between">
          <h2 className="text-[14px] font-extrabold text-navy">Immutable FIFO Points Transaction Ledger</h2>
          <span className="text-[10.5px] text-ink-muted">Oldest earned buckets are redeemed first (FIFO Engine)</span>
        </div>

        <Card className="mt-3 overflow-hidden">
          <table className="w-full border-collapse">
            <thead>
              <tr>
                <Th className="w-[11%]">Date</Th>
                <Th className="w-[22%]">Transaction Type</Th>
                <Th className="w-[26%]">Reference / Flight</Th>
                <Th className="w-[13%]">Expiry Date</Th>
                <Th className="w-[14%]">Points Delta</Th>
                <Th className="w-[14%]">Running Balance</Th>
              </tr>
            </thead>
            <tbody>
              {ledger.map((row, i) => {
                const negative = row.delta.startsWith('−')
                return (
                  <tr key={`${row.date}-${row.type}`} className={i % 2 ? 'bg-[#FAFBFC]' : 'bg-white'}>
                    <Td className="border-t border-line text-[11px] text-ink">{row.date}</Td>
                    <Td className="border-t border-line text-[11px] font-semibold text-navy">{row.type}</Td>
                    <Td className="border-t border-line text-[11px] text-ink">{row.ref}</Td>
                    <Td className="border-t border-line text-[11px] text-ink">{row.expiry}</Td>
                    <Td className={`border-t border-line text-[11px] font-bold ${negative ? 'text-ink-muted' : 'text-terracotta'}`}>
                      {row.delta}
                      {row.deltaNote && <div className="text-[9.5px] font-medium text-ink-faint">{row.deltaNote}</div>}
                    </Td>
                    <Td className="border-t border-line text-[11px] font-semibold text-navy">{row.balance}</Td>
                  </tr>
                )
              })}
            </tbody>
          </table>
        </Card>
      </div>
    </div>
  )
}
