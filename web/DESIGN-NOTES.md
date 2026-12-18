# Design implementation notes

The twelve screens implement "NileWings UI/UX Design — Calm Sky & Warm Sand". This file records
where the build follows the design exactly, where it differs, and why.

## Design tokens

| Token | Hex | Used for |
| --- | --- | --- |
| Nile Navy | `#0D3B66` | Headers, nav, table heads, primary CTAs, all primary type |
| Calm Sky | `#89C2D9` | Seat map available state, tier badges, chart accents |
| Warm Sand | `#E8D1B5` | Card borders, cream panels, boarding pass stub |
| Terracotta | `#D47A45` | Hold countdown, loyalty point figures, "Pay & Issue Ticket" |

Defined once in `tailwind.config.js`; nothing outside that palette is introduced.

## Screens

| # | Route | File |
| --- | --- | --- |
| 01 | `/auth/signin` | `src/screens/SignIn.tsx` |
| 02 | `/auth/register` | `src/screens/Register.tsx` |
| 03 | `/` | `src/screens/Home.tsx` |
| 04 | `/routes/popular` | `src/screens/PopularRoutes.tsx` |
| 05 | `/flights/search` | `src/screens/SearchResults.tsx` |
| 06 | `/booking/seat-map` | `src/screens/SeatMap.tsx` |
| 07 | `/booking/checkout` | `src/screens/Checkout.tsx` |
| 08 | `/tickets/:pnr/boarding-pass` | `src/screens/BoardingPass.tsx` |
| 09 | `/account/trips` | `src/screens/MyTrips.tsx` |
| 10 | `/account/profile` | `src/screens/Profile.tsx` |
| 11 | `/loyalty/rewards-ledger` | `src/screens/Rewards.tsx` |
| 12 | `/admin/operations/dashboard` | `src/screens/AdminDashboard.tsx` |

## Deliberate differences

1. **Sign-in backdrop.** The design uses a photograph of the Nile at Aswan. No photograph was
   supplied with the design file, so the panel is a navy-to-sand gradient built from the four
   tokens. Drop the real image in and it will match exactly.
2. **Fare simulator arithmetic (screen 12).** With 1.15× load and "< 7 Days (+10%)" the design
   prints 2,818 EGP, which is base × load only (2,450 × 1.15). The screen applies both factors,
   so it prints 3,099. Both controls are live; a lead-time selector that changes nothing would be
   a dead control.
3. **Seat map rows (screen 06).** The design draws economy rows 10, 11, 12 and 14. The map renders
   4–14 continuously so it is a real cabin. 12A exists and is selectable, as designed.
4. **Nav labels.** Screen 03 shows "Flight Status" as the fourth nav item and screen 09 shows
   "Profile". Each page reproduces its own page's nav rather than one compromise.
5. **Tier thresholds (screen 11).** The design places Silver at 10,000 and Gold at 20,000 lifetime
   points; the original functional spec uses 5,000 and 15,000. The UI follows the design.

## What the API needs before this can be wired up

Everything renders from `src/mock/data.ts`. To replace it with the real backend:

| Screen | Missing from the API today |
| --- | --- |
| 02 | 500 welcome points on registration (no signup bonus) |
| 03 | Per-airport daily departures and starting fare |
| 04 | Business-class price and loyalty yield per route (popular routes return economy only) |
| 06 | Aircraft map shape (the API returns 3 business rows for the A320, the design draws 2) |
| 07 | InstaPay Egypt payment method (enum is Card / Fawry / Wallet / Cash) |
| 09 | Change seat, add extra baggage |
| 10 | Passenger profile read/update, passport expiry, seat/hub/meal preferences |
| 11 | Escrow ("pending flight credit") points state |
| 12 | Active seat-hold count, on-time performance |
