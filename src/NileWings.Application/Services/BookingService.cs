using NileWings.Application.Data;
using NileWings.Application.Abstractions;
using NileWings.Application.Dtos;
using NileWings.Domain.Common;
using NileWings.Domain.Entities;
using NileWings.Domain.Enums;
using NileWings.Domain.Rules;

namespace NileWings.Application.Services;

public interface IBookingService
{
    Task<BookingDetailDto> CreateAsync(CreateBookingRequest request, Guid userId, CancellationToken ct = default);
    Task<BookingDetailDto> PayAsync(string pnr, Guid userId, PaymentMethod method, string idempotencyKey, CancellationToken ct = default);
    Task<BookingDetailDto> GetAsync(string pnr, Guid? userId, bool isStaff, CancellationToken ct = default);
    Task<IReadOnlyList<BookingSummaryDto>> MyAsync(Guid userId, CancellationToken ct = default);
    Task<CancelResult> CancelAsync(string pnr, Guid? userId, bool isStaff, CancellationToken ct = default);
    Task<BookingDetailDto> CheckInAsync(string pnr, Guid? userId, bool isStaff, CancellationToken ct = default);
    Task<Booking> GetEntityAsync(string pnr, Guid? userId, bool isStaff, CancellationToken ct = default);
}

public sealed class BookingService(
    INileWingsStore store,
    IPricingService pricing,
    ILoyaltyService loyalty,
    IPaymentGateway payments,
    IEmailSender email,
    IClock clock) : IBookingService
{
    public static readonly TimeSpan PendingWindow = TimeSpan.FromMinutes(15);
    private const string PnrAlphabet = "ACDEFGHJKLMNPQRSTUVWXYZ23456789";

    public async Task<BookingDetailDto> CreateAsync(CreateBookingRequest request, Guid userId, CancellationToken ct = default)
    {
        if (request.Passengers.Count is 0 or > 9)
            throw new DomainException("A booking can hold between 1 and 9 passengers.");

        var flight = await store.Flights
            .FirstOrDefaultAsync(f => f.Id == request.FlightId, ct)
            ?? throw DomainException.NotFound("Flight");

        if (flight.DepartureUtc <= clock.UtcNow)
            throw new DomainException("That flight has already departed.");

        var adults = request.Passengers.Count(p => p.PassengerType == PassengerType.Adult);
        var infants = request.Passengers.Count(p => p.PassengerType == PassengerType.Infant);
        if (infants > adults)
            throw new DomainException("Each infant must travel with an adult.");

        var seatNeeded = request.Passengers.Count(p => p.PassengerType != PassengerType.Infant);
        if (request.FlightSeatIds.Count != seatNeeded)
            throw new DomainException($"Select {seatNeeded} seat(s) for this party.");

        var config = await pricing.LoadConfigAsync(userId, ct);
        var (totalSeats, takenSeats) = await pricing.SeatCountsAsync(flight.Id, ct);
        var balance = await store.LoyaltyAccounts
            .Where(a => a.UserId == userId).Select(a => a.PointsBalance).FirstOrDefaultAsync(ct);

        var fare = FareCalculator.Calculate(config, request.Cabin, flight.Route.DistanceKm,
            DateOnly.FromDateTime(flight.DepartureUtc), flight.RouteId, totalSeats, takenSeats,
            request.Passengers.Select(p => p.PassengerType).ToList(), request.PointsToUse, balance);

        // Claim every seat atomically. A seat that is available, or already held by this same
        // customer and not yet expired, is ours; anything else means someone beat us to it.
        var now = clock.UtcNow;
        foreach (var seatId in request.FlightSeatIds.Distinct())
        {
            var claimed = await store.UpdateFlightSeatsAsync(
                x => x.Id == seatId && x.FlightId == flight.Id &&
                     (x.Status == SeatStatus.Available ||
                      (x.Status == SeatStatus.Held && x.HeldByUserId == userId && x.HeldUntilUtc > now)),
                x =>
                {
                    x.Status = SeatStatus.Booked;
                    x.HeldByUserId = userId;
                    x.HeldUntilUtc = null;
                }, ct);

            if (claimed == 0)
                throw DomainException.Conflict("One of the selected seats was taken while you were booking. Please choose again.");
        }

        var booking = new Booking
        {
            Pnr = await NewPnrAsync(ct),
            UserId = userId,
            FlightId = flight.Id,
            CabinClass = request.Cabin,
            Status = BookingStatus.Pending,
            FareTotal = fare.FareTotal,
            TaxTotal = fare.TaxTotal,
            PointsDiscount = fare.PointsDiscount,
            TotalAmount = fare.Total,
            PointsUsed = fare.PointsDiscount == 0m ? 0 : LoyaltyRules.PointsForDiscount(fare.PointsDiscount),
            PointsEarned = fare.PointsEarned,
            ContactEmail = request.ContactEmail,
            ContactPhone = request.ContactPhone,
            CreatedAt = now,
            ExpiresAt = now.Add(PendingWindow)
        };
        store.Add(booking);
        await store.SaveChangesAsync(ct);

        var seatQueue = new Queue<long>(request.FlightSeatIds);
        foreach (var input in request.Passengers)
        {
            var passenger = new Passenger
            {
                BookingId = booking.Id,
                FirstName = input.FirstName.Trim(),
                LastName = input.LastName.Trim(),
                Gender = input.Gender,
                DateOfBirth = input.DateOfBirth,
                PassengerType = input.PassengerType,
                DocumentType = input.DocumentType,
                DocumentNumber = input.DocumentNumber.Trim()
            };
            store.Add(passenger);
            await store.SaveChangesAsync(ct);

            var factor = config.PassengerFactors.TryGetValue(input.PassengerType, out var f) ? f : 1m;
            var ticket = new Ticket
            {
                BookingId = booking.Id,
                FlightId = flight.Id,
                PassengerId = passenger.Id,
                FlightSeatId = input.PassengerType == PassengerType.Infant ? null : seatQueue.Dequeue(),
                TicketNumber = await NewTicketNumberAsync(ct),
                CabinClass = request.Cabin,
                FareAmount = Math.Round(fare.FareTotal * factor / request.Passengers.Sum(p => config.PassengerFactors[p.PassengerType]), 2),
                TaxAmount = Math.Round(fare.TaxTotal / request.Passengers.Count, 2),
                Status = TicketStatus.Issued,
                BaggageAllowanceKg = (byte)(input.PassengerType == PassengerType.Infant ? 0 : 20)
            };
            store.Add(ticket);
        }
        await store.SaveChangesAsync(ct);

        if (booking.PointsUsed > 0)
            await loyalty.RedeemAsync(userId, booking.Id, booking.PointsUsed, ct);

        return await GetAsync(booking.Pnr, userId, false, ct);
    }

    public async Task<BookingDetailDto> PayAsync(string pnr, Guid userId, PaymentMethod method, string idempotencyKey, CancellationToken ct = default)
    {
        var booking = await LoadBookingAsync(pnr, ct);
        if (booking.UserId != userId) throw DomainException.Forbidden("This booking belongs to another customer.");

        if (booking.Status is BookingStatus.Confirmed or BookingStatus.CheckedIn)
            return await GetAsync(pnr, userId, false, ct);

        if (booking.Status != BookingStatus.Pending)
            throw DomainException.Conflict($"This booking is {booking.Status} and cannot be paid.");

        if (booking.ExpiresAt is not null && booking.ExpiresAt < clock.UtcNow)
            throw DomainException.Conflict("The 15-minute hold expired. Please start the booking again.");

        var existing = await store.Payments.FirstOrDefaultAsync(p => p.IdempotencyKey == idempotencyKey, ct);
        if (existing is not null && existing.Status == PaymentStatus.Succeeded)
            return await GetAsync(pnr, userId, false, ct);

        var payment = existing ?? new Payment
        {
            BookingId = booking.Id,
            Amount = booking.TotalAmount,
            Method = method,
            Status = PaymentStatus.Pending,
            IdempotencyKey = idempotencyKey,
            CreatedAt = clock.UtcNow
        };
        if (existing is null) store.Add(payment);
        await store.SaveChangesAsync(ct);

        var result = await payments.ChargeAsync(booking.TotalAmount, booking.Currency, method.ToString(), idempotencyKey, ct);
        if (!result.Succeeded)
        {
            payment.Status = PaymentStatus.Failed;
            await store.SaveChangesAsync(ct);
            throw new DomainException(result.FailureReason ?? "The payment was declined.", 402);
        }

        var now = clock.UtcNow;
        payment.Status = PaymentStatus.Succeeded;
        payment.ProviderRef = result.ProviderRef;
        payment.PaidAt = now;

        booking.Status = BookingStatus.Confirmed;
        booking.ConfirmedAt = now;
        booking.ExpiresAt = null;

        foreach (var ticket in booking.Tickets) ticket.Status = TicketStatus.Issued;
        await store.SaveChangesAsync(ct);

        var distance = booking.Flight.Route.DistanceKm;
        var earnCount = booking.Passengers.Count(p => p.PassengerType != PassengerType.Infant);
        await loyalty.EarnAsync(booking.UserId, booking.Id, distance, booking.CabinClass, earnCount,
            $"{booking.Flight.Route.Origin.Code} -> {booking.Flight.Route.Destination.Code} ({booking.Pnr})", ct);

        await email.SendAsync(booking.ContactEmail, $"NileWings booking {booking.Pnr} confirmed",
            $"<p>Your booking {booking.Pnr} is confirmed. Total {booking.TotalAmount:0.00} EGP.</p>", ct);

        return await GetAsync(pnr, userId, false, ct);
    }

    public async Task<BookingDetailDto> GetAsync(string pnr, Guid? userId, bool isStaff, CancellationToken ct = default)
    {
        var booking = await LoadBookingAsync(pnr, ct);
        if (!isStaff && (userId is null || booking.UserId != userId))
            throw DomainException.Forbidden("This booking belongs to another customer.");

        return await ToDetailAsync(booking, ct);
    }

    public async Task<IReadOnlyList<BookingSummaryDto>> MyAsync(Guid userId, CancellationToken ct = default)
    {
        return await store.Bookings
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => new BookingSummaryDto(
                b.Pnr, b.Flight.Route.Origin.Code, b.Flight.Route.Destination.Code,
                b.Flight.Route.Origin.City, b.Flight.Route.Destination.City,
                b.Flight.DepartureUtc, b.Flight.ArrivalUtc, b.Flight.FlightNumber,
                b.Status, b.TotalAmount, b.Passengers.Count, b.CabinClass, b.ExpiresAt))
            .ToListAsync(ct);
    }

    public async Task<CancelResult> CancelAsync(string pnr, Guid? userId, bool isStaff, CancellationToken ct = default)
    {
        var booking = await LoadBookingAsync(pnr, ct);
        if (!isStaff && (userId is null || booking.UserId != userId))
            throw DomainException.Forbidden("This booking belongs to another customer.");

        if (booking.Status is BookingStatus.Cancelled or BookingStatus.Completed or BookingStatus.Expired)
            throw DomainException.Conflict($"This booking is already {booking.Status}.");

        var now = clock.UtcNow;
        var hours = (booking.Flight.DepartureUtc - now).TotalHours;

        var policies = await store.CancellationPolicies.OrderByDescending(p => p.MinHoursBeforeDeparture).ToListAsync(ct);
        var policy = policies.FirstOrDefault(p => hours >= p.MinHoursBeforeDeparture) ?? policies.LastOrDefault();
        var refundPercent = booking.Status == BookingStatus.Pending ? (byte)100 : policy?.RefundPercent ?? 0;

        var refundable = booking.Status == BookingStatus.Pending ? 0m : Math.Round(booking.TotalAmount * refundPercent / 100m, 2);

        var seatIds = booking.Tickets.Where(t => t.FlightSeatId is not null).Select(t => t.FlightSeatId!.Value).ToList();
        if (seatIds.Count > 0)
        {
            await store.UpdateFlightSeatsAsync(
                s => seatIds.Contains(s.Id),
                s =>
                {
                    s.Status = SeatStatus.Available;
                    s.HeldByUserId = null;
                    s.HeldUntilUtc = null;
                }, ct);
        }

        foreach (var ticket in booking.Tickets)
            ticket.Status = refundable > 0 ? TicketStatus.Refunded : TicketStatus.Cancelled;

        foreach (var payment in booking.Payments.Where(p => p.Status == PaymentStatus.Succeeded))
        {
            if (refundable > 0)
            {
                await payments.RefundAsync(payment.ProviderRef ?? string.Empty, refundable, ct);
                payment.RefundedAmount = refundable;
                payment.Status = refundable >= payment.Amount ? PaymentStatus.Refunded : PaymentStatus.PartiallyRefunded;
            }
        }

        booking.Status = BookingStatus.Cancelled;
        booking.CancelledAt = now;

        var pointsUsed = booking.PointsUsed;
        await store.SaveChangesAsync(ct);
        await loyalty.ReverseBookingAsync(booking.UserId, booking.Id, ct);

        await email.SendAsync(booking.ContactEmail, $"NileWings booking {booking.Pnr} cancelled",
            $"<p>Booking {booking.Pnr} has been cancelled. Refund: {refundable:0.00} EGP ({refundPercent}%).</p>", ct);

        return new CancelResult(booking.Pnr, booking.Status, refundPercent, refundable, pointsUsed);
    }

    public async Task<BookingDetailDto> CheckInAsync(string pnr, Guid? userId, bool isStaff, CancellationToken ct = default)
    {
        var booking = await LoadBookingAsync(pnr, ct);
        if (!isStaff && (userId is null || booking.UserId != userId))
            throw DomainException.Forbidden("This booking belongs to another customer.");

        if (booking.Status != BookingStatus.Confirmed)
            throw DomainException.Conflict($"Only confirmed bookings can be checked in (this one is {booking.Status}).");

        var now = clock.UtcNow;
        var hoursToDeparture = (booking.Flight.DepartureUtc - now).TotalHours;
        if (hoursToDeparture > 24)
            throw new DomainException("Check-in opens 24 hours before departure.");
        if (hoursToDeparture < 1)
            throw new DomainException("Check-in closed one hour before departure.");

        foreach (var ticket in booking.Tickets)
        {
            ticket.Status = TicketStatus.CheckedIn;
            ticket.CheckedInAt = now;
        }

        booking.Status = BookingStatus.CheckedIn;
        await store.SaveChangesAsync(ct);
        return await ToDetailAsync(booking, ct);
    }

    public async Task<Booking> GetEntityAsync(string pnr, Guid? userId, bool isStaff, CancellationToken ct = default)
    {
        var booking = await LoadBookingAsync(pnr, ct);
        if (!isStaff && (userId is null || booking.UserId != userId))
            throw DomainException.Forbidden("This booking belongs to another customer.");
        return booking;
    }

    private async Task<Booking> LoadBookingAsync(string pnr, CancellationToken ct) =>
        await store.Bookings
            
            
            
            
            
            .FirstOrDefaultAsync(b => b.Pnr == pnr.ToUpper(), ct)
        ?? throw DomainException.NotFound("Booking");

    private async Task<BookingDetailDto> ToDetailAsync(Booking b, CancellationToken ct)
    {
        var now = clock.UtcNow;
        var tickets = b.Tickets
            .OrderBy(t => t.PassengerId)
            .Select(t =>
            {
                var passenger = b.Passengers.First(p => p.Id == t.PassengerId);
                return new TicketDto(t.Id, t.TicketNumber, $"{passenger.FirstName} {passenger.LastName}",
                    t.FlightSeat?.Seat?.SeatNumber, t.CabinClass, t.FareAmount, t.TaxAmount, t.Status.ToString(), t.BaggageAllowanceKg);
            }).ToList();

        var payment = b.Payments.OrderByDescending(p => p.Id).FirstOrDefault();
        var hoursToDeparture = (b.Flight.DepartureUtc - now).TotalHours;

        return new BookingDetailDto(
            b.Pnr, b.Flight.Route.Origin.Code, b.Flight.Route.Destination.Code,
            b.Flight.Route.Origin.City, b.Flight.Route.Destination.City,
            b.Flight.DepartureUtc, b.Flight.ArrivalUtc, b.Flight.FlightNumber, b.Flight.Aircraft.Model, b.Flight.Gate,
            b.Status, b.CabinClass, b.FareTotal, b.TaxTotal, b.PointsDiscount, b.TotalAmount,
            b.PointsUsed, b.PointsEarned, b.ContactEmail, b.ContactPhone,
            b.CreatedAt, b.ExpiresAt, b.ConfirmedAt, b.CancelledAt,
            b.Flight.Route.EstimatedDurationMin, b.Flight.Route.DistanceKm, tickets,
            payment?.Method.ToString(), payment?.Status.ToString(), payment?.RefundedAmount ?? 0m,
            CanCheckIn: b.Status == BookingStatus.Confirmed && hoursToDeparture is <= 24 and >= 1,
            CanCancel: b.Status is BookingStatus.Pending or BookingStatus.Confirmed or BookingStatus.CheckedIn,
            CanPay: b.Status == BookingStatus.Pending && b.ExpiresAt > now);
    }

    private async Task<string> NewPnrAsync(CancellationToken ct)
    {
        for (var attempt = 0; attempt < 20; attempt++)
        {
            var chars = new char[6];
            for (var i = 0; i < 6; i++) chars[i] = PnrAlphabet[Random.Shared.Next(PnrAlphabet.Length)];
            var pnr = new string(chars);
            if (!await store.Bookings.AnyAsync(b => b.Pnr == pnr, ct)) return pnr;
        }
        throw new DomainException("Could not allocate a booking reference.", 500);
    }

    private async Task<string> NewTicketNumberAsync(CancellationToken ct)
    {
        for (var attempt = 0; attempt < 20; attempt++)
        {
            var candidate = $"NW-{clock.UtcNow.Year}-{Random.Shared.Next(1_000_000, 9_999_999)}";
            if (!await store.Tickets.AnyAsync(t => t.TicketNumber == candidate, ct)) return candidate;
        }
        throw new DomainException("Could not allocate a ticket number.", 500);
    }
}
