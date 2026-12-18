using NileWings.Domain.Entities;

namespace NileWings.Application.Abstractions;

/// <summary>
/// The persistence surface the application layer is allowed to see. Nothing here mentions a
/// database, a provider or a schema: it is the seam the data layer plugs into.
///
/// The database layer is intentionally absent from this build. <c>InMemoryStore</c> in
/// Infrastructure satisfies the interface with empty collections so the site boots and the pages
/// render; it holds no data. Whoever owns the database implements this interface and registers
/// their implementation in <c>AddInfrastructure</c>. README.md describes the contract.
/// </summary>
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

    /// <summary>Stages a new row. The store assigns its key.</summary>
    void Add<T>(T entity) where T : class;

    void AddRange<T>(IEnumerable<T> entities) where T : class;

    void Remove<T>(T entity) where T : class;

    /// <summary>Flushes staged changes. A real store writes them; the in-memory one already has them.</summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Applies a state change to every flight seat matching <paramref name="match"/> and returns
    /// how many rows changed. This is the double-booking guard: a SQL store must translate it to a
    /// single conditional UPDATE ... WHERE, so two customers claiming one seat cannot both win.
    /// </summary>
    Task<int> UpdateFlightSeatsAsync(
        Func<FlightSeat, bool> match,
        Action<FlightSeat> update,
        CancellationToken cancellationToken = default);
}
