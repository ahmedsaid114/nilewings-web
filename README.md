# NileWings

Airline booking web application built with ASP.NET Core MVC.

Server-rendered pages, normal form posts, no client-side framework and no build step.

## Features

- Flight search by origin, destination, date and cabin, with a price strip
- Search results page with distance-based fares, tax breakdown and demand pricing
- Booking flow with seat map, per-passenger seat selection and a payment step
- Booking reference (PNR) and a boarding pass with a scannable QR code
- Customer trips page with cancel and check-in actions
- Loyalty programme: tier progress, point balance and a point ledger
- Admin area with its own layout: overview analytics, flights and schedules, routes, airports, bookings
- Custom `AccountController` with cookie authentication and a `Role` claim for the admin area

## Tech stack

- .NET 10, ASP.NET Core MVC (Razor views, areas)
- Cookie authentication
- ViewModels as page models, one per screen or form
- QRCoder for the boarding pass QR image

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
  appsettings.json           logging and host configuration, no connection string
  ViewModels/                page models: one per screen or form
  Utilities/                 pricing arithmetic, loyalty rules, geo maths, QR generation, constants, enums
  Areas/Customer/            public site: Home, Flights, Booking, Tickets, Trips, Loyalty, Routes
  Areas/Admin/               back office: Home, Flights, Routes, Airports, Bookings
  Areas/Identity/            Account (register, login, logout, access denied) and Profile
  Views/                     shared layout, admin layout, notification partial, error page
  wwwroot/                   site.css and site.js
```

## Model and database layers

The model and database layers are intentionally absent from this project. They are owned by another team member and will be added separately, so this repository has no `Models` folder with the domain entities (flight, airport, route, booking, passenger, seat, ticket, payment, loyalty account and the rest), no Entity Framework Core packages, no `DbContext`, no migrations, no connection string and no seed data.

The ViewModels in `ViewModels/` are page models: the fields a form posts and the rows a page shows. They carry no entity types, so the views render whether or not a data layer is present.

Controllers build their page models with empty lists and return the view. Nothing here fabricates rows.

### What does not work without the model layer

- Search returns no results, trips is empty, the loyalty page has no account or ledger, and every admin table is empty.
- Sign-in and registration validate their forms but cannot create or check an account, because the user table belongs to the model layer. Cookie authentication is wired up in `Program.cs` as the seam for it.
- Booking, seat hold, cancel, check-in and the admin actions validate and then return you to the page with a notice that nothing was saved.
- Fares are not calculated: the pricing rules, flights and taxes they need come from the model layer. The arithmetic itself is in `Utilities/FareCalculator.cs` and ready for them.

### Adding the model layer

Create `Models/` with the entities and an EF Core `DbContext`, register the context and your repositories in `Program.cs`, then fill the page models in the controllers from those repositories. The views, the CSS and the routing stay as they are.

## Project history

The first commits in this repository held an earlier shape of the same product: an ASP.NET Core API with a React front end, then an MVC build that still carried the domain model. Both were replaced. The current code is the MVC shell described above, with the model and database layers left to the teammate who owns them, so ignore those earlier commit messages when you read the history.

## Screens

Home, search, results, seat map, checkout, boarding pass, trips, rewards, routes, sign in, register, and the admin overview, flights, routes, airports and bookings pages. Styling lives in `wwwroot/css/site.css`.
