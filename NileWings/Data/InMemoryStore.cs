using System.Collections;

namespace NileWings.Data
{
    /// <summary>
    /// Placeholder store: it satisfies <see cref="INileWingsStore"/> so the site builds and every
    /// page renders, and it holds <b>no data at all</b>. Nothing is seeded and nothing is preloaded:
    /// no demo airports, flights, bookings, users or pricing rules exist, so list screens come back
    /// empty until the real data layer is plugged in.
    ///
    /// Rows written through it live in process memory and disappear on restart. It also leaves
    /// navigation properties alone, because it has no related rows to point them at; a real store
    /// replaces this class and fills them in.
    /// </summary>
    public class InMemoryStore : INileWingsStore
    {
        private readonly object _gate = new();
        private readonly Dictionary<Type, object> _tables;
        private int _nextIntId = 1;
        private long _nextLongId = 1;

        public InMemoryStore()
        {
            _tables = new Dictionary<Type, object>
            {
                [typeof(ApplicationUser)] = new List<ApplicationUser>(),
                [typeof(Airport)] = new List<Airport>(),
                [typeof(Route)] = new List<Route>(),
                [typeof(Aircraft)] = new List<Aircraft>(),
                [typeof(Seat)] = new List<Seat>(),
                [typeof(Flight)] = new List<Flight>(),
                [typeof(FlightSeat)] = new List<FlightSeat>(),
                [typeof(Booking)] = new List<Booking>(),
                [typeof(Passenger)] = new List<Passenger>(),
                [typeof(Ticket)] = new List<Ticket>(),
                [typeof(Payment)] = new List<Payment>(),
                [typeof(LoyaltyTier)] = new List<LoyaltyTier>(),
                [typeof(LoyaltyAccount)] = new List<LoyaltyAccount>(),
                [typeof(PointTransaction)] = new List<PointTransaction>(),
                [typeof(PricingRule)] = new List<PricingRule>(),
                [typeof(SeasonalMultiplier)] = new List<SeasonalMultiplier>(),
                [typeof(DemandTier)] = new List<DemandTier>(),
                [typeof(PassengerDiscount)] = new List<PassengerDiscount>(),
                [typeof(TaxRule)] = new List<TaxRule>(),
                [typeof(CancellationPolicy)] = new List<CancellationPolicy>(),
                [typeof(AuditLog)] = new List<AuditLog>()
            };
        }

        public IQueryable<ApplicationUser> Users => Set<ApplicationUser>();
        public IQueryable<Airport> Airports => Set<Airport>();
        public IQueryable<Route> Routes => Set<Route>();
        public IQueryable<Aircraft> Aircraft => Set<Aircraft>();
        public IQueryable<Seat> Seats => Set<Seat>();
        public IQueryable<Flight> Flights => Set<Flight>();
        public IQueryable<FlightSeat> FlightSeats => Set<FlightSeat>();
        public IQueryable<Booking> Bookings => Set<Booking>();
        public IQueryable<Passenger> Passengers => Set<Passenger>();
        public IQueryable<Ticket> Tickets => Set<Ticket>();
        public IQueryable<Payment> Payments => Set<Payment>();
        public IQueryable<LoyaltyTier> LoyaltyTiers => Set<LoyaltyTier>();
        public IQueryable<LoyaltyAccount> LoyaltyAccounts => Set<LoyaltyAccount>();
        public IQueryable<PointTransaction> PointTransactions => Set<PointTransaction>();
        public IQueryable<PricingRule> PricingRules => Set<PricingRule>();
        public IQueryable<SeasonalMultiplier> SeasonalMultipliers => Set<SeasonalMultiplier>();
        public IQueryable<DemandTier> DemandTiers => Set<DemandTier>();
        public IQueryable<PassengerDiscount> PassengerDiscounts => Set<PassengerDiscount>();
        public IQueryable<TaxRule> TaxRules => Set<TaxRule>();
        public IQueryable<CancellationPolicy> CancellationPolicies => Set<CancellationPolicy>();
        public IQueryable<AuditLog> AuditLogs => Set<AuditLog>();

        public IQueryable<T> Set<T>() where T : class
        {
            lock (_gate) return ((List<T>)_tables[typeof(T)]).ToArray().AsQueryable();
        }

        public Task<T> AddAsync<T>(T entity) where T : class
        {
            lock (_gate)
            {
                AssignId(entity);
                ((IList)_tables[typeof(T)]).Add(entity);
            }
            return Task.FromResult(entity);
        }

        public void Remove<T>(T entity) where T : class
        {
            lock (_gate) ((IList)_tables[typeof(T)]).Remove(entity);
        }

        /// <summary>Writes land in memory as they are made, so there is nothing left to flush.</summary>
        public Task<int> CommitAsync() => Task.FromResult(0);

        public Task<int> UpdateFlightSeatsAsync(Func<FlightSeat, bool> match, Action<FlightSeat> update)
        {
            lock (_gate)
            {
                var seats = ((List<FlightSeat>)_tables[typeof(FlightSeat)]).Where(match).ToList();
                foreach (var seat in seats) update(seat);
                return Task.FromResult(seats.Count);
            }
        }

        private void AssignId(object entity)
        {
            switch (entity)
            {
                case ApplicationUser row when row.Id == Guid.Empty: row.Id = Guid.NewGuid(); break;
                case FlightSeat row when row.Id == 0: row.Id = _nextLongId++; break;
                case PointTransaction row when row.Id == 0: row.Id = _nextLongId++; break;
                case AuditLog row when row.Id == 0: row.Id = _nextLongId++; break;
                case Booking row when row.Id == 0: row.Id = _nextIntId++; break;
                case Passenger row when row.Id == 0: row.Id = _nextIntId++; break;
                case Ticket row when row.Id == 0: row.Id = _nextIntId++; break;
                case Payment row when row.Id == 0: row.Id = _nextIntId++; break;
                case Airport row when row.Id == 0: row.Id = _nextIntId++; break;
                case Route row when row.Id == 0: row.Id = _nextIntId++; break;
                case Aircraft row when row.Id == 0: row.Id = _nextIntId++; break;
                case Seat row when row.Id == 0: row.Id = _nextIntId++; break;
                case Flight row when row.Id == 0: row.Id = _nextIntId++; break;
                case LoyaltyTier row when row.Id == 0: row.Id = _nextIntId++; break;
                case LoyaltyAccount row when row.Id == 0: row.Id = _nextIntId++; break;
                case PricingRule row when row.Id == 0: row.Id = _nextIntId++; break;
                case SeasonalMultiplier row when row.Id == 0: row.Id = _nextIntId++; break;
                case DemandTier row when row.Id == 0: row.Id = _nextIntId++; break;
                case PassengerDiscount row when row.Id == 0: row.Id = _nextIntId++; break;
                case TaxRule row when row.Id == 0: row.Id = _nextIntId++; break;
                case CancellationPolicy row when row.Id == 0: row.Id = _nextIntId++; break;
            }
        }
    }
}
