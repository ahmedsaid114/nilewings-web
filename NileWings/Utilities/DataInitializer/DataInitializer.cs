using NileWings.Data;

namespace NileWings.Utilities.DataInitializer
{
    /// <summary>
    /// The startup hook the other project uses to migrate and seed. Here there is no database to
    /// migrate and nothing to seed: the store starts empty and stays empty until the data layer is
    /// plugged in. It is kept so Program.cs has the same shape as the rest of the work.
    /// </summary>
    public class DataInitializer : IDataInitializer
    {
        private readonly INileWingsStore _store;
        private readonly ILogger<DataInitializer> _logger;

        public DataInitializer(INileWingsStore store, ILogger<DataInitializer> logger)
        {
            _store = store;
            _logger = logger;
        }

        public async Task InitializeAsync()
        {
            await Task.CompletedTask;
            _logger.LogInformation(
                "Data store: in-memory placeholder, no database and no data. Users: {Users}, flights: {Flights}, airports: {Airports}.",
                _store.Users.Count(), _store.Flights.Count(), _store.Airports.Count());
        }
    }
}
