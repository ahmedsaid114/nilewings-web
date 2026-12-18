using NileWings.Domain.Enums;

namespace NileWings.Application.Dtos;

public sealed record QuoteLineDto(string Code, string LabelEn, string LabelAr, decimal Amount);

public sealed record QuoteRequest(int FlightId, CabinClass Cabin, IReadOnlyList<PassengerType> Passengers, int PointsToUse);

public sealed record QuoteDto(
    int FlightId, decimal DistanceKm, decimal FarePerAdult, decimal FareTotal, decimal TaxTotal,
    decimal PointsDiscount, decimal Total, int PointsEarnedEstimate,
    decimal SeasonMultiplier, decimal DemandMultiplier, decimal OccupancyPercent,
    int MaxRedeemablePoints, int PointsBalance, IReadOnlyList<QuoteLineDto> Lines);

public sealed record PassengerInput(
    string FirstName, string LastName, DateOnly DateOfBirth, PassengerType PassengerType,
    string DocumentNumber, DocumentType DocumentType, Gender Gender);

public sealed record CreateBookingRequest(
    int FlightId, CabinClass Cabin, IReadOnlyList<PassengerInput> Passengers,
    IReadOnlyList<long> FlightSeatIds, int PointsToUse, string ContactEmail, string ContactPhone);

public sealed record PayRequest(PaymentMethod Method);

public sealed record TicketDto(
    int Id, string TicketNumber, string PassengerName, string? SeatNumber, CabinClass Cabin,
    decimal FareAmount, decimal TaxAmount, string Status, byte BaggageAllowanceKg);

public sealed record BookingSummaryDto(
    string Pnr, string OriginCode, string DestinationCode, string OriginCity, string DestinationCity,
    DateTime DepartureUtc, DateTime ArrivalUtc, string FlightNumber, BookingStatus Status,
    decimal TotalAmount, int PassengerCount, CabinClass Cabin, DateTime? ExpiresAt);

public sealed record BookingDetailDto(
    string Pnr, string OriginCode, string DestinationCode, string OriginCity, string DestinationCity,
    DateTime DepartureUtc, DateTime ArrivalUtc, string FlightNumber, string AircraftModel, string? Gate,
    BookingStatus Status, CabinClass Cabin, decimal FareTotal, decimal TaxTotal, decimal PointsDiscount,
    decimal TotalAmount, int PointsUsed, int PointsEarned, string ContactEmail, string ContactPhone,
    DateTime CreatedAt, DateTime? ExpiresAt, DateTime? ConfirmedAt, DateTime? CancelledAt,
    int DurationMin, decimal DistanceKm, IReadOnlyList<TicketDto> Tickets, string? PaymentMethod,
    string? PaymentStatus, decimal RefundedAmount, bool CanCheckIn, bool CanCancel, bool CanPay);

public sealed record CancelResult(string Pnr, BookingStatus Status, byte RefundPercent, decimal RefundAmount, decimal PointsRefunded);
