/**
 * Local mock data for the design implementation.
 *
 * This front end is deliberately standalone: it does not call the NileWings API. Every number a
 * screen renders comes from this file, so the twelve screens can be reviewed against the design
 * without a backend. When the API is wired in later, each export here maps to one endpoint.
 */

export const tokens = {
  navy: '#0D3B66',
  calmSky: '#89C2D9',
  warmSand: '#E8D1B5',
  terracotta: '#D47A45',
}

export const member = {
  name: 'Amir Mansour',
  firstName: 'Amir',
  lastName: 'Mansour',
  email: 'amir.mansour@example.eg',
  phone: '+20 100 555 0194',
  memberId: 'NW-8841-209',
  tier: 'SILVER',
  points: 14250,
  memberSince: 'March 2023',
  nationalId: 'A29481029',
  documentExpiry: '18 Aug 2030',
  documentVerified: true,
  preferences: { seat: 'Window (A/F)', hub: 'Cairo (CAI)', meal: 'Standard Refreshment' },
}

export const airports = [
  { code: 'CAI', city: 'Cairo', airport: 'Cairo International', terminal: 'Terminal 3', daily: '24 Flights / Day', from: 'Hub Origin' },
  { code: 'ASW', city: 'Aswan', airport: 'Aswan International', terminal: 'Main Terminal', daily: '6 Flights / Day', from: 'From 2,450 EGP' },
  { code: 'HRG', city: 'Hurghada', airport: 'Hurghada International', terminal: 'Terminal 1', daily: '8 Flights / Day', from: 'From 1,990 EGP' },
  { code: 'LXR', city: 'Luxor', airport: 'Luxor International', terminal: 'Main Terminal', daily: '5 Flights / Day', from: 'From 2,100 EGP' },
  { code: 'SSH', city: 'Sharm El Sheikh', airport: 'Sharm El Sheikh International', terminal: 'Terminal 2', daily: '7 Flights / Day', from: 'From 1,950 EGP' },
]

export const popularRoutes = [
  { from: 'CAI', fromCity: 'Cairo', to: 'ASW', toCity: 'Aswan', note: 'Nubian Heritage & Nile Cruises', km: 684, time: '1h 25m', economy: 2450, business: 4890, points: 245 },
  { from: 'CAI', fromCity: 'Cairo', to: 'HRG', toCity: 'Hurghada', note: 'Red Sea Diving & Resorts', km: 402, time: '1h 00m', economy: 1990, business: 3950, points: 199 },
  { from: 'CAI', fromCity: 'Cairo', to: 'LXR', toCity: 'Luxor', note: 'Valley of the Kings & Karnak', km: 506, time: '1h 10m', economy: 2100, business: 4200, points: 210 },
  { from: 'CAI', fromCity: 'Cairo', to: 'SSH', toCity: 'Sharm El-Sheikh', note: 'South Sinai Coastline', km: 382, time: '0h 55m', economy: 1950, business: 3890, points: 195 },
  { from: 'HBE', fromCity: 'Alexandria', to: 'ASW', toCity: 'Aswan', note: 'Direct Mediterranean-to-Nile Link', km: 862, time: '1h 45m', economy: 2890, business: 5450, points: 289 },
]

export const fareStrip = [
  { day: 'Tue, 21 Jan', price: 2650 },
  { day: 'Wed, 22 Jan', price: 2590 },
  { day: 'Thu, 23 Jan', price: 2450, selected: true },
  { day: 'Fri, 24 Jan', price: 2890 },
  { day: 'Sat, 25 Jan', price: 2450 },
]

export const searchFlights = [
  { id: 'NW 204', dep: '07:30', arr: '08:55', duration: '1h 25m', aircraft: 'Airbus A320', economy: 2450, business: 4890, econPts: 245, bizPts: 489 },
  { id: 'NW 208', dep: '13:15', arr: '14:40', duration: '1h 25m', aircraft: 'Airbus A320', economy: 2690, business: 5120, econPts: 269, bizPts: 512 },
  { id: 'NW 212', dep: '19:45', arr: '21:10', duration: '1h 25m', aircraft: 'Airbus A320', economy: 2450, business: 4890, econPts: 245, bizPts: 489 },
]

export type SeatState = 'available' | 'occupied' | 'selected'

export interface Seat {
  id: string
  row: number
  letter: string
  cabin: 'Business' | 'Economy'
  state: SeatState
}

const OCCUPIED = new Set(['1C', '2F', '10B', '11E', '12D', '13A', '13F', '14C', '4B', '6E', '8A'])

