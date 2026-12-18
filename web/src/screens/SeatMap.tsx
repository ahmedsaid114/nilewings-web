import { useEffect, useMemo, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { Btn, Card } from '../components/ui'
import { buildSeatMap, member, type Seat } from '../mock/data'

const HOLD_SECONDS = 15 * 60

export default function SeatMap() {
  const navigate = useNavigate()
  const seats = useMemo(() => buildSeatMap(), [])
  const [selected, setSelected] = useState<string | null>('12A')
  const [remaining, setRemaining] = useState(HOLD_SECONDS)

  useEffect(() => {
    const timer = setInterval(() => setRemaining((r) => (r > 0 ? r - 1 : 0)), 1000)
    return () => clearInterval(timer)
  }, [])

  const business = seats.filter((s) => s.cabin === 'Business')
  const economy = seats.filter((s) => s.cabin === 'Economy')
  const chosen = seats.find((s) => s.id === selected)
  const clock = `${String(Math.floor(remaining / 60)).padStart(2, '0')}:${String(remaining % 60).padStart(2, '0')}`

  const pick = (seat: Seat) => {
    if (seat.state === 'occupied') return
    setSelected(seat.id)
    setRemaining(HOLD_SECONDS)
  }

  return (
    <div className="min-h-screen bg-[#FAFBFC]">
      <div className="mx-auto grid max-w-[1180px] grid-cols-1 gap-5 px-6 py-6 lg:grid-cols-[1fr_360px]">
        <Card className="p-6">
          <div className="text-center text-[10.5px] font-bold uppercase tracking-wide2 text-ink-muted">
            Flight Deck • Airbus A320-200
          </div>

          <div className="mx-auto mt-5 max-w-[400px] rounded-md border border-sand-line bg-sand-soft p-4">
            <div className="text-center text-[10.5px] font-bold uppercase tracking-label text-navy">
              Business Class (2-2 Configuration)
            </div>
            <div className="mt-3 space-y-[6px]">
              {groupRows(business).map(([row, rowSeats]) => (
                <SeatRow key={row} row={row} left={rowSeats.slice(0, 2)} right={rowSeats.slice(2)} selected={selected} onPick={pick} />
              ))}
            </div>
          </div>

          <div className="mx-auto mt-4 max-w-[400px] rounded-md border border-line bg-white p-4">
            <div className="text-center text-[10.5px] font-bold uppercase tracking-label text-navy">
              Economy Class (3-3 Configuration)
            </div>
            <div className="mt-3 space-y-[6px]">
              {groupRows(economy).map(([row, rowSeats]) => (
                <SeatRow key={row} row={row} left={rowSeats.slice(0, 3)} right={rowSeats.slice(3)} selected={selected} onPick={pick} />
              ))}
            </div>
          </div>
        </Card>

        <div className="flex flex-col gap-5">
          <div className="rounded-lg bg-terracotta px-5 py-4 text-center">
            <div className="text-[10px] font-bold uppercase tracking-wide2 text-white/85">Atomic Seat Lock Active</div>
            <div className="mt-1 text-[34px] font-extrabold leading-none tracking-tight text-white">{clock}</div>
            <div className="mt-2 text-[10.5px] text-white/90">
              Seat {selected ?? '—'} is locked exclusively for your session
            </div>
          </div>

          <Card className="p-5">
            <div className="text-[13px] font-bold text-navy">Selected Assignment</div>
            <dl className="mt-3 divide-y divide-line">
              <Row k="Passenger" v={member.name} />
              <Row k="Seat Number" v={chosen ? `${chosen.id} (${isWindow(chosen) ? 'Window' : isAisle(chosen) ? 'Aisle' : 'Middle'})` : '—'} />
              <Row k="Cabin" v={chosen ? `${chosen.cabin} Standard` : '—'} />
              <Row k="Seat Fee" v="Included (0 EGP)" />
            </dl>
          </Card>

          <Card className="p-5">
            <div className="text-[13px] font-bold text-navy">Seat Map Legend</div>
            <ul className="mt-3 space-y-[9px]">
              <LegendItem className="border border-sky/50 bg-sky-soft" label="Available Economy" />
              <LegendItem className="bg-terracotta" label={`Your Locked Seat (${selected ?? '—'})`} />
              <LegendItem className="bg-[#C9D3DC]" label="Occupied / Unavailable" />
            </ul>
          </Card>

          <div className="mt-auto">
            <Btn variant="navy" size="lg" className="w-full" onClick={() => navigate('/booking/checkout')}>
              Confirm Seat {selected ?? '—'} &amp; Checkout <span aria-hidden>→</span>
            </Btn>
          </div>
        </div>
      </div>
    </div>
  )
}

function groupRows(seats: Seat[]): [number, Seat[]][] {
  const map = new Map<number, Seat[]>()
  for (const seat of seats) {
    if (!map.has(seat.row)) map.set(seat.row, [])
    map.get(seat.row)!.push(seat)
  }
  return [...map.entries()].sort((a, b) => a[0] - b[0])
}

function SeatRow({
  row,
  left,
  right,
  selected,
  onPick,
}: {
  row: number
  left: Seat[]
  right: Seat[]
  selected: string | null
  onPick: (s: Seat) => void
}) {
  return (
    <div className="flex items-center justify-center gap-[6px]">
      {left.map((s) => (
        <SeatChip key={s.id} seat={s} selected={selected === s.id} onPick={onPick} />
      ))}
      <span className="w-[22px] text-center text-[9.5px] font-semibold text-ink-faint">{row}</span>
      {right.map((s) => (
        <SeatChip key={s.id} seat={s} selected={selected === s.id} onPick={onPick} />
      ))}
    </div>
  )
}

function SeatChip({ seat, selected, onPick }: { seat: Seat; selected: boolean; onPick: (s: Seat) => void }) {
  const base = 'h-[26px] w-[46px] rounded-[4px] text-[10px] font-bold transition-colors'
  const state = selected
    ? 'bg-terracotta text-white'
    : seat.state === 'occupied'
      ? 'bg-[#C9D3DC] text-white/90 cursor-not-allowed'
      : 'border border-sky/60 bg-sky-soft text-navy hover:border-navy'
  return (
    <button onClick={() => onPick(seat)} className={`${base} ${state}`} aria-label={`Seat ${seat.id}`} aria-pressed={selected}>
      {seat.id}
    </button>
  )
}

function Row({ k, v }: { k: string; v: string }) {
  return (
    <div className="flex items-center justify-between gap-3 py-[9px]">
      <dt className="text-[11px] font-bold text-navy">{k}</dt>
      <dd className="text-right text-[11px] text-ink">{v}</dd>
    </div>
  )
}

function LegendItem({ className, label }: { className: string; label: string }) {
  return (
    <li className="flex items-center gap-2">
      <span className={`h-[14px] w-[14px] rounded-[3px] ${className}`} />
      <span className="text-[11px] text-ink">{label}</span>
    </li>
  )
}

const isWindow = (s: Seat) => s.letter === 'A' || s.letter === 'F'
const isAisle = (s: Seat) => s.letter === 'C' || s.letter === 'D'
