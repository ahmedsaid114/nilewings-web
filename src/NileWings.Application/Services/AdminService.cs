using NileWings.Application.Data;
using NileWings.Application.Abstractions;
using NileWings.Application.Dtos;
using NileWings.Domain.Common;
using NileWings.Domain.Entities;
using NileWings.Domain.Enums;

namespace NileWings.Application.Services;

public interface IAdminService
{
    Task<DashboardDto> DashboardAsync(CancellationToken ct = default);
    Task<IReadOnlyList<AdminFlightDto>> FlightsAsync(DateOnly? date, CancellationToken ct = default);
    Task SetFlightStatusAsync(int flightId, SetFlightStatusRequest request, Guid adminId, CancellationToken ct = default);
    Task<IReadOnlyList<PricingRuleDto>> PricingRulesAsync(CancellationToken ct = default);
    Task<PricingRuleDto> SavePricingRuleAsync(int? id, SavePricingRuleRequest request, Guid adminId, CancellationToken ct = default);
    Task<IReadOnlyList<SeasonDto>> SeasonsAsync(CancellationToken ct = default);
    Task<SeasonDto> SaveSeasonAsync(int? id, SaveSeasonRequest request, Guid adminId, CancellationToken ct = default);
    Task<IReadOnlyList<DemandTierDto>> DemandTiersAsync(CancellationToken ct = default);
    Task<DemandTierDto> SaveDemandTierAsync(int? id, SaveDemandTierRequest request, Guid adminId, CancellationToken ct = default);
    Task<IReadOnlyList<TaxRuleDto>> TaxRulesAsync(CancellationToken ct = default);
    Task<TaxRuleDto> SaveTaxRuleAsync(int? id, SaveTaxRuleRequest request, Guid adminId, CancellationToken ct = default);
    Task<IReadOnlyList<PassengerDiscountDto>> PassengerDiscountsAsync(CancellationToken ct = default);
    Task<PassengerDiscountDto> SavePassengerDiscountAsync(int? id, SavePassengerDiscountRequest request, Guid adminId, CancellationToken ct = default);
    Task<IReadOnlyList<CancellationPolicyDto>> CancellationPoliciesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<RevenueReportDto>> RevenueReportAsync(int days, CancellationToken ct = default);
    Task<IReadOnlyList<LoadFactorRowDto>> LoadFactorReportAsync(int days, CancellationToken ct = default);
    Task<IReadOnlyList<AdminBookingRowDto>> BookingsAsync(string? search, CancellationToken ct = default);
    Task<IReadOnlyList<CustomerRowDto>> CustomersAsync(CancellationToken ct = default);
    Task<IReadOnlyList<LoyaltyRowDto>> LoyaltyAsync(CancellationToken ct = default);
}

