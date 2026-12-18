# NileWings

A domestic Egyptian airline booking system: flight search, seat selection, distance-based fares,
a loyalty programme with tiers, and an admin back office.

Built to the 30-page spec: **ASP.NET Core 10**, a React web front end, and **no database**.

> ## The database layer is intentionally absent
>
> This build has no Entity Framework Core, no `DbContext`, no migrations, no connection string and
> no seed data. Every database concern was removed on purpose: **another member of the team owns the
> database** and will build it. Nothing here reads or writes a database, and nothing here creates
> tables.
>
> The application talks to a single interface, `INileWingsStore`. Today that interface is satisfied
> by `InMemoryStore`, a placeholder that holds **no data at all** — no airports, no flights, no
> users, no pricing rules. So the API starts cleanly and every screen renders, but list endpoints
> return empty results until the real data layer is plugged in. That is expected, not a bug.
>
> **Where to plug yours in:** implement `INileWingsStore` (contract below), then change one line in
> `src/NileWings.Infrastructure/DependencyInjection.cs` to register your implementation instead of
> `InMemoryStore`.

---

## What is in the box

| Area | Status |
| --- | --- |
| Flight search, price calendar, filters | Working code, needs flight data |
| Distance-based pricing (Haversine + season + demand + passenger type + taxes) | Working code, needs pricing-rule data |
| Seat map with 15-minute seat holds | Working code, needs seat data |
| Booking, simulated payment, PNR, tickets | Working code, needs flight and user data |
| Boarding pass PDF with QR code | Working |
| Cancellation with refund policy tiers | Working code, needs policy data |
| Loyalty: earn, tiers, redeem, 24-month FIFO expiry, ledger | Working code, needs tier data |
| Admin: dashboard, pricing rules, price simulator, reports, bookings, customers | API working, needs data |
| JWT auth with rotating refresh tokens, roles (Admin / Agent / Customer) | Working, needs accounts |
| React web front end (`web/`) | All 12 designed screens, running on their own mock data |
| Database | **Absent by design** — see above |
| Real payment gateway, SMTP email, SMS | Stubbed behind interfaces |

## Prerequisites

- **.NET 10 SDK** (10.0.4xx). Check with `dotnet --version`.
- Node.js 20+ for the web front end.
- Nothing else. There is no database server to install, and no database to point at.

## Run the API

```bash
cd src/NileWings.Api
dotnet run
```

- API: <http://localhost:5080>
- Interactive API docs: <http://localhost:5080/docs>
- Health check: <http://localhost:5080/api/health> returns `{"status":"ok"}`

Startup is instant: there is no schema to create and nothing to seed. The log says
`Data store: in-memory placeholder, no database and no data`.

### What responds today, with no data

| Endpoint | Result |
| --- | --- |
| `GET /api/health` | 200 |
| `GET /api/airports`, `/api/routes/popular` | empty list |
| `GET /api/flights/search`, `/api/flights/{id}` | 404, no route or flight exists |
| `POST /api/auth/login` | 401, no accounts exist |
| `POST /api/auth/register` | the account is created, then the request fails at the loyalty-account step because no loyalty tiers exist |
| `GET /api/pricing/*`, seat maps, bookings | fail or return nothing: they need reference rows |

None of this is worked around in code. The moment the store returns real rows, these endpoints
answer normally — the application logic is unchanged from the version that had a database.

## Run the web front end

```bash
cd web
npm install
npm run dev      # http://localhost:5173
npm run build    # production bundle in web/dist
```

The twelve screens live at `/auth/signin`, `/auth/register`, `/`, `/routes/popular`,
`/flights/search`, `/booking/seat-map`, `/booking/checkout`, `/tickets/K7P2QX/boarding-pass`,
`/account/trips`, `/account/profile`, `/loyalty/rewards-ledger` and
`/admin/operations/dashboard`. They render from `web/src/mock/data.ts` and make no API calls, so
the design is fully demonstrable on its own. `web/DESIGN-NOTES.md` lists what the API will need
before it can replace that file.

## The store contract

`src/NileWings.Application/Abstractions/INileWingsStore.cs` is the only thing the application layer
knows about persistence:

