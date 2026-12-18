using NileWings.Data;

namespace NileWings.Utilities
{
    /// <summary>Everything the fare formula needs, loaded once and reused for many flights.</summary>
    public class PricingConfig
    {
        public IReadOnlyDictionary<CabinClass, PricingRule> Rules { get; init; } = null!;
        public IReadOnlyList<SeasonalMultiplier> Seasons { get; init; } = null!;
        public IReadOnlyList<DemandTier> DemandTiers { get; init; } = null!;
        public IReadOnlyDictionary<PassengerType, decimal> PassengerFactors { get; init; } = null!;
        public IReadOnlyList<TaxRule> Taxes { get; init; } = null!;
        public decimal TierMultiplier { get; init; } = 1m;

        public PricingRule RuleFor(CabinClass cabin) => Rules[cabin];

        public decimal SeasonFor(DateOnly day, int routeId) =>
            Seasons.Where(s => s.StartDate <= day && s.EndDate >= day && (s.RouteId is null || s.RouteId == routeId))
                   .Select(s => s.Multiplier)
                   .DefaultIfEmpty(1m)
                   .Max();

        public decimal DemandFor(decimal occupancyPercent) =>
            FareMath.DemandMultiplier(occupancyPercent, DemandTiers.Select(d => (d.MinOccupancyPct, d.MaxOccupancyPct, d.Multiplier)));
    }

    public class FareLine
    {
        public string Code { get; set; } = null!;
        public string LabelEn { get; set; } = null!;
        public string LabelAr { get; set; } = null!;
        public decimal Amount { get; set; }
    }

    public class FareResult
    {
        public decimal DistanceKm { get; set; }
        public decimal FarePerAdult { get; set; }
        public decimal FareTotal { get; set; }
        public decimal TaxTotal { get; set; }
        public decimal PointsDiscount { get; set; }
        public decimal Total { get; set; }
        public int PointsEarned { get; set; }
        public decimal SeasonMultiplier { get; set; }
        public decimal DemandMultiplier { get; set; }
        public decimal OccupancyPercent { get; set; }
        public int MaxRedeemablePoints { get; set; }
        public List<FareLine> Lines { get; set; } = new();
    }

    /// <summary>
    /// The single place a price is produced. Pure function: same inputs, same output, no clock, no I/O.
    /// The client never sends a price; every amount is recomputed here on the server.
    /// </summary>
    public static class FareCalculator
    {
        /// <summary>
        /// Reads the fare configuration out of the store. Returns null when the pricing rules are not
        /// configured yet, so the pages can say so instead of showing a wrong number.
        /// </summary>
        public static PricingConfig? LoadConfig(INileWingsStore store, Guid? userId = null)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            var rules = store.PricingRules
                .Where(r => r.IsActive && (r.EffectiveTo == null || r.EffectiveTo >= today))
                .OrderByDescending(r => r.EffectiveFrom)
                .ToList();

            var byCabin = rules.GroupBy(r => r.CabinClass).ToDictionary(g => g.Key, g => g.First());
            if (!byCabin.ContainsKey(CabinClass.Economy) || !byCabin.ContainsKey(CabinClass.Business))
                return null;

            var tierMultiplier = 1m;
            if (userId is not null)
            {
                var account = store.LoyaltyAccounts.FirstOrDefault(a => a.UserId == userId);
                if (account?.Tier is not null) tierMultiplier = account.Tier.EarnMultiplier;
            }

            return new PricingConfig
            {
                Rules = byCabin,
                Seasons = store.SeasonalMultipliers.Where(s => s.IsActive).ToList(),
                DemandTiers = store.DemandTiers.ToList(),
                PassengerFactors = store.PassengerDiscounts.ToDictionary(p => p.PassengerType, p => p.FareFactor),
                Taxes = store.TaxRules.Where(t => t.IsActive).ToList(),
                TierMultiplier = tierMultiplier
            };
        }

