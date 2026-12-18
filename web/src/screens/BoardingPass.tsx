import { useParams } from 'react-router-dom'
import { Btn, Label, Logo, QrBlock } from '../components/ui'
import { booking } from '../mock/data'

export default function BoardingPass() {
  const { pnr } = useParams()
  const ref = (pnr ?? booking.pnr).toUpperCase()

  return (
    <div className="min-h-screen bg-[#FAFBFC]">
      <div className="mx-auto max-w-[1060px] px-6 py-8">
        <div className="flex overflow-hidden rounded-lg border border-line bg-white shadow-card">
          <div className="flex-1 p-6">
            <div className="flex items-start justify-between">
              <div className="flex items-center gap-2">
                <Logo size={24} />
                <span className="text-[16px] font-extrabold tracking-tight text-navy">NileWings</span>
                <span className="ml-2 text-[10px] font-bold uppercase tracking-wide2 text-ink-muted">
                  Electronic Boarding Pass
                </span>
              </div>
              <div className="text-right">
                <Label>Booking Reference (PNR)</Label>
                <div className="mt-[2px] text-[18px] font-extrabold tracking-[0.12em] text-navy">{ref}</div>
              </div>
            </div>

            <div className="mt-6 flex items-end justify-between">
              <div>
                <div className="text-[40px] font-extrabold leading-none tracking-tight text-navy">{booking.from.code}</div>
                <div className="mt-1 text-[11px] text-ink-muted">{booking.from.detail}</div>
              </div>
              <div className="pb-2 text-center">
                <div className="text-[10.5px] font-bold uppercase tracking-label text-navy">
                  Flight {booking.flight} • Non-stop
                </div>
                <div className="mt-1 text-[10.5px] text-ink-muted">
                  Duration: {booking.duration} • {booking.aircraft}
                </div>
              </div>
              <div className="text-right">
                <div className="text-[40px] font-extrabold leading-none tracking-tight text-navy">{booking.to.code}</div>
                <div className="mt-1 text-[11px] text-ink-muted">{booking.to.detail}</div>
              </div>
            </div>

            <div className="mt-5 border-t border-dashed border-line pt-4">
              <div className="grid grid-cols-2 gap-x-10 gap-y-4">
                <Pair label="Passenger" value="AMIR MANSOUR" />
                <Pair label="Loyalty Tier" value="SILVER TIER" />
                <Pair label="Date" value={booking.dateShort} />
                <Pair label="Boarding Time" value={booking.boarding} />
                <Pair label="Gate / Zone" value={booking.gate} />
                <Pair label="Assigned Seat" value={booking.seat} big />
              </div>
            </div>

            <div className="mt-5 flex items-center justify-between border-t border-line pt-3">
              <span className="text-[10.5px] text-ink-muted">Gate Closes: 15 mins prior to departure</span>
              <div className="flex items-center gap-3">
                <button className="text-[10.5px] font-bold text-navy hover:underline">Add to Apple / Google Wallet</button>
                <Btn variant="outline" size="sm" onClick={() => window.print()}>
                  Download PDF
                </Btn>
              </div>
            </div>
          </div>

          <div className="flex w-[240px] shrink-0 flex-col items-center justify-center gap-3 border-l border-dashed border-sand-line bg-sand-soft p-6">
            <div className="rounded border border-sand-line bg-white p-2">
              <QrBlock value={`NILEWINGS|${ref}|${booking.flight}|CAI-ASW|12A`} size={150} />
            </div>
            <div className="text-center">
              <Label>Etkt</Label>
              <div className="mt-[2px] text-[11px] font-bold tracking-wide text-navy">{booking.etkt}</div>
            </div>
          </div>
        </div>

        <p className="mt-4 text-center text-[10.5px] text-ink-muted">
          Present this pass at the gate with a valid photo ID. Seat {booking.seat} • {booking.cabin}
        </p>
      </div>
    </div>
  )
}

function Pair({ label, value, big }: { label: string; value: string; big?: boolean }) {
  return (
    <div>
      <Label>{label}</Label>
      <div className={`mt-[3px] font-extrabold tracking-wide text-navy ${big ? 'text-[17px]' : 'text-[12.5px]'}`}>
        {value}
      </div>
    </div>
  )
}
