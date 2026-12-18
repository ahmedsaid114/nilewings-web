using NileWings.Domain.Enums;

namespace NileWings.Application.Dtos;

public sealed record AirportDto(int Id, string Code, string Name, string City, string CityAr);

public sealed record PopularRouteDto(
    string OriginCode, string DestinationCode, string OriginCity, string DestinationCity,
    string OriginCityAr, string DestinationCityAr, decimal DistanceKm, decimal FromPrice, int DurationMin);

public sealed record FlightCardDto(
    int Id, string FlightNumber, DateTime DepartureUtc, DateTime ArrivalUtc, int DurationMin,
    decimal DistanceKm, CabinClass Cabin, decimal PricePerAdult, decimal TotalForParty,
    int PointsEarned, string AircraftModel, int SeatsAvailable, int TotalSeats, string Status);

public sealed record FlightSearchResult(
    string OriginCode, string DestinationCode, string OriginCity, string DestinationCity,
    DateOnly Date, decimal DistanceKm, int PassengerCount, CabinClass Cabin, IReadOnlyList<FlightCardDto> Flights);

public sealed record PriceCalendarDay(DateOnly Date, decimal FromPrice, int FlightCount);

public sealed record FlightDetailDto(
    int Id, string FlightNumber, AirportDto Origin, AirportDto Destination, DateTime DepartureUtc,
    DateTime ArrivalUtc, int DurationMin, decimal DistanceKm, string AircraftModel, string? Gate,
    string Status, int SeatsAvailable, int TotalSeats);

public sealed record SeatMapSeat(
    long FlightSeatId, string SeatNumber, int Row, char Column, CabinClass Cabin,
    bool IsWindow, bool IsAisle, bool IsExitRow, string Status, decimal Price, bool IsMine);

public sealed record SeatMapDto(
    int FlightId, string FlightNumber, string OriginCode, string DestinationCode,
    string AircraftModel, int BusinessRows, int EconomyRows, string BusinessLayout, string EconomyLayout,
    IReadOnlyList<SeatMapSeat> Seats, DateTime? HeldUntilUtc);