public sealed class AdminService(INileWingsStore store, IClock clock) : IAdminService
{
    public async Task<DashboardDto> DashboardAsync(CancellationToken ct = default)
    {
        var now = clock.UtcNow;
        var today = clock.TodayUtc;
        var (todayStart, todayEnd) = AirportTime.DayRangeUtc(today);
        var (yStart, yEnd) = AirportTime.DayRangeUtc(today.AddDays(-1));

        var bookings = await store.Bookings
            .Where(b => b.CreatedAt >= todayStart.AddDays(-8))
            .Select(b => new { b.Id, b.CreatedAt, b.TotalAmount, b.Status, b.CabinClass, b.Passengers.Count })
            .ToListAsync(ct);

        var todayBookings = bookings.Where(b => b.CreatedAt >= todayStart && b.CreatedAt < todayEnd && b.Status != BookingStatus.Cancelled).ToList();
        var yesterdayBookings = bookings.Where(b => b.CreatedAt >= yStart && b.CreatedAt < yEnd && b.Status != BookingStatus.Cancelled).ToList();

        var revenueToday = todayBookings.Sum(b => b.TotalAmount);
        var revenueYesterday = yesterdayBookings.Sum(b => b.TotalAmount);

        var seatRows = await store.FlightSeats
            .Where(s => s.Flight.DepartureUtc >= todayStart && s.Flight.DepartureUtc < todayStart.AddDays(7))
            .Select(s => new { s.Status, s.FlightId })
            .ToListAsync(ct);
        var loadFactor = seatRows.Count == 0 ? 0m : Math.Round(seatRows.Count(s => s.Status != SeatStatus.Available) * 100m / seatRows.Count, 1);

        var pointsToday = await store.PointTransactions
            .Where(t => t.Type == PointTxnType.Earn && t.CreatedAt >= todayStart && t.CreatedAt < todayEnd)
            .SumAsync(t => (int?)t.Points, ct) ?? 0;

        var cabinTotal = todayBookings.Count;
        var businessShare = cabinTotal == 0 ? 0d : Math.Round(todayBookings.Count(b => b.CabinClass == CabinClass.Business) * 100d / cabinTotal, 1);

        var last7 = new List<DailyPointDto>();
        for (var i = 6; i >= 0; i--)
        {
            var day = today.AddDays(-i);
            var (ds, de) = AirportTime.DayRangeUtc(day);
            var dayBookings = bookings.Where(b => b.CreatedAt >= ds && b.CreatedAt < de && b.Status != BookingStatus.Cancelled).ToList();
            last7.Add(new DailyPointDto(day, dayBookings.Count, Math.Round(dayBookings.Sum(b => b.TotalAmount), 2)));
        }

        var upcoming = await store.Flights
            
            .Where(f => f.DepartureUtc >= now && f.Status != FlightStatus.Cancelled)
            .OrderBy(f => f.DepartureUtc)
            .Take(5)
            .Select(f => new
            {
                f.Id, f.FlightNumber, f.DepartureUtc, f.Gate, f.Status,
                Origin = f.Route.Origin.Code, Destination = f.Route.Destination.Code,
                Total = f.Seats.Count,
                Taken = f.Seats.Count(s => s.Status != SeatStatus.Available)
            })
            .ToListAsync(ct);

        var nextDepartures = upcoming.Select(f => new NextDepartureDto(f.Id, f.FlightNumber, f.Origin, f.Destination,
            f.DepartureUtc, f.Total == 0 ? 0 : (int)Math.Round(f.Taken * 100.0 / f.Total), f.Status.ToString(), f.Gate)).ToList();

        var activeFlights = await store.Flights.CountAsync(f => f.DepartureUtc >= now && f.Status != FlightStatus.Cancelled, ct);
        var customers = await store.Bookings.Select(b => b.UserId).Distinct().CountAsync(ct);
        var revenue30 = await store.Bookings
            .Where(b => b.CreatedAt >= todayStart.AddDays(-30) && b.Status != BookingStatus.Cancelled)
            .SumAsync(b => (decimal?)b.TotalAmount, ct) ?? 0m;

        return new DashboardDto(
            todayBookings.Count, Delta(todayBookings.Count, yesterdayBookings.Count),
            Math.Round(revenueToday, 2), Delta(revenueToday, revenueYesterday),
            loadFactor, pointsToday, businessShare, last7, nextDepartures, activeFlights, customers, Math.Round(revenue30, 2));
    }

    private static double Delta(decimal today, decimal yesterday) =>
        yesterday == 0 ? (today == 0 ? 0 : 100) : Math.Round((double)((today - yesterday) / yesterday * 100m), 1);

    public async Task<IReadOnlyList<AdminFlightDto>> FlightsAsync(DateOnly? date, CancellationToken ct = default)
    {
        var day = date ?? clock.TodayUtc;
        var (start, end) = AirportTime.DayRangeUtc(day);

        var flights = await store.Flights
            
            
            .Where(f => f.DepartureUtc >= start && f.DepartureUtc < end)
            .OrderBy(f => f.DepartureUtc)
            .ToListAsync(ct);

        var ids = flights.Select(f => f.Id).ToList();
        var seats = await store.FlightSeats
            .Where(s => ids.Contains(s.FlightId))
            .GroupBy(s => s.FlightId)
            .Select(g => new { FlightId = g.Key, Total = g.Count(), Sold = g.Count(x => x.Status == SeatStatus.Booked) })
            .ToListAsync(ct);

        var revenue = await store.Bookings
            .Where(b => ids.Contains(b.FlightId) && b.Status != BookingStatus.Cancelled)
            .GroupBy(b => b.FlightId)
            .Select(g => new { FlightId = g.Key, Amount = g.Sum(x => x.TotalAmount) })
            .ToListAsync(ct);

        return flights.Select(f =>
        {
            var s = seats.FirstOrDefault(x => x.FlightId == f.Id);
            var total = s?.Total ?? 0;
            var sold = s?.Sold ?? 0;
            return new AdminFlightDto(f.Id, f.FlightNumber, f.Route.Origin.Code, f.Route.Destination.Code,
                f.DepartureUtc, f.ArrivalUtc, f.Aircraft.Model, f.Gate, f.Status.ToString(), sold, total,
                total == 0 ? 0 : (int)Math.Round(sold * 100.0 / total),
                Math.Round(revenue.FirstOrDefault(r => r.FlightId == f.Id)?.Amount ?? 0m, 2));
        }).ToList();
    }

