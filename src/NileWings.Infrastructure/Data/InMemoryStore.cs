using System.Collections;
using NileWings.Application.Abstractions;
using NileWings.Domain.Entities;

namespace NileWings.Infrastructure.Data;

/// <summary>
/// Placeholder store: it satisfies <see cref="INileWingsStore"/> so the API boots and every page
/// renders, and it holds <b>no data at all</b>. Nothing is seeded and nothing is preloaded: no demo
/// airports, flights, bookings, users or pricing rules exist, so list screens come back empty until
/// the real data layer is plugged in.
///
/// Rows written through it live in process memory and disappear on restart. It also leaves
/// navigation properties alone, because it has no related rows to point them at; a real store
/// replaces this class and fills them in.
/// </summary>
public sealed class InMemoryStore : INileWingsStore
{
    private readonly object _gate = new();

    private readonly List<ApplicationUser> _users = [];
    private readonly List<Airport> _airports = [];
    private readonly List<Route> _routes = [];
    private readonly List<Aircraft> _aircraft = [];
    private readonly List<Seat> _seats = [];
    private readonly List<Flight> _flights = [];
    private readonly List<FlightSeat> _flightSeats = [];
    private readonly List<Booking> _bookings = [];
    private readonly List<Passenger> _passengers = [];
    private readonly List<Ticket> _tickets = [];
    private readonly List<Payment> _payments = [];
    private readonly List<LoyaltyTier> _loyaltyTiers = [];
    private readonly List<LoyaltyAccount> _loyaltyAccounts = [];
    private readonly List<PointTransaction> _pointTransactions = [];
    private readonly List<PricingRule> _pricingRules = [];
    private readonly List<SeasonalMultiplier> _seasonalMultipliers = [];
    private readonly List<DemandTier> _demandTiers = [];
    private readonly List<PassengerDiscount> _passengerDiscounts = [];
    private readonly List<TaxRule> _taxRules = [];
    private readonly List<CancellationPolicy> _cancellationPolicies = [];
    private readonly List<Notification> _notifications = [];
    private readonly List<RefreshToken> _refreshTokens = [];
    private readonly List<AuditLog> _auditLogs = [];

    private int _nextIntId = 1;
    private long _nextLongId = 1;

    public IQueryable<ApplicationUser> Users => Snapshot(_users);
    public IQueryable<Airport> Airports => Snapshot(_airports);
    public IQueryable<Route> Routes => Snapshot(_routes);
    public IQueryable<Aircraft> Aircraft => Snapshot(_aircraft);
    public IQueryable<Seat> Seats => Snapshot(_seats);
    public IQueryable<Flight> Flights => Snapshot(_flights);
    public IQueryable<FlightSeat> FlightSeats => Snapshot(_flightSeats);
    public IQueryable<Booking> Bookings => Snapshot(_bookings);
    public IQueryable<Passenger> Passengers => Snapshot(_passengers);
    public IQueryable<Ticket> Tickets => Snapshot(_tickets);
    public IQueryable<Payment> Payments => Snapshot(_payments);
    public IQueryable<LoyaltyTier> LoyaltyTiers => Snapshot(_loyaltyTiers);
    public IQueryable<LoyaltyAccount> LoyaltyAccounts => Snapshot(_loyaltyAccounts);
    public IQueryable<PointTransaction> PointTransactions => Snapshot(_pointTransactions);
    public IQueryable<PricingRule> PricingRules => Snapshot(_pricingRules);
    public IQueryable<SeasonalMultiplier> SeasonalMultipliers => Snapshot(_seasonalMultipliers);
    public IQueryable<DemandTier> DemandTiers => Snapshot(_demandTiers);
    public IQueryable<PassengerDiscount> PassengerDiscounts => Snapshot(_passengerDiscounts);
    public IQueryable<TaxRule> TaxRules => Snapshot(_taxRules);
    public IQueryable<CancellationPolicy> CancellationPolicies => Snapshot(_cancellationPolicies);
    public IQueryable<Notification> Notifications => Snapshot(_notifications);
    public IQueryable<RefreshToken> RefreshTokens => Snapshot(_refreshTokens);
    public IQueryable<AuditLog> AuditLogs => Snapshot(_auditLogs);

    public void Add<T>(T entity) where T : class
    {
        lock (_gate)
        {
            AssignId(entity);
            RowsFor(entity).Add(entity);
        }
    }

    public void AddRange<T>(IEnumerable<T> entities) where T : class
    {
        foreach (var entity in entities) Add(entity);
    }

    public void Remove<T>(T entity) where T : class
    {
        lock (_gate) RowsFor(entity).Remove(entity);
    }

    /// <summary>Writes land in memory as they are made, so there is nothing left to flush.</summary>
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => Task.FromResult(0);

    public Task<int> UpdateFlightSeatsAsync(
        Func<FlightSeat, bool> match,
        Action<FlightSeat> update,
        CancellationToken cancellationToken = default)
    {
        lock (_gate)
        {
            var seats = _flightSeats.Where(match).ToList();
            foreach (var seat in seats) update(seat);
            return Task.FromResult(seats.Count);
        }
    }

    private IQueryable<T> Snapshot<T>(List<T> rows)
    {
        lock (_gate) return rows.ToArray().AsQueryable();
    }

    private IList RowsFor(object entity) => entity switch
    {
        ApplicationUser _ => _users,
        Airport _ => _airports,
        Route _ => _routes,
        Aircraft _ => _aircraft,
        Seat _ => _seats,
        Flight _ => _flights,
        FlightSeat _ => _flightSeats,
        Booking _ => _bookings,
        Passenger _ => _passengers,
        Ticket _ => _tickets,
        Payment _ => _payments,
        LoyaltyTier _ => _loyaltyTiers,
        LoyaltyAccount _ => _loyaltyAccounts,
        PointTransaction _ => _pointTransactions,
        PricingRule _ => _pricingRules,
        SeasonalMultiplier _ => _seasonalMultipliers,
        DemandTier _ => _demandTiers,
        PassengerDiscount _ => _passengerDiscounts,
        TaxRule _ => _taxRules,
        CancellationPolicy _ => _cancellationPolicies,
        Notification _ => _notifications,
        RefreshToken _ => _refreshTokens,
        AuditLog _ => _auditLogs,
        _ => throw new NotSupportedException($"{entity.GetType().Name} is not part of the NileWings store.")
    };

    private void AssignId(object entity)
    {
        switch (entity)
        {
            case ApplicationUser row when row.Id == Guid.Empty: row.Id = Guid.NewGuid(); break;
            case FlightSeat row when row.Id == 0: row.Id = _nextLongId++; break;
            case PointTransaction row when row.Id == 0: row.Id = _nextLongId++; break;
            case Notification row when row.Id == 0: row.Id = _nextLongId++; break;
            case RefreshToken row when row.Id == 0: row.Id = _nextLongId++; break;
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
