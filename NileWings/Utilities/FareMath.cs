namespace NileWings.Utilities
{
    /// <summary>
    /// The pricing pipeline: Distance -> Base + km x Rate -> x Season -> x Demand -> x Passenger -> + Taxes - Points.
    /// Every input comes from the fare configuration the store supplies, so admins can retune fares
    /// without a redeploy.
    /// </summary>
    public static class FareMath
    {
        /// <summary>Fare for one passenger before taxes, with season and demand applied.</summary>
        public static decimal FarePerPassenger(
            decimal distanceKm, decimal baseFee, decimal ratePerKm, decimal minFare,
            decimal seasonMultiplier, decimal demandMultiplier)
        {
            var distancePart = Math.Max(baseFee + distanceKm * ratePerKm, minFare);
            return Math.Round(distancePart * seasonMultiplier * demandMultiplier, 2);
        }

        public static decimal ApplyPassengerFactor(decimal farePerPassenger, decimal fareFactor) =>
            Math.Round(farePerPassenger * fareFactor, 2);

        /// <summary>Occupancy percentage used to pick the demand tier.</summary>
        public static decimal OccupancyPercent(int totalSeats, int takenSeats) =>
            totalSeats <= 0 ? 0m : Math.Round(takenSeats * 100m / totalSeats, 2);

        public static decimal DemandMultiplier(decimal occupancyPercent, IEnumerable<(byte Min, byte Max, decimal Multiplier)> tiers)
        {
            foreach (var t in tiers)
                if (occupancyPercent >= t.Min && occupancyPercent <= t.Max)
                    return t.Multiplier;
            return 1m;
        }
    }
}
