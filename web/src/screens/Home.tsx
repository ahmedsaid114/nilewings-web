import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { Btn, Card, Checkbox, CreamPanel, Label, Page, PublicNav, Td, Th } from '../components/ui'
import { airports } from '../mock/data'

const tripTypes = ['Round Trip', 'One Way', 'Multi-City']

export default function Home() {
  const navigate = useNavigate()
  const [trip, setTrip] = useState('Round Trip')
  const [from, setFrom] = useState('CAI')
  const [to, setTo] = useState('ASW')
  const [showPoints, setShowPoints] = useState(false)

  const origin = airports.find((a) => a.code === from)!
  const destination = airports.find((a) => a.code === to)!

  const swap = () => {
    setFrom(to)
    setTo(from)
  }

  return (
    <div className="min-h-screen">
      <PublicNav
        active="Book Flight"
        items={[
          { to: '/', label: 'Book Flight' },
          { to: '/account/trips', label: 'My Trips' },
          { to: '/loyalty/rewards-ledger', label: 'Loyalty Rewards' },
          { to: '/', label: 'Flight Status' },
        ]}
      />

      <Page>
        {/* Hero */}
        <section className="rounded-lg bg-navy px-7 py-6">
          <Label className="!text-sky/80">Domestic Egypt Network</Label>
          <h1 className="mt-2 text-[26px] font-extrabold leading-tight tracking-tight text-white">
            Where in Egypt Will You Fly Next?
          </h1>
          <p className="mt-2 text-[12.5px] text-white/80">
            Seamless point-to-point connections across Cairo, Upper Egypt, and the Red Sea Riviera.
          </p>
        </section>

        {/* Search widget */}
        <CreamPanel className="mt-4 p-5">
          <div className="flex gap-2">
            {tripTypes.map((t) => (
              <button
                key={t}
                onClick={() => setTrip(t)}
                className={`rounded-md px-4 py-[7px] text-[11.5px] font-bold transition-colors ${
                  trip === t ? 'bg-navy text-white' : 'border border-line bg-white text-ink-muted hover:text-navy'
                }`}
              >
                {t}
              </button>
            ))}
          </div>

          <div className="mt-4 flex items-stretch gap-3">
            <SelectBox
              label="From (Origin)"
              code={origin.code}
              city={origin.city}
              sub={`${origin.airport} • ${origin.terminal}`}
              options={airports.filter((a) => a.code !== to)}
              onPick={setFrom}
            />
            <button
              onClick={swap}
              aria-label="Swap origin and destination"
              className="my-auto flex h-8 w-8 shrink-0 items-center justify-center rounded-full bg-navy text-white transition-transform hover:rotate-180"
            >
              <svg viewBox="0 0 16 16" width="13" height="13" aria-hidden>
                <path d="M4 5.5h7M8.6 3l2.6 2.5-2.6 2.5M12 10.5H5M7.4 8 4.8 10.5 7.4 13" fill="none" stroke="#fff" strokeWidth="1.4" strokeLinecap="round" strokeLinejoin="round" />
              </svg>
            </button>
            <SelectBox
              label="To (Destination)"
              code={destination.code}
              city={destination.city}
              sub={`${destination.airport}`}
              options={airports.filter((a) => a.code !== from)}
              onPick={setTo}
            />
          </div>

          <div className="mt-3 grid grid-cols-1 gap-3 sm:grid-cols-3">
            <PlainBox label="Departure" value="Thu, 23 Jan 2025" />
            <PlainBox label="Return" value={trip === 'One Way' ? '—' : 'Mon, 27 Jan 2025'} muted={trip === 'One Way'} />
            <PlainBox label="Passengers & Cabin" value="1 Adult • Economy" />
          </div>

          <div className="mt-4 flex items-center justify-between">
            <Checkbox checked={showPoints} onChange={setShowPoints}>
              Show fares in <span className="font-bold text-navy">NileWings Points</span>
            </Checkbox>
            <Btn variant="terracotta" size="lg" onClick={() => navigate('/flights/search')}>
              Search Domestic Flights <span aria-hidden>→</span>
            </Btn>
          </div>
        </CreamPanel>

        {/* Network table */}
        <Card className="mt-5 overflow-hidden">
          <table className="w-full border-collapse">
            <thead>
              <tr>
                <Th className="w-[18%]">Airport Code</Th>
                <Th className="w-[34%]">City / Hub</Th>
                <Th className="w-[26%]">Daily Departures</Th>
                <Th className="w-[22%]">Starting Fare</Th>
              </tr>
            </thead>
            <tbody>
              {airports.map((a, i) => (
                <tr key={a.code} className={i % 2 ? 'bg-[#FAFBFC]' : 'bg-white'}>
                  <Td className="border-t border-line text-[12px] font-extrabold text-navy">{a.code}</Td>
                  <Td className="border-t border-line text-[12px] text-ink">{a.airport}</Td>
                  <Td className="border-t border-line text-[12px] text-ink">{a.daily}</Td>
                  <Td className={`border-t border-line text-[12px] ${a.from === 'Hub Origin' ? 'font-semibold text-ink-muted' : 'text-ink'}`}>
                    {a.from}
                  </Td>
                </tr>
              ))}
            </tbody>
          </table>
        </Card>
      </Page>
    </div>
  )
}

function SelectBox({
  label,
  code,
  city,
  sub,
  options,
  onPick,
}: {
  label: string
  code: string
  city: string
  sub: string
  options: { code: string; city: string }[]
  onPick: (code: string) => void
}) {
  return (
    <div className="flex-1 rounded-md border border-line bg-white px-3 py-[9px]">
      <Label className="mb-[5px]">{label}</Label>
      <select
        value={code}
        onChange={(e) => onPick(e.target.value)}
        className="w-full cursor-pointer appearance-none bg-transparent text-[13px] font-bold text-navy"
      >
        {options.map((o) => (
          <option key={o.code} value={o.code}>
            {o.city} ({o.code})
          </option>
        ))}
      </select>
      <div className="mt-[2px] text-[10.5px] text-ink-muted">{sub}</div>
    </div>
  )
}

function PlainBox({ label, value, muted }: { label: string; value: string; muted?: boolean }) {
  return (
    <div className="rounded-md border border-line bg-white px-3 py-[9px]">
      <Label className="mb-[5px]">{label}</Label>
      <div className={`text-[13px] font-bold ${muted ? 'text-ink-faint' : 'text-navy'}`}>{value}</div>
    </div>
  )
}
