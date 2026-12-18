namespace NileWings.Utilities
{
    /// <summary>Pure loyalty arithmetic. No I/O, so it is trivially unit-testable.</summary>
    public static class LoyaltyRules
    {
        public const decimal EgpPerPoint = 0.10m;
        public const decimal MaxDiscountShare = 0.30m;
        public const int MinRedeemPoints = 100;
        public const int PointsValidityMonths = 24;

        /// <summary>floor(km x 0.5 x cabinFactor x tierMultiplier) - one passenger, one flight.</summary>
        public static int CalcEarn(decimal km, CabinClass cabin, decimal tierMultiplier)
        {
            var cabinFactor = cabin == CabinClass.Business ? 1.5m : 1.0m;
            return (int)Math.Floor(km * 0.5m * cabinFactor * tierMultiplier);
        }

        /// <summary>Points can pay for at most 30% of the fare and are worth EGP 0.10 each.</summary>
        public static decimal DiscountFor(int points, decimal fare)
        {
            if (points < MinRedeemPoints) return 0m;
            return Math.Min(points * EgpPerPoint, Math.Round(fare * MaxDiscountShare, 2));
        }

        /// <summary>How many points are actually needed to produce <paramref name="discount"/>.</summary>
        public static int PointsForDiscount(decimal discount) =>
            (int)Math.Ceiling(discount / EgpPerPoint);

        /// <summary>Highest tier whose threshold the member has passed.</summary>
        public static LoyaltyTier ResolveTier(IEnumerable<LoyaltyTier> tiers, int lifetimePoints) =>
            tiers.Where(t => t.MinLifetimePoints <= lifetimePoints)
                 .OrderByDescending(t => t.MinLifetimePoints)
                 .First();
    }
}