```csharp
public interface INileWingsStore
{
    IQueryable<ApplicationUser> Users { get; }
    IQueryable<Airport> Airports { get; }
    IQueryable<Route> Routes { get; }
    IQueryable<Aircraft> Aircraft { get; }
    IQueryable<Seat> Seats { get; }
    IQueryable<Flight> Flights { get; }
    IQueryable<FlightSeat> FlightSeats { get; }
    IQueryable<Booking> Bookings { get; }
    IQueryable<Passenger> Passengers { get; }
    IQueryable<Ticket> Tickets { get; }
    IQueryable<Payment> Payments { get; }
    IQueryable<LoyaltyTier> LoyaltyTiers { get; }
    IQueryable<LoyaltyAccount> LoyaltyAccounts { get; }
    IQueryable<PointTransaction> PointTransactions { get; }
    IQueryable<PricingRule> PricingRules { get; }
    IQueryable<SeasonalMultiplier> SeasonalMultipliers { get; }
    IQueryable<DemandTier> DemandTiers { get; }
    IQueryable<PassengerDiscount> PassengerDiscounts { get; }
    IQueryable<TaxRule> TaxRules { get; }
    IQueryable<CancellationPolicy> CancellationPolicies { get; }
    IQueryable<Notification> Notifications { get; }
    IQueryable<RefreshToken> RefreshTokens { get; }
    IQueryable<AuditLog> AuditLogs { get; }

    void Add<T>(T entity) where T : class;
    void AddRange<T>(IEnumerable<T> entities) where T : class;
    void Remove<T>(T entity) where T : class;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task<int> UpdateFlightSeatsAsync(
        Func<FlightSeat, bool> match,
        Action<FlightSeat> update,
        CancellationToken cancellationToken = default);
}
```

What an implementation has to do:

1. **Expose the sets as queryable.** A `DbContext` implementation returns `DbSet<T>` properties
   directly: `DbSet<T>` *is* `IQueryable<T>`, so the interface fits EF Core with no adapter.
2. **Assign keys on `Add`.** Rows are created with `Id == 0` (or `Guid.Empty` for users) and read
   back through the navigation properties afterwards, so the key must exist before the next call.
3. **Populate navigation properties.** The services no longer carry EF `Include` calls — they read
   `booking.Flight.Route.Origin.Code`, `flight.Seats`, `account.Tier`, `user.Loyalty` and so on
   directly. Your store must keep those references filled: eager-load them, or enable EF Core's
   lazy-loading proxies. **This is the main piece of work when wiring the database back in.**
4. **Make `UpdateFlightSeatsAsync` atomic.** It is the double-booking guard. Translate it to a single
   conditional statement, e.g. `UPDATE FlightSeats SET Status = @next, HeldByUserId = @user,
   HeldUntilUtc = @until WHERE Id = @id AND FlightId = @flight AND Status = 'Available'`, and return
   the affected row count. Two customers claiming the same seat then cannot both win.
5. **Wrap booking creation in a transaction.** The application claims seats, inserts the booking,
   the passengers and the tickets, and redeems points. The previous version wrapped that in
   `BeginTransaction`; the in-memory placeholder cannot, so the transaction was removed from
   `BookingService.CreateAsync`. Put it back at the store or unit-of-work level.
6. **Store password hashes.** `ApplicationUser.PasswordHash` is written by
   `PasswordHasher<ApplicationUser>`; the user table needs a column for it, plus `Email`, `Roles`,
   `FullName`, `PhoneNumber`, `IsActive`, `CreatedAt`, `PreferredLanguage`, `DateOfBirth` and
   `NationalId`. `Roles` is a plain `List<string>` on the user, not a role table.

Nothing else in the codebase mentions a provider, a connection string or a schema.

## Project layout

```
NileWings/
├─ NileWings.sln / NileWings.slnx
├─ src/
│  ├─ NileWings.Domain/          Entities, enums, GeoMath, FareMath, LoyaltyRules (no dependencies)
│  ├─ NileWings.Application/     DTOs, services, and INileWingsStore — the persistence seam
│  ├─ NileWings.Infrastructure/  InMemoryStore placeholder, auth, JWT, PDF, mock payment
│  └─ NileWings.Api/             Controllers, middleware, Program.cs
├─ tests/NileWings.UnitTests/    33 tests: distances, fare formula, demand tiers, loyalty
├─ web/                          React front end (Vite, Tailwind)
├─ Dockerfile · docker-compose.yml
```

Dependencies point inwards: `Api → Infrastructure → Application → Domain`. The domain layer has no
package references at all. `InMemoryStore` lives in Infrastructure and is the only class that
implements the store; delete it when your data layer lands.

## The money rules

Fare for one passenger:

```
max(BaseFee + km x RatePerKm, MinFare) x SeasonMultiplier x DemandMultiplier x PassengerFactor
+ 14% VAT + 60 EGP airport fee
- points discount (100 points = 10 EGP, at most 30% of the fare)
```

