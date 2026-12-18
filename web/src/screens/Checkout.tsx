import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { Btn, Card, CardTitle, DisplayField, Label } from '../components/ui'
import { booking, member, formatEgp } from '../mock/data'

const gateways = ['Credit / Meeza Card', 'Fawry Pay', 'InstaPay Egypt']

export default function Checkout() {
  const navigate = useNavigate()
  const [gateway, setGateway] = useState(gateways[0])
  const [points, setPoints] = useState(booking.pointsUsed)

  const pointsValue = Math.round(points / 10)
  const total = booking.baseFare + booking.taxes + booking.seatFee - pointsValue

  return (
    <div className="min-h-screen bg-[#FAFBFC]">
      <div className="mx-auto grid max-w-[1180px] grid-cols-1 gap-5 px-6 py-6 lg:grid-cols-[1fr_360px]">
        <div className="space-y-4">
          <Card className="p-5">
            <CardTitle>1. Passenger Information (Auto-filled from Profile)</CardTitle>
            <div className="mt-4 grid grid-cols-2 gap-4">
              <DisplayField label="Full Legal Name" value={member.name} />
              <DisplayField label="National ID / Passport" value={member.nationalId} />
              <DisplayField label="Mobile for SMS PNR" value={member.phone} />
              <div className="rounded-md border border-line bg-white px-3 py-[9px]">
                <Label className="mb-[5px]">Baggage Allowance</Label>
                <div className="text-[13px] font-bold leading-snug text-navy">
                  1 × 23kg Checked
                  <div className="text-[11px] font-medium text-ink-muted">Included</div>
                </div>
              </div>
            </div>
          </Card>

          <Card className="p-5">
            <CardTitle>2. Redeem NileWings Loyalty Points</CardTitle>
            <div className="mt-4 rounded-md border border-sand-line bg-sand-soft px-4 py-3">
              <div className="flex items-start justify-between gap-4">
                <div className="text-[11.5px] text-ink">
                  <span className="font-semibold">Available Balance:</span>{' '}
                  <span className="font-extrabold text-navy">{formatEgp(member.points)} PTS</span>
                </div>
                <div className="text-right text-[11.5px] text-terracotta">
                  <span className="font-semibold">Redeeming:</span>{' '}
                  <span className="font-extrabold">{formatEgp(points)} PTS (−{formatEgp(pointsValue)} EGP)</span>
                </div>
              </div>
              <input
                type="range"
                min={0}
                max={member.points}
                step={100}
                value={points}
                onChange={(e) => setPoints(Number(e.target.value))}
                className="points-slider mt-3 w-full cursor-pointer"
                style={{
                  background: `linear-gradient(to right, #D47A45 ${(points / member.points) * 100}%, #D8DEE6 ${(points / member.points) * 100}%)`,
                }}
                aria-label="Points to redeem"
              />
            </div>
          </Card>

          <Card className="p-5">
            <CardTitle>3. Select Payment Gateway</CardTitle>
            <div className="mt-4 flex gap-2">
              {gateways.map((g) => (
                <button
                  key={g}
                  onClick={() => setGateway(g)}
                  className={`flex-1 rounded-md border px-3 py-[10px] text-[11px] font-bold leading-tight transition-colors ${
                    gateway === g ? 'border-navy bg-white text-navy' : 'border-line bg-white text-ink-muted hover:border-navy/40'
                  }`}
                >
                  {g}
                </button>
              ))}
            </div>
            {gateway === gateways[0] && (
              <div className="mt-3 rounded-md border border-line bg-[#FAFBFC] px-3 py-[10px] text-[11.5px] font-semibold tracking-wide text-ink">
                •••• •••• •••• 4821 <span className="mx-2 text-line">|</span> Exp: 09/28{' '}
                <span className="mx-2 text-line">|</span> CVV: •••
              </div>
            )}
          </Card>
        </div>

        <Card className="flex flex-col border-navy/25 p-5">
          <div className="text-[14px] font-bold text-navy">Booking Summary</div>
          <div className="mt-3 border-t border-line pt-3">
            <div className="text-[12px] font-extrabold text-navy">
              Flight {booking.flight} • {booking.from.code} <span className="text-ink-faint">→</span> {booking.to.code}
            </div>
            <div className="mt-[3px] text-[10.5px] text-ink-muted">
              {booking.date} • {booking.dep} – {booking.arr}
            </div>
            <div className="mt-[2px] text-[11px] font-semibold text-navy">
              Seat {booking.seat} ({booking.cabin} {booking.seat === '12A' ? 'Window' : ''})
            </div>
          </div>

          <dl className="mt-4 divide-y divide-line text-[11.5px]">
            <LineItem k="Base Haversine Fare" v={`${formatEgp(booking.baseFare)} EGP`} />
            <LineItem k="Airport & Security Taxes" v={`${formatEgp(booking.taxes)} EGP`} />
            <LineItem k={`Seat Selection (${booking.seat})`} v={`${booking.seatFee} EGP`} />
            <LineItem
              k={`Points Discount (${formatEgp(points)} pts)`}
              v={`−${formatEgp(pointsValue)} EGP`}
              tone="terracotta"
            />
          </dl>

          <div className="mt-3 flex items-center justify-between rounded-md bg-sky-soft px-4 py-3">
            <span className="text-[11.5px] font-bold text-navy">Total Due Today</span>
            <span className="text-[17px] font-extrabold leading-none text-navy">
              {formatEgp(total)} <span className="text-[11px]">EGP</span>
            </span>
          </div>

          <p className="mt-6 text-center text-[10.5px] leading-relaxed text-ink-muted">
            You will earn <span className="font-bold text-navy">+{booking.earnPts} Silver Tier Points</span> on this
            flight.
          </p>

          <Btn
            variant="terracotta"
            size="lg"
            className="mt-3 w-full"
            onClick={() => navigate(`/tickets/${booking.pnr}/boarding-pass`)}
          >
            Pay {formatEgp(total)} EGP &amp; Issue Ticket
          </Btn>
        </Card>
      </div>
    </div>
  )
}

function LineItem({ k, v, tone }: { k: string; v: string; tone?: 'terracotta' }) {
  return (
    <div className="flex items-center justify-between gap-3 py-[9px]">
      <dt className={tone === 'terracotta' ? 'text-terracotta' : 'text-ink'}>{k}</dt>
      <dd className={`font-semibold ${tone === 'terracotta' ? 'text-terracotta' : 'text-navy'}`}>{v}</dd>
    </div>
  )
}
