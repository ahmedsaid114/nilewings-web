using NileWings.Domain.Enums;

namespace NileWings.Application.Dtos;

public sealed record DailyPointDto(DateOnly Date, int Bookings, decimal Revenue);

public sealed record NextDepartureDto(int FlightId, string FlightNumber, string OriginCode, string DestinationCode,
    DateTime DepartureUtc, int OccupancyPercent, string Status, string? Gate);

public sealed record DashboardDto(
    int BookingsToday, double BookingsDeltaPercent, decimal RevenueToday, double RevenueDeltaPercent,
    decimal LoadFactorPercent, int PointsIssuedToday, double BusinessCabinSharePercent,
    IReadOnlyList<DailyPointDto> Last7Days, IReadOnlyList<NextDepartureDto> NextDepartures,
    int ActiveFlights, int CustomersTotal, decimal Revenue30Days);

public sealed record AdminFlightDto(int Id, string FlightNumber, string OriginCode, string DestinationCode,
    DateTime DepartureUtc, DateTime ArrivalUtc, string AircraftModel, string? Gate, string Status,
    int SeatsSold, int TotalSeats, int OccupancyPercent, decimal Revenue);

public sealed record SetFlightStatusRequest(FlightStatus Status, string? Gate);

public sealed record PricingRuleDto(int Id, CabinClass CabinClass, decimal BaseFee, decimal RatePerKm,
    decimal MinFare, DateOnly EffectiveFrom, DateOnly? EffectiveTo, bool IsActive);

public sealed record SavePricingRuleRequest(CabinClass CabinClass, decimal BaseFee, decimal RatePerKm,
    decimal MinFare, DateOnly EffectiveFrom, DateOnly? EffectiveTo, bool IsActive);

public sealed record SeasonDto(int Id, string Name, string NameAr, DateOnly StartDate, DateOnly EndDate,
    decimal Multiplier, int? RouteId, bool IsActive);

public sealed record SaveSeasonRequest(string Name, string NameAr, DateOnly StartDate, DateOnly EndDate,
    decimal Multiplier, int? RouteId, bool IsActive);

public sealed record DemandTierDto(int Id, byte MinOccupancyPct, byte MaxOccupancyPct, decimal Multiplier);
public sealed record SaveDemandTierRequest(byte MinOccupancyPct, byte MaxOccupancyPct, decimal Multiplier);

public sealed record TaxRuleDto(int Id, string Name, TaxType Type, decimal Value, bool AppliesPerTicket, bool IsActive);
public sealed record SaveTaxRuleRequest(string Name, TaxType Type, decimal Value, bool AppliesPerTicket, bool IsActive);

public sealed record PassengerDiscountDto(int Id, PassengerType PassengerType, byte MinAge, byte MaxAge,
    decimal FareFactor, bool NeedsSeat);
public sealed record SavePassengerDiscountRequest(PassengerType PassengerType, byte MinAge, byte MaxAge,
    decimal FareFactor, bool NeedsSeat);

public sealed record CancellationPolicyDto(int Id, int MinHoursBeforeDeparture, byte RefundPercent,
    string Description, string DescriptionAr);

public sealed record RevenueReportDto(DateOnly Date, decimal Revenue, int Bookings, int Passengers);

public sealed record LoadFactorRowDto(string Route, int Flights, int SeatsSold, int SeatsTotal,
    decimal LoadFactorPercent, decimal Revenue);

public sealed record AdminBookingRowDto(string Pnr, string CustomerName, string CustomerEmail, string Route,
    DateTime DepartureUtc, string FlightNumber, string Cabin, string Status, int Passengers,
    decimal TotalAmount, DateTime CreatedAt);

public sealed record CustomerRowDto(Guid Id, string FullName, string Email, string? Phone,
    string Tier, int PointsBalance, int LifetimePoints, int Bookings, DateTime JoinedAt);

public sealed record LoyaltyRowDto(string Tier, int Members, int PointsOutstanding, int LifetimePoints);

public sealed record SimulateRequest(int RouteId, CabinClass Cabin, decimal OccupancyPercent, DateOnly Date, int PointsToUse);