| Setting | Economy | Business |
| --- | --- | --- |
| Base fee | 250 EGP | 600 EGP |
| Rate per km | 1.40 EGP | 2.60 EGP |
| Minimum fare | 450 EGP | 1,200 EGP |

Demand multiplier by occupancy: under 50% x1.00 · 50-70% x1.10 · 71-90% x1.25 · over 90% x1.50.
Passenger factor: adult 1.00 · child 0.75 · infant 0.10 (no seat).
Every value is a row in the store, editable from the admin screens, with no redeploy.

**The client never sends a price.** `POST /api/pricing/quote` and booking creation both recompute
the fare server-side from the stored rules.

Loyalty: `floor(km x 0.5 x cabinFactor x tierMultiplier)` points per passenger. Tiers Blue 0 ·
Silver 5,000 · Gold 15,000 · Platinum 30,000 lifetime points, with multipliers 1.00 / 1.25 / 1.50 /
2.00. Points expire after 24 months, oldest first, and the balance is a ledger - never edited
directly.

## Booking lifecycle

```
Pending --pay--> Confirmed --check-in--> CheckedIn --flight arrives--> Completed
   |                 |
   | 15 min timeout  +--cancel--> Cancelled (refund by policy)
   +--> Expired
```

Seat holds are 15 minutes. A hold and a booking both claim a seat through one conditional update, so
if two customers tap the same seat at the same moment exactly one wins and the other is told to pick
again. Refunds: more than 72 hours before departure 90%, 24-72 hours 50%, under 24 hours 0%; redeemed
points come back in full.

## API

Full interactive reference at `/docs`. The main endpoints:

| Method | Path | Who |
| --- | --- | --- |
| POST | `/api/auth/register`, `/api/auth/login`, `/api/auth/refresh` | public |
| GET | `/api/airports`, `/api/routes/popular` | public |
| GET | `/api/flights/search?from=CAI&to=ASW&date=2027-01-12&cabin=Economy&pax=1` | public |
| GET | `/api/flights/{id}/seats` | public |
| POST | `/api/pricing/quote` | public |
| POST/DELETE | `/api/flights/{id}/seats/{seatId}/hold` | customer |
| POST | `/api/bookings`, `/api/bookings/{pnr}/pay`, `/{pnr}/cancel`, `/{pnr}/check-in` | customer |
| GET | `/api/bookings/my`, `/api/bookings/{pnr}`, `/api/bookings/{pnr}/ticket.pdf` | customer |
| GET | `/api/loyalty/me`, `/api/loyalty/me/transactions` | customer |
| GET | `/api/admin/dashboard`, `/api/admin/reports/revenue`, `/api/admin/reports/load-factor` | admin, agent |
| GET/POST/PUT | `/api/admin/pricing-rules`, `/seasons`, `/demand-tiers`, `/taxes` | admin |

Send `Idempotency-Key` on payment so a double click cannot charge twice.

## Tests

```bash
dotnet test NileWings.sln
```

33 tests cover the Haversine distances against the spec's table, the worked fare example
(1,351.46 + taxes - 80 = 1,520.66 EGP), minimum-fare and passenger-factor rules, the 30% points
cap, demand tiers, and tier resolution. They are pure functions and need no store.

## Docker

```bash
docker compose up --build
```

The compose file runs the API alone. There is no database service in it, on purpose.

> The Docker path is written but was **not executed** on the machine this was built on (no Docker
> there). Treat it as untested until you run it once.

## Deliberate deviations from the spec

| Spec | Here | Why |
| --- | --- | --- |
| EF Core + SQL Server | No database at all | The database is owned by another team member; this build is the web side |
| Hangfire for scheduled jobs | A hosted background service | Its storage package needs a database; the behaviour (expired holds, point expiry) is identical |
| Testcontainers integration tests | Unit tests only | This machine has no Docker |
| QuestPDF + QRCoder for the ticket | Same | Works; the PDF is real, with a scannable QR code |

## Known limitations

- Payments are simulated. `IPaymentGateway` is the single seam to a real provider such as Paymob.
- Email is logged, not delivered. `IEmailSender` is the seam for SMTP.
- `Jwt:Key` in `appsettings.json` is a development placeholder. Replace it with a secret from
  environment variables or user secrets before deploying anywhere.
- The web front end still reads `web/src/mock/data.ts`; it is not wired to the API yet.
- With no data layer, list screens and pricing endpoints return nothing. See the table above.
