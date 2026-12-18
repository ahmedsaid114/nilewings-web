import { useNavigate } from 'react-router-dom'
import { Btn, Card, Td, Th } from '../components/ui'
import { fareStrip, searchFlights, formatEgp } from '../mock/data'

export default function SearchResults() {
  const navigate = useNavigate()

  return (
    <div className="min-h-screen">
      <div className="bg-navy">
        <div className="mx-auto flex max-w-[1180px] items-center gap-4 px-6 py-[14px]">
          <div className="text-[15px] font-extrabold text-white">
            Cairo (CAI) <span className="text-sky">→</span> Aswan (ASW)
          </div>
          <div className="text-[11.5px] text-white/70">Thu, 23 Jan 2025 • 1 Adult • Non-stop</div>
          <Btn variant="white-outline" size="sm" className="ml-auto" onClick={() => navigate('/')}>
            Modify Search
          </Btn>
        </div>
      </div>

      <div className="mx-auto max-w-[1180px] px-6 py-5">
        <div className="grid grid-cols-5 gap-3">
          {fareStrip.map((d) => (
            <div
              key={d.day}
              className={`rounded-md border bg-white px-3 py-[10px] text-center ${
                d.selected ? 'border-2 border-navy bg-sky-tint' : 'border-line'
              }`}
            >
              <div className="text-[10.5px] font-medium text-ink-muted">{d.day}</div>
              <div className="mt-[3px] text-[12.5px] font-extrabold text-navy">
                {d.selected && <span className="block text-[10px] font-semibold text-ink-muted">(Selected)</span>}
                {formatEgp(d.price)} EGP
              </div>
            </div>
          ))}
        </div>

        <Card className="mt-4 overflow-hidden">
          <table className="w-full border-collapse">
            <thead>
              <tr>
                <Th className="w-[24%]">Flight &amp; Aircraft</Th>
                <Th className="w-[15%]">Departure</Th>
                <Th className="w-[13%]">Duration</Th>
                <Th className="w-[15%]">Arrival</Th>
                <Th className="w-[16.5%]">Economy</Th>
                <Th className="w-[16.5%]">Business</Th>
              </tr>
            </thead>
            <tbody>
              {searchFlights.map((f, i) => (
                <tr key={f.id} className={i % 2 ? 'bg-[#FAFBFC]' : 'bg-white'}>
                  <Td className="border-t border-line">
                    <div className="text-[12.5px] font-extrabold text-navy">{f.id}</div>
                    <div className="mt-[3px] text-[10.5px] text-ink-muted">{f.aircraft} • Non-stop</div>
                  </Td>
                  <Td className="border-t border-line">
                    <div className="text-[12.5px] font-bold text-navy">{f.dep}</div>
                    <div className="mt-[3px] text-[10.5px] text-ink-muted">CAI Terminal 3</div>
                  </Td>
                  <Td className="border-t border-line">
                    <div className="text-[12px] text-ink">{f.duration}</div>
                    <div className="mt-[3px] text-[10.5px] font-semibold text-navy">Direct</div>
                  </Td>
                  <Td className="border-t border-line">
                    <div className="text-[12.5px] font-bold text-navy">{f.arr}</div>
                    <div className="mt-[3px] text-[10.5px] text-ink-muted">ASW Main</div>
                  </Td>
                  <Td className="border-t border-line">
                    <div className="text-[12.5px] font-extrabold text-navy">{formatEgp(f.economy)} EGP</div>
                    <div className="mt-[2px] text-[10.5px] font-bold text-terracotta">+{f.econPts} PTS</div>
                    <Btn variant="navy" size="sm" className="mt-[6px]" onClick={() => navigate('/booking/seat-map')}>
                      Select Econ
                    </Btn>
                  </Td>
                  <Td className="border-t border-line">
                    <div className="text-[12.5px] font-extrabold text-navy">{formatEgp(f.business)} EGP</div>
                    <div className="mt-[2px] text-[10.5px] font-bold text-terracotta">+{f.bizPts} PTS</div>
                    <Btn variant="outline" size="sm" className="mt-[6px]" onClick={() => navigate('/booking/seat-map')}>
                      Select Biz
                    </Btn>
                  </Td>
                </tr>
              ))}
            </tbody>
          </table>
        </Card>
      </div>
    </div>
  )
}
