namespace NileWings.Utilities
{
    /// <summary>
    /// Great-circle distance between two points on the earth (Haversine formula).
    /// The earth radius used here is the IUGG mean radius in kilometres.
    /// </summary>
    public static class GeoMath
    {
        private const double EarthRadiusKm = 6371.0088;

        public static decimal HaversineKm(double lat1, double lon1, double lat2, double lon2)
        {
            static double Rad(double d) => d * Math.PI / 180.0;

            var dLat = Rad(lat2 - lat1);
            var dLon = Rad(lon2 - lon1);
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
                    + Math.Cos(Rad(lat1)) * Math.Cos(Rad(lat2)) * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var c = 2 * Math.Asin(Math.Sqrt(a));
            return Math.Round((decimal)(EarthRadiusKm * c), 2);
        }

        /// <summary>Rough block-time estimate: 30 min taxi/climb/descent overhead plus 800 km/h cruise.</summary>
        public static int EstimateDurationMin(decimal distanceKm) =>
            (int)Math.Round(30 + (double)distanceKm / 800.0 * 60.0, MidpointRounding.AwayFromZero);
    }
}
