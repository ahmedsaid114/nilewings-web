namespace NileWings.Data
{
    /// <summary>
    /// The persistence surface the whole application is allowed to see. Nothing here mentions a
    /// provider or a schema: it is the seam the database layer plugs into.
    ///
    /// The database layer is intentionally absent from this project. <see cref="InMemoryStore"/>
    /// satisfies the interface with empty collections so the site builds and runs; it holds no
    /// data. Whoever owns the database implements this interface and registers it in Program.cs.
    /// README.md describes the contract.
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
        IQueryable<AuditLog> AuditLogs { get; }

        /// <summary>The queryable set for one entity type. Repositories are built on this.</summary>
        IQueryable<T> Set<T>() where T : class;

        /// <summary>Stages a new row. The store assigns its key.</summary>
        Task<T> AddAsync<T>(T entity) where T : class;

        void Remove<T>(T entity) where T : class;

        /// <summary>Flushes staged changes. A real store writes them; the in-memory one already has them.</summary>
        Task<int> CommitAsync();

        /// <summary>
        /// Applies a state change to every flight seat matching <paramref name="match"/> and returns
        /// how many rows changed. This is the double-booking guard: a SQL store must translate it to a
        /// single conditional UPDATE ... WHERE, so two customers claiming one seat cannot both win.
        /// </summary>
        Task<int> UpdateFlightSeatsAsync(Func<FlightSeat, bool> match, Action<FlightSeat> update);
    }
}
