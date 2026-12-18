import { useState } from 'react'
import { AdminNav, Btn, Card, CreamPanel, Label, Td, Th } from '../components/ui'
import { adminKpis, adminRoutes, formatEgp } from '../mock/data'

const loadOptions = [
  { label: '1.00× (<50% Full)', value: 1.0 },
  { label: '1.15× (>85% Full)', value: 1.15 },
  { label: '1.30× (>95% Full)', value: 1.3 },
]
const leadOptions = [
  { label: '< 7 Days (+10%)', value: 0.1 },
  { label: '7–21 Days (+0%)', value: 0 },
  { label: '> 21 Days (−5%)', value: -0.05 },
]

const BASE_FARE = 2450

export default function AdminDashboard() {
  const [load, setLoad] = useState(1.15)
  const [lead, setLead] = useState(0.1)
  const simulated = Math.round(BASE_FARE * load * (1 + lead))

  return (
    <div className="min-h-screen">
      <AdminNav active="Overview" />

      <div className="mx-auto max-w-[1180px] px-6 py-5">
        {/* KPI band */}
        <Card className="overflow-hidden">
          <div className="grid grid-cols-5">
            {adminKpis.map((k) => (
              <div key={k.label} className="tbl-head border-r border-white/10 px-3 py-[9px] last:border-r-0">
                {k.label}
              </div>
            ))}
          </div>
          <div className="grid grid-cols-5 divide-x divide-line">
            {adminKpis.map((k) => (
              <div key={k.label} className="px-3 py-3">
                <div className={`text-[16px] font-extrabold leading-tight ${k.valueClass ?? 'text-navy'}`}>
                  {k.value}
                  {k.unit && <div className="text-[10px] font-bold text-ink-muted">{k.unit}</div>}
                </div>
                <div className={`mt-1 text-[10px] font-semibold ${k.noteClass}`}>{k.note}</div>
              </div>
            ))}
          </div>
        </Card>

        <div className="mt-5 grid grid-cols-1 gap-5 lg:grid-cols-[1.35fr_1fr]">
          {/* Route analytics */}
          <Card className="p-5">
            <div className="text-[13px] font-bold text-navy">7-Day Route Booking &amp; Yield Analytics</div>
            <div className="mt-3 overflow-hidden rounded border border-line">
              <table className="w-full border-collapse">
                <thead>
                  <tr>
                    <Th className="w-[26%]">Route</Th>
                    <Th className="w-[24%]">7-Day Pax</Th>
                    <Th className="w-[22%]">Load %</Th>
                    <Th className="w-[28%]">Avg Fare</Th>
                  </tr>
                </thead>
                <tbody>
                  {adminRoutes.map((r, i) => (
                    <tr key={r.route} className={i % 2 ? 'bg-[#FAFBFC]' : 'bg-white'}>
                      <Td className="border-t border-line text-[11.5px] font-bold text-navy">{r.route}</Td>
                      <Td className="border-t border-line text-[11.5px] text-ink">{r.pax}</Td>
                      <Td className="border-t border-line text-[11.5px] text-ink">{r.load}</Td>
                      <Td className="border-t border-line text-[11.5px] text-ink">{r.fare}</Td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </Card>

          {/* Fare simulator */}
          <CreamPanel className="flex flex-col p-5">
            <div className="text-[13px] font-bold text-navy">Live Dynamic Fare Simulator</div>

            <div className="mt-4">
              <Label className="mb-[5px]">Target Corridor</Label>
              <div className="rounded-md border border-line bg-white px-3 py-[9px] text-[11.5px] font-semibold text-navy">
                Cairo (CAI) → Aswan (ASW) • 684 km
              </div>
            </div>

            <div className="mt-3 grid grid-cols-2 gap-3">
              <div>
                <Label className="mb-[5px]">Load Multiplier</Label>
                <select
                  value={load}
                  onChange={(e) => setLoad(Number(e.target.value))}
                  className="w-full rounded-md border border-line bg-white px-3 py-[9px] text-[11.5px] font-semibold text-navy"
                >
                  {loadOptions.map((o) => (
                    <option key={o.label} value={o.value}>
                      {o.label}
                    </option>
                  ))}
                </select>
              </div>
              <div>
                <Label className="mb-[5px]">Lead Time</Label>
                <select
                  value={lead}
                  onChange={(e) => setLead(Number(e.target.value))}
                  className="w-full rounded-md border border-line bg-white px-3 py-[9px] text-[11.5px] font-semibold text-navy"
                >
                  {leadOptions.map((o) => (
                    <option key={o.label} value={o.value}>
                      {o.label}
                    </option>
                  ))}
                </select>
              </div>
            </div>

            <div className="mt-3 rounded-md border border-line bg-white px-3 py-[10px]">
              <div className="flex items-center justify-between">
                <span className="text-[11px] text-ink">Base Haversine Fare:</span>
                <span className="text-[11.5px] font-bold text-navy">{formatEgp(BASE_FARE)} EGP</span>
              </div>
              <div className="mt-2 flex items-center justify-between">
                <span className="text-[11px] text-ink">Simulated Dynamic Fare:</span>
                <span className="text-[11.5px] font-extrabold text-terracotta">{formatEgp(simulated)} EGP</span>
              </div>
            </div>

            <div className="mt-auto pt-6">
              <Btn variant="navy" className="w-full">
                Publish Pricing Rule to Live Engine
              </Btn>
            </div>
          </CreamPanel>
        </div>
      </div>
    </div>
  )
}
