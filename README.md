# NileWings

Airline booking web application built with ASP.NET Core MVC.

Server-rendered pages, normal form posts, no client-side framework and no build step.

## Features

- Flight search by origin, destination, date and cabin, with a price calendar
- Search results with distance-based fares, tax breakdown and dynamic demand pricing
- Booking flow with seat map, per-passenger seat selection and payment step
- PNR generation and a boarding pass with a real scannable QR code
- Customer trips page with cancel and check-in
- Loyalty programme: tier calculation, point earning and a point ledger
- Admin area with its own layout: overview analytics, flights and schedules, routes, airports, bookings
- English and Arabic UI, full RTL layout, per-page language switch
- Custom `AccountController` with cookie authentication and a `Role` claim for the admin area

## Tech stack

- .NET 10, ASP.NET Core MVC (Razor views, areas)
- Cookie authentication with `IPasswordHasher<ApplicationUser>`
- Generic repository pattern over a store abstraction, registered in `Program.cs`
- QRCoder for boarding pass QR images

## Getting started

1. Install the .NET 10 SDK.
2. Run the project:

   ```powershell
   dotnet run --project NileWings
   ```

3. Open the URL printed in the console (http://localhost:5080 by default).

No database, no migrations and no connection string are needed to run it.

## Project structure

```
NileWings/
  Program.cs                 application startup, DI registration, middleware, routing
  globalUsings.cs            shared global usings
  appsettings.json           logging and host configuration
  Models/                    entities and enums
  ViewModels/                one view model per screen or form
  Repositories/              generic repository over the store abstraction
  Data/                      INileWingsStore and its current implementation
  Utilities/                 pricing, loyalty rules, QR generation, constants, data initializer hook
  Areas/Customer/            public site: Home, Flights, Booking, Tickets, Trips, Loyalty, Routes
  Areas/Admin/               back office: Home, Flights, Routes, Airports, Bookings
  Areas/Identity/            Account (register, login, logout, access denied) and Profile
  Views/                     shared layout, admin layout, notification partial, error page
  wwwroot/                   site.css and site.js
```

## Database layer

The database layer is intentionally absent from this project. It is owned by another team member and will be added separately, so this repository contains no Entity Framework Core packages, no `DbContext`, no migrations, no connection string and no seed data.

The seam is `Data/INileWingsStore.cs`. It exposes the queryable sets, `Set<T>()`, `AddAsync`, `Remove`, `CommitAsync` and `UpdateFlightSeatsAsync`. Everything above it (controllers, repositories, views) is written against that interface only.

The current implementation, `Data/InMemoryStore.cs`, is a placeholder that holds nothing. It is registered in one place in `Program.cs`:

```csharp
builder.Services.AddSingleton<INileWingsStore, InMemoryStore>();
```

To plug the real database in, implement `INileWingsStore` over an EF Core `DbContext` (the queryable sets map to `DbSet<T>`, `CommitAsync` to `SaveChangesAsync`) and replace that registration with the scoped lifetime. The repositories, the data initializer hook in `Utilities/DataInitializer` and every controller stay unchanged.

### What does not work without data

- No flights, routes, airports, aircraft, users or bookings exist, so search returns no results, the trips page is empty, the loyalty page has no account and the admin tables have no rows.
- Registration works (users are kept in the placeholder store for the life of the process), but accounts are gone on restart.
- The pages, forms, validation, pricing maths and QR rendering are all in place and run; they simply have nothing to show.

This is deliberate: the data is not invented here. Any demonstration data belongs to the database layer.

## Screens

Home, search, results, seat map, checkout, boarding pass, trips, rewards, routes, sign in, register, and the admin overview, flights, routes, airports and bookings pages. Styling lives in `wwwroot/css/site.css`.