        public static FareResult Calculate(
            PricingConfig config,
            CabinClass cabin,
            decimal distanceKm,
            DateOnly departureDate,
            int routeId,
            int totalSeats,
            int takenSeats,
            IReadOnlyList<PassengerType> passengers,
            int pointsToUse = 0,
            int pointsBalance = 0)
        {
            if (passengers.Count == 0)
                throw new ArgumentException("A quote needs at least one passenger.", nameof(passengers));

            var rule = config.RuleFor(cabin);
            var season = config.SeasonFor(departureDate, routeId);
            var occupancy = FareMath.OccupancyPercent(totalSeats, takenSeats);
            var demand = config.DemandFor(occupancy);

            var distancePart = rule.BaseFee + distanceKm * rule.RatePerKm;
            var minApplied = distancePart < rule.MinFare;
            if (minApplied) distancePart = rule.MinFare;

            var factors = passengers.Sum(p => config.PassengerFactors.TryGetValue(p, out var f) ? f : 1m);

            // Decompose so the lines on screen add up exactly to the fare the formula produces.
            var baseLine = (distancePart - distanceKm * rule.RatePerKm) * factors;
            var distanceLine = distanceKm * rule.RatePerKm * factors;
            var seasonLine = (baseLine + distanceLine) * (season - 1m);
            var demandLine = (baseLine + distanceLine + seasonLine) * (demand - 1m);

            var fareTotal = Math.Round(baseLine + distanceLine + seasonLine + demandLine, 2);
            var perAdult = Math.Round(fareTotal / factors, 2);

            var taxTotal = 0m;
            var lines = new List<FareLine>
            {
                new() { Code = "base", LabelEn = "Base fare", LabelAr = "الرسم الأساسي", Amount = Math.Round(baseLine, 2) },
                new() { Code = "distance", LabelEn = $"Distance fare ({distanceKm:0.##} km x {rule.RatePerKm:0.00})",
                        LabelAr = $"سعر المسافة ({distanceKm:0.##} كم x {rule.RatePerKm:0.00})", Amount = Math.Round(distanceLine, 2) }
            };
            if (Math.Abs(season) > 0.0001m && season != 1m)
                lines.Add(new FareLine { Code = "season", LabelEn = $"Season x {season:0.00}", LabelAr = $"الموسم x {season:0.00}", Amount = Math.Round(seasonLine, 2) });
            if (demand != 1m)
                lines.Add(new FareLine { Code = "demand", LabelEn = $"Demand x {demand:0.00}", LabelAr = $"الطلب x {demand:0.00}", Amount = Math.Round(demandLine, 2) });
            if (minApplied)
                lines.Add(new FareLine { Code = "min", LabelEn = "Minimum fare applied", LabelAr = "تم تطبيق الحد الأدنى", Amount = 0m });

            foreach (var tax in config.Taxes)
            {
                var amount = tax.Type == TaxType.Percent
                    ? Math.Round(fareTotal * tax.Value / 100m, 2)
                    : Math.Round(tax.Value * (tax.AppliesPerTicket ? passengers.Count : 1), 2);
                taxTotal += amount;
                var label = tax.Type == TaxType.Percent ? $"{tax.Name} {tax.Value:0.##}%" : $"{tax.Name}";
                lines.Add(new FareLine { Code = "tax:" + tax.Id, LabelEn = label, LabelAr = label, Amount = amount });
            }

            var maxRedeemable = LoyaltyRules.PointsForDiscount(Math.Round(fareTotal * LoyaltyRules.MaxDiscountShare, 2));
            var usable = Math.Min(pointsToUse, Math.Max(pointsBalance, 0));
            var discount = LoyaltyRules.DiscountFor(usable, fareTotal);
            var pointsActuallyUsed = discount == 0m ? 0 : LoyaltyRules.PointsForDiscount(discount);
            if (discount > 0m)
                lines.Add(new FareLine
                {
                    Code = "points",
                    LabelEn = $"Points discount ({pointsActuallyUsed} pts)",
                    LabelAr = $"خصم النقاط ({pointsActuallyUsed} نقطة)",
                    Amount = -discount
                });

            var earnPerPassenger = LoyaltyRules.CalcEarn(distanceKm, cabin, config.TierMultiplier);
            var earn = earnPerPassenger * passengers.Count(p => p != PassengerType.Infant);

            return new FareResult
            {
                DistanceKm = distanceKm,
                FarePerAdult = perAdult,
                FareTotal = fareTotal,
                TaxTotal = Math.Round(taxTotal, 2),
                PointsDiscount = discount,
                Total = Math.Round(fareTotal + taxTotal - discount, 2),
                PointsEarned = earn,
                SeasonMultiplier = season,
                DemandMultiplier = demand,
                OccupancyPercent = occupancy,
                MaxRedeemablePoints = maxRedeemable,
                Lines = lines
            };
        }
    }
}