    public async Task SetFlightStatusAsync(int flightId, SetFlightStatusRequest request, Guid adminId, CancellationToken ct = default)
    {
        var flight = await store.Flights.FirstOrDefaultAsync(f => f.Id == flightId, ct)
            ?? throw DomainException.NotFound("Flight");

        var old = $"{flight.Status}|{flight.Gate}";
        flight.Status = request.Status;
        if (request.Gate is not null) flight.Gate = request.Gate;

        store.Add(new AuditLog
        {
            UserId = adminId, Action = "Flight.StatusChange", EntityName = nameof(Flight),
            EntityId = flightId.ToString(), OldValues = old, NewValues = $"{flight.Status}|{flight.Gate}", At = clock.UtcNow
        });

        await store.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<PricingRuleDto>> PricingRulesAsync(CancellationToken ct = default) =>
        await store.PricingRules.OrderBy(r => r.CabinClass)
            .Select(r => new PricingRuleDto(r.Id, r.CabinClass, r.BaseFee, r.RatePerKm, r.MinFare, r.EffectiveFrom, r.EffectiveTo, r.IsActive))
            .ToListAsync(ct);

    public async Task<PricingRuleDto> SavePricingRuleAsync(int? id, SavePricingRuleRequest request, Guid adminId, CancellationToken ct = default)
    {
        if (request.BaseFee < 0 || request.RatePerKm < 0 || request.MinFare < 0)
            throw new DomainException("Fare amounts cannot be negative.");

        var rule = id is null ? null : await store.PricingRules.FirstOrDefaultAsync(r => r.Id == id, ct);
        if (rule is null)
        {
            rule = new PricingRule { CabinClass = request.CabinClass };
            store.Add(rule);
        }

        var old = $"{rule.BaseFee}|{rule.RatePerKm}|{rule.MinFare}";
        rule.BaseFee = request.BaseFee;
        rule.RatePerKm = request.RatePerKm;
        rule.MinFare = request.MinFare;
        rule.EffectiveFrom = request.EffectiveFrom;
        rule.EffectiveTo = request.EffectiveTo;
        rule.IsActive = request.IsActive;

        store.Add(new AuditLog
        {
            UserId = adminId, Action = "PricingRule.Save", EntityName = nameof(PricingRule),
            EntityId = rule.Id.ToString(), OldValues = old,
            NewValues = $"{rule.BaseFee}|{rule.RatePerKm}|{rule.MinFare}", At = clock.UtcNow
        });

        await store.SaveChangesAsync(ct);
        return new PricingRuleDto(rule.Id, rule.CabinClass, rule.BaseFee, rule.RatePerKm, rule.MinFare,
            rule.EffectiveFrom, rule.EffectiveTo, rule.IsActive);
    }

    public async Task<IReadOnlyList<SeasonDto>> SeasonsAsync(CancellationToken ct = default) =>
        await store.SeasonalMultipliers.OrderBy(s => s.StartDate)
            .Select(s => new SeasonDto(s.Id, s.Name, s.NameAr, s.StartDate, s.EndDate, s.Multiplier, s.RouteId, s.IsActive))
            .ToListAsync(ct);

    public async Task<SeasonDto> SaveSeasonAsync(int? id, SaveSeasonRequest request, Guid adminId, CancellationToken ct = default)
    {
        var season = id is null ? null : await store.SeasonalMultipliers.FirstOrDefaultAsync(s => s.Id == id, ct);
        if (season is null) { season = new SeasonalMultiplier(); store.Add(season); }

        season.Name = request.Name;
        season.NameAr = request.NameAr;
        season.StartDate = request.StartDate;
        season.EndDate = request.EndDate;
        season.Multiplier = request.Multiplier;
        season.RouteId = request.RouteId;
        season.IsActive = request.IsActive;

        store.Add(new AuditLog { UserId = adminId, Action = "Season.Save", EntityName = nameof(SeasonalMultiplier), EntityId = season.Id.ToString(), NewValues = request.Name, At = clock.UtcNow });
        await store.SaveChangesAsync(ct);
        return new SeasonDto(season.Id, season.Name, season.NameAr, season.StartDate, season.EndDate, season.Multiplier, season.RouteId, season.IsActive);
    }

    public async Task<IReadOnlyList<DemandTierDto>> DemandTiersAsync(CancellationToken ct = default) =>
        await store.DemandTiers.OrderBy(d => d.MinOccupancyPct)
            .Select(d => new DemandTierDto(d.Id, d.MinOccupancyPct, d.MaxOccupancyPct, d.Multiplier))
            .ToListAsync(ct);

    public async Task<DemandTierDto> SaveDemandTierAsync(int? id, SaveDemandTierRequest request, Guid adminId, CancellationToken ct = default)
    {
        if (request.MinOccupancyPct > request.MaxOccupancyPct)
            throw new DomainException("The occupancy range is inverted.");

        var tier = id is null ? null : await store.DemandTiers.FirstOrDefaultAsync(d => d.Id == id, ct);
        if (tier is null) { tier = new DemandTier(); store.Add(tier); }

        tier.MinOccupancyPct = request.MinOccupancyPct;
        tier.MaxOccupancyPct = request.MaxOccupancyPct;
        tier.Multiplier = request.Multiplier;

        store.Add(new AuditLog { UserId = adminId, Action = "DemandTier.Save", EntityName = nameof(DemandTier), EntityId = tier.Id.ToString(), At = clock.UtcNow });
        await store.SaveChangesAsync(ct);
        return new DemandTierDto(tier.Id, tier.MinOccupancyPct, tier.MaxOccupancyPct, tier.Multiplier);
    }

    public async Task<IReadOnlyList<TaxRuleDto>> TaxRulesAsync(CancellationToken ct = default) =>
        await store.TaxRules.OrderBy(t => t.Id)
            .Select(t => new TaxRuleDto(t.Id, t.Name, t.Type, t.Value, t.AppliesPerTicket, t.IsActive))
            .ToListAsync(ct);

    public async Task<TaxRuleDto> SaveTaxRuleAsync(int? id, SaveTaxRuleRequest request, Guid adminId, CancellationToken ct = default)
    {
        var tax = id is null ? null : await store.TaxRules.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (tax is null) { tax = new TaxRule(); store.Add(tax); }

        tax.Name = request.Name;
        tax.Type = request.Type;
        tax.Value = request.Value;
        tax.AppliesPerTicket = request.AppliesPerTicket;
        tax.IsActive = request.IsActive;

        store.Add(new AuditLog { UserId = adminId, Action = "TaxRule.Save", EntityName = nameof(TaxRule), EntityId = tax.Id.ToString(), At = clock.UtcNow });
        await store.SaveChangesAsync(ct);
        return new TaxRuleDto(tax.Id, tax.Name, tax.Type, tax.Value, tax.AppliesPerTicket, tax.IsActive);
    }

    public async Task<IReadOnlyList<PassengerDiscountDto>> PassengerDiscountsAsync(CancellationToken ct = default) =>
        await store.PassengerDiscounts.OrderBy(p => p.PassengerType)
            .Select(p => new PassengerDiscountDto(p.Id, p.PassengerType, p.MinAge, p.MaxAge, p.FareFactor, p.NeedsSeat))
            .ToListAsync(ct);

    public async Task<PassengerDiscountDto> SavePassengerDiscountAsync(int? id, SavePassengerDiscountRequest request, Guid adminId, CancellationToken ct = default)
    {
        var row = id is null ? null : await store.PassengerDiscounts.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (row is null) { row = new PassengerDiscount(); store.Add(row); }

        row.PassengerType = request.PassengerType;
        row.MinAge = request.MinAge;
        row.MaxAge = request.MaxAge;
        row.FareFactor = request.FareFactor;
        row.NeedsSeat = request.NeedsSeat;

        store.Add(new AuditLog { UserId = adminId, Action = "PassengerDiscount.Save", EntityName = nameof(PassengerDiscount), EntityId = row.Id.ToString(), At = clock.UtcNow });
        await store.SaveChangesAsync(ct);
        return new PassengerDiscountDto(row.Id, row.PassengerType, row.MinAge, row.MaxAge, row.FareFactor, row.NeedsSeat);
    }

    public async Task<IReadOnlyList<CancellationPolicyDto>> CancellationPoliciesAsync(CancellationToken ct = default) =>
        await store.CancellationPolicies.OrderByDescending(p => p.MinHoursBeforeDeparture)
            .Select(p => new CancellationPolicyDto(p.Id, p.MinHoursBeforeDeparture, p.RefundPercent, p.Description, p.DescriptionAr))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<RevenueReportDto>> RevenueReportAsync(int days, CancellationToken ct = default)
    {
        days = Math.Clamp(days, 1, 90);
        var today = clock.TodayUtc;
        var (start, _) = AirportTime.DayRangeUtc(today.AddDays(-(days - 1)));

        var bookings = await store.Bookings
            .Where(b => b.CreatedAt >= start && b.Status != BookingStatus.Cancelled)
            .Select(b => new { b.CreatedAt, b.TotalAmount, b.Passengers.Count })
            .ToListAsync(ct);

        var rows = new List<RevenueReportDto>();
        for (var i = 0; i < days; i++)
        {
            var day = today.AddDays(-(days - 1 - i));
            var (ds, de) = AirportTime.DayRangeUtc(day);
            var dayBookings = bookings.Where(b => b.CreatedAt >= ds && b.CreatedAt < de).ToList();
            rows.Add(new RevenueReportDto(day, Math.Round(dayBookings.Sum(b => b.TotalAmount), 2),
                dayBookings.Count, dayBookings.Sum(b => b.Count)));
        }
        return rows;
    }

    public async Task<IReadOnlyList<LoadFactorRowDto>> LoadFactorReportAsync(int days, CancellationToken ct = default)
    {
        days = Math.Clamp(days, 1, 90);
        var today = clock.TodayUtc;
        var (start, _) = AirportTime.DayRangeUtc(today.AddDays(-days));
        var (_, end) = AirportTime.DayRangeUtc(today.AddDays(days));

        var flights = await store.Flights
            
            .Where(f => f.DepartureUtc >= start && f.DepartureUtc < end)
            .Select(f => new
            {
                Route = f.Route.Origin.Code + " -> " + f.Route.Destination.Code,
                f.Id,
                Total = f.Seats.Count,
                Sold = f.Seats.Count(s => s.Status == SeatStatus.Booked)
            })
            .ToListAsync(ct);

        var revenue = await store.Bookings
            .Where(b => b.Status != BookingStatus.Cancelled && b.Flight.DepartureUtc >= start && b.Flight.DepartureUtc < end)
            .GroupBy(b => b.Flight.Route.Origin.Code + " -> " + b.Flight.Route.Destination.Code)
            .Select(g => new { Route = g.Key, Amount = g.Sum(x => x.TotalAmount) })
            .ToListAsync(ct);

        return flights.GroupBy(f => f.Route)
            .Select(g => new LoadFactorRowDto(g.Key, g.Count(), g.Sum(x => x.Sold), g.Sum(x => x.Total),
                g.Sum(x => x.Total) == 0 ? 0 : Math.Round(g.Sum(x => x.Sold) * 100m / g.Sum(x => x.Total), 1),
                Math.Round(revenue.FirstOrDefault(r => r.Route == g.Key)?.Amount ?? 0m, 2)))
            .OrderByDescending(r => r.SeatsSold)
            .ToList();
    }

    public async Task<IReadOnlyList<AdminBookingRowDto>> BookingsAsync(string? search, CancellationToken ct = default)
    {
        var query = store.Bookings.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpper();
            query = query.Where(b => b.Pnr.Contains(term) || b.ContactEmail.ToUpper().Contains(term)
                                     || b.ContactPhone.Contains(term) || b.User.FullName.ToUpper().Contains(term));
        }

        return await query.OrderByDescending(b => b.CreatedAt).Take(100)
            .Select(b => new AdminBookingRowDto(b.Pnr, b.User.FullName, b.ContactEmail,
                b.Flight.Route.Origin.Code + " -> " + b.Flight.Route.Destination.Code,
                b.Flight.DepartureUtc, b.Flight.FlightNumber, b.CabinClass.ToString(), b.Status.ToString(),
                b.Passengers.Count, b.TotalAmount, b.CreatedAt))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<CustomerRowDto>> CustomersAsync(CancellationToken ct = default) =>
        await store.Users
            .OrderByDescending(u => u.CreatedAt)
            .Take(100)
            .Select(u => new CustomerRowDto(u.Id, u.FullName, u.Email ?? string.Empty, u.PhoneNumber,
                u.Loyalty != null ? u.Loyalty.Tier.Name : "Blue",
                u.Loyalty != null ? u.Loyalty.PointsBalance : 0,
                u.Loyalty != null ? u.Loyalty.LifetimePoints : 0,
                u.Bookings.Count, u.CreatedAt))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<LoyaltyRowDto>> LoyaltyAsync(CancellationToken ct = default)
    {
        var tiers = await store.LoyaltyTiers.OrderBy(t => t.MinLifetimePoints).ToListAsync(ct);
        var accounts = await store.LoyaltyAccounts.ToListAsync(ct);

        return tiers.Select(t =>
        {
            var members = accounts.Where(a => a.TierId == t.Id).ToList();
            return new LoyaltyRowDto(t.Name, members.Count, members.Sum(a => a.PointsBalance), members.Sum(a => a.LifetimePoints));
        }).ToList();
    }
}
