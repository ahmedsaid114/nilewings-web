import { Link, useNavigate } from 'react-router-dom'
import { Btn, Card, CreamPanel, Label, Logo, Page, Td, Th } from '../components/ui'
import { popularRoutes, formatEgp } from '../mock/data'

export default function PopularRoutes() {
  const navigate = useNavigate()

  return (
    <div className="min-h-screen">
      <header className="border-b border-line bg-white">
        <div className="mx-auto flex h-[58px] max-w-[1180px] items-center gap-8 px-6">
          <Link to="/" className="flex items-center gap-2">
            <Logo />
            <span className="text-[17px] font-extrabold tracking-tight text-navy">NileWings</span>
          </Link>
          <nav className="flex items-center gap-6">
            {['Explore Routes', 'Fare Calculator', 'Timetables'].map((item) => {
              const isActive = item === 'Explore Routes'
              return (
                <span key={item} className={`relative py-[19px] text-[12.5px] font-semibold ${isActive ? 'text-navy' : 'text-ink-muted'}`}>
                  {item}
                  {isActive && <span className="absolute inset-x-0 bottom-0 h-[2.5px] rounded-t bg-navy" />}
                </span>
              )
            })}
          </nav>
          <span className="ml-auto rounded border border-line px-2.5 py-[5px] text-[10.5px] font-semibold text-ink-muted">
            Haversine Dynamic Engine v2.4
          </span>
        </div>
      </header>

      <Page>
        <div className="flex items-start justify-between gap-6">
          <div>
            <h1 className="text-[19px] font-extrabold tracking-tight text-navy">
              Trending Domestic Corridors from Cairo (CAI)
            </h1>
            <p className="mt-1 max-w-[640px] text-[12px] leading-relaxed text-ink-muted">
              Base fares are computed directly from great-circle Haversine distance + seasonal demand factor.
            </p>
          </div>
          <span className="mt-1 shrink-0 rounded border border-navy/25 bg-white px-3 py-[6px] text-[10.5px] font-bold text-navy">
            All Fares Include 23kg Checked Bag
          </span>
        </div>

        <Card className="mt-4 overflow-hidden">
          <table className="w-full border-collapse">
            <thead>
              <tr>
                <Th className="w-[30%]">Corridor</Th>
                <Th className="w-[13%]">Haversine Dist.</Th>
                <Th className="w-[12%]">Flight Time</Th>
                <Th className="w-[13%]">Economy Base</Th>
                <Th className="w-[13%]">Business Class</Th>
                <Th className="w-[11%]">Loyalty Yield</Th>
                <Th className="w-[8%] text-right">Action</Th>
              </tr>
            </thead>
            <tbody>
              {popularRoutes.map((r, i) => (
                <tr key={`${r.from}-${r.to}`} className={i % 2 ? 'bg-[#FAFBFC]' : 'bg-white'}>
                  <Td className="border-t border-line">
                    <div className="text-[12px] font-bold text-navy">
                      {r.fromCity} ({r.from}) <span className="text-ink-faint">→</span> {r.toCity} ({r.to})
                    </div>
                    <div className="mt-[3px] text-[10.5px] text-ink-muted">{r.note}</div>
                  </Td>
                  <Td className="border-t border-line text-[12px] text-ink">{r.km} km</Td>
                  <Td className="border-t border-line text-[12px] text-ink">{r.time}</Td>
                  <Td className="border-t border-line text-[12px] font-semibold text-navy">{formatEgp(r.economy)} EGP</Td>
                  <Td className="border-t border-line text-[12px] text-ink">{formatEgp(r.business)} EGP</Td>
                  <Td className="border-t border-line text-[12px] font-bold text-terracotta">+{r.points} PTS</Td>
                  <Td className="border-t border-line text-right">
                    <Btn variant="outline" size="sm" onClick={() => navigate('/flights/search')}>
                      Select
                    </Btn>
                  </Td>
                </tr>
              ))}
            </tbody>
          </table>
        </Card>

        <CreamPanel className="mt-5 p-5">
          <div className="text-[13px] font-bold text-navy">How NileWings Transparent Fare Pricing Works</div>
          <p className="mt-2 max-w-[900px] text-[11.5px] leading-relaxed text-ink">
            Every domestic route fare is anchored to great-circle distance:{' '}
            <span className="font-semibold text-navy">Base Fare = (Distance</span>
            <span className="font-semibold text-navy">km</span>
            <span className="font-semibold text-navy"> × 2.85 EGP) + Airport Taxes.</span> Silver and Gold Tier members
            receive an automatic 1.25× and 1.50× multiplier on earned loyalty points.
          </p>
          <div className="mt-3 flex gap-4">
            <Label>Distance source: Haversine formula, earth radius 6,371 km</Label>
            <Label>Demand factor recalculated on every search</Label>
          </div>
        </CreamPanel>
      </Page>
    </div>
  )
}
