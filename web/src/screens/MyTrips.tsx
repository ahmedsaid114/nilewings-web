import { useNavigate } from 'react-router-dom'
import { Badge, Btn, Card, Label, Page, PublicNav, Td, Th } from '../components/ui'
import { booking, pastTrips, member } from '../mock/data'

export default function MyTrips() {
  const navigate = useNavigate()

  return (
    <div className="min-h-screen">
      <PublicNav active="My Trips" />

      <Page>
        <h1 className="text-[15px] font-extrabold text-navy">Upcoming Active Reservation</h1>

        <Card className="mt-3 p-5">
          <div className="flex items-start justify-between">
            <div className="flex items-center gap-3">
              <Badge tone="green">Confirmed • Web Check-in Open</Badge>
            </div>
            <div className="text-[11px] text-ink-muted">
              PNR: <span className="font-extrabold tracking-wider text-navy">{booking.pnr}</span>
            </div>
          </div>

          <div className="mt-4 flex items-baseline gap-2">
            <span className="text-[15px] font-extrabold text-navy">Cairo (CAI)</span>
            <span className="text-sky">→</span>
            <span className="text-[15px] font-extrabold text-navy">Aswan (ASW)</span>
          </div>

          <div className="mt-4 grid grid-cols-2 gap-4 border-t border-line pt-4 sm:grid-cols-4">
            <div>
              <Label>Flight &amp; Date</Label>
              <div className="mt-[3px] text-[12px] font-bold text-navy">
                {booking.flight} • {booking.date}
              </div>
            </div>
            <div>
              <Label>Departure / Arrival</Label>
              <div className="mt-[3px] text-[12px] font-bold text-navy">
                {booking.dep} CAI <span className="text-ink-faint">→</span> {booking.arr} ASW
              </div>
            </div>
            <div>
              <Label>Seat &amp; Cabin</Label>
              <div className="mt-[3px] text-[12px] font-bold text-navy">
                {booking.seat} • {booking.cabin}
              </div>
            </div>
            <div>
              <Label>Points Earned</Label>
              <div className="mt-[3px] text-[12px] font-bold text-terracotta">+{booking.earnPts} PTS</div>
            </div>
          </div>

          <div className="mt-5 flex flex-wrap gap-2">
            <Btn variant="navy" size="sm" onClick={() => navigate(`/tickets/${booking.pnr}/boarding-pass`)}>
              View QR Boarding Pass
            </Btn>
            <Btn variant="outline" size="sm" onClick={() => navigate('/booking/seat-map')}>
              Change Seat ({booking.seat})
            </Btn>
            <Btn variant="outline" size="sm">
              Add Extra Baggage
            </Btn>
            <Btn variant="outline" size="sm" className="!text-terracotta border-terracotta/40 hover:border-terracotta">
              Cancel Booking
            </Btn>
          </div>
        </Card>

        <h2 className="mt-7 text-[15px] font-extrabold text-navy">Past Completed Flights</h2>
        <Card className="mt-3 overflow-hidden">
          <table className="w-full border-collapse">
            <thead>
              <tr>
                <Th className="w-[12%]">PNR</Th>
                <Th className="w-[27%]">Route</Th>
                <Th className="w-[15%]">Flight Date</Th>
                <Th className="w-[17%]">Cabin / Seat</Th>
                <Th className="w-[12%]">Status</Th>
                <Th className="w-[15%]">Points Credited</Th>
              </tr>
            </thead>
            <tbody>
              {pastTrips.map((t, i) => (
                <tr key={t.pnr} className={i % 2 ? 'bg-[#FAFBFC]' : 'bg-white'}>
                  <Td className="border-t border-line text-[11.5px] font-bold tracking-wider text-navy">{t.pnr}</Td>
                  <Td className="border-t border-line text-[11.5px] text-ink">
                    {t.from} <span className="text-ink-faint">→</span> {t.to}
                  </Td>
                  <Td className="border-t border-line text-[11.5px] text-ink">{t.date}</Td>
                  <Td className="border-t border-line text-[11.5px] text-ink">{t.cabin}</Td>
                  <Td className="border-t border-line text-[11.5px] text-ink">{t.status}</Td>
                  <Td className="border-t border-line text-[11.5px] font-bold text-terracotta">{t.points}</Td>
                </tr>
              ))}
            </tbody>
          </table>
        </Card>
      </Page>
    </div>
  )
}