/** A320 cabin: business 2-2 (rows 1-2), economy 3-3 (rows 4-14). */
export function buildSeatMap(): Seat[] {
  const seats: Seat[] = []
  for (let row = 1; row <= 2; row++)
    for (const letter of ['A', 'C', 'D', 'F']) {
      const id = `${row}${letter}`
      seats.push({ id, row, letter, cabin: 'Business', state: OCCUPIED.has(id) ? 'occupied' : 'available' })
    }
  for (let row = 4; row <= 14; row++)
    for (const letter of ['A', 'B', 'C', 'D', 'E', 'F']) {
      const id = `${row}${letter}`
      seats.push({ id, row, letter, cabin: 'Economy', state: OCCUPIED.has(id) ? 'occupied' : 'available' })
    }
  return seats
}

export const booking = {
  pnr: 'K7P2QX',
  flight: 'NW 204',
  from: { code: 'CAI', city: 'Cairo', detail: 'Cairo Terminal 3' },
  to: { code: 'ASW', city: 'Aswan', detail: 'Aswan International' },
  date: 'Thu, 23 Jan 2025',
  dateShort: '23 JAN 2025',
  dep: '07:30',
  arr: '08:55',
  boarding: '06:45 AM',
  duration: '1h 25m',
  aircraft: 'Airbus A320',
  gate: 'GATE B4 • ZONE 2',
  seat: '12A',
  cabin: 'Economy',
  etkt: '077-849201948',
  baseFare: 2150,
  taxes: 300,
  seatFee: 0,
  pointsUsed: 5000,
  pointsValue: 500,
  earnPts: 244,
}

export const pastTrips = [
  { pnr: 'M9R4PL', from: 'Cairo (CAI)', to: 'Hurghada (HRG)', date: '14 Nov 2024', cabin: 'Economy • 08F', status: 'Completed', points: '+249 PTS' },
  { pnr: 'T2W8VN', from: 'Hurghada (HRG)', to: 'Cairo (CAI)', date: '18 Nov 2024', cabin: 'Economy • 08F', status: 'Completed', points: '+249 PTS' },
  { pnr: 'X5B1QZ', from: 'Cairo (CAI)', to: 'Luxor (LXR)', date: '02 Oct 2024', cabin: 'Business • 02A', status: 'Completed', points: '+525 PTS' },
]

export const ledger = [
  { date: '23 Jan 2025', type: 'Pending Flight Credit', ref: 'NW 204 (CAI → ASW)', expiry: '23 Jan 2027', delta: '+245 PTS', deltaNote: '(Escrow)', balance: '14,250 PTS' },
  { date: '18 Nov 2024', type: 'Flight Accrual (1.25×)', ref: 'NW 309 (HRG → CAI)', expiry: '18 Nov 2026', delta: '+249 PTS', balance: '14,250 PTS' },
  { date: '14 Nov 2024', type: 'Flight Accrual (1.25×)', ref: 'NW 302 (CAI → HRG)', expiry: '14 Nov 2026', delta: '+249 PTS', balance: '14,001 PTS' },
  { date: '22 Oct 2024', type: 'Reward Seat Redemption', ref: 'PNR: H4J9KL (FIFO Bucket #1)', expiry: '—', delta: '−2,500 PTS', balance: '13,752 PTS' },
  { date: '02 Oct 2024', type: 'Business Class Accrual', ref: 'NW 401 (CAI → LXR)', expiry: '02 Oct 2026', delta: '+525 PTS', balance: '16,252 PTS' },
]

export const adminKpis = [
  { label: 'Daily Gross Revenue', value: '1,245,800', unit: 'EGP', note: '▲ +12.4% vs yesterday', noteClass: 'text-emerald-600' },
  { label: 'Network Load Factor', value: '84.6%', note: '▲ +3.1% target', noteClass: 'text-emerald-600' },
  { label: 'Confirmed Bookings (24h)', value: '1,420 Pax', note: 'Across 38 flights', noteClass: 'text-ink-muted' },
  { label: 'Active Atomic Seat Holds', value: '47 Seats', note: '15-min Redis locks', noteClass: 'text-ink-muted', valueClass: 'text-terracotta' },
  { label: 'On-Time Performance', value: '96.2%', note: '0 cancellations', noteClass: 'text-emerald-600' },
]

export const adminRoutes = [
  { route: 'CAI → ASW', pax: '2,840', load: '88.2%', fare: '2,610 EGP' },
  { route: 'CAI → HRG', pax: '3,410', load: '86.5%', fare: '2,120 EGP' },
  { route: 'CAI → LXR', pax: '2,190', load: '82.0%', fare: '2,240 EGP' },
  { route: 'CAI → SSH', pax: '2,650', load: '83.4%', fare: '2,080 EGP' },
  { route: 'HBE → ASW', pax: '980', load: '79.1%', fare: '2,950 EGP' },
]

export const formatEgp = (n: number) => n.toLocaleString('en-US')
