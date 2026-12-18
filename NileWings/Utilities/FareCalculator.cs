namespace NileWings.Utilities
{
    /// <summary>One row of the pricing table for a cabin.</summary>
    public class FareRule
    {
        public CabinClass Cabin { get; set; }
        public decimal BaseFare { get; set; }
        public decimal PerKm { get; set; } = 1m;
    }

    /// <summary>A date window that scales the fare.</summary>
    public class SeasonWindow
    {
        public DateOnly Start { get; set; }
        public DateOnly End { get; set; }
        public decimal Multiplier { get; set; } = 1m;
        public int? RouteId { get; set; }
    }

    /// <summary>A demand band keyed on cabin occupancy.</summary>
    public class DemandTier
    {
        public byte MinOccupancyPct { get; set; }
        public byte MaxOccupancyPct { get; set; } = 100;
        public decimal Multiplier { get; set; } = 1m;
    }

    /// <summary>A named tax or fee applied to the fare.</summary>
    public class TaxRule
    {
        public string Code { get; set; } = null!;
        public string LabelEn { get; set; } = null!;
        public string LabelAr { get; set; } = null!;
        public decimal Percent { get; set; }
    }

    /// <summary>Everything the fare formula needs, loaded once and reused for many flights.</summary>
    public class PricingConfig
    {
        public IReadOnlyDictionary<CabinClass, FareRule> Rules { get; init; } = new Dictionary<CabinClass, FareRule>();
        public IReadOnlyList<SeasonWindow> Seasons { get; init; } = Array.Empty<SeasonWindow>();
        public IReadOnlyList<DemandTier> DemandTiers { get; init; } = Array.Empty<DemandTier>();
        public IReadOnlyDictionary<PassengerType, decimal> PassengerFactors { get; init; } = new Dictionary<PassengerType, decimal>();
        public IReadOnlyList<TaxRule> Taxes { get; init; } = Array.Empty<TaxRule>();
        public decimal TierMultiplier { get; init; } = 1m;

        public decimal SeasonFor(DateOnly day, int routeId) =>
            Seasons.Where(s => s.Start <= day && s.End >= day && (s.RouteId is null || s.RouteId == routeId))
                   .Select(s => s.Multiplier)
                   .DefaultIfEmpty(1m)
                   .Max();

        public decimal DemandFor(decimal occupancyPercent) =>
            FareMath.DemandMultiplier(occupancyPercent, DemandTiers.Select(d => (d.MinOccupancyPct, d.MaxOccupancyPct, d.Multiplier)));

        public decimal PassengerFactor(PassengerType type) =>
            PassengerFactors.TryGetValue(type, out var factor) ? factor : 1m;

        public FareRule RuleFor(CabinClass cabin) =>
            Rules.TryGetValue(cabin, out var rule) ? rule : new FareRule { Cabin = cabin };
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
        public decimal Total { get; set; }
        public List<FareLine> Lines { get; set; } = new();
    }

    /// <summary>
    /// The pricing pipeline: distance x rate + base, then season, demand, passenger factor and taxes.
    /// Pure arithmetic: the rules come from the pricing tables, which belong to the model layer.
    /// </summary>
    public static class FareCalculator
    {
        public static FareResult Quote(
            PricingConfig config,
            decimal distanceKm,
            CabinClass cabin,
            DateOnly day,
            int routeId,
            decimal occupancyPercent,
            int adults,
            int children = 0)
        {
            var rule = config.RuleFor(cabin);
            var baseFare = rule.BaseFare + (rule.PerKm * distanceKm);
            var season = config.SeasonFor(day, routeId);
            var demand = config.DemandFor(occupancyPercent);
            var farePerAdult = Math.Round(baseFare * season * demand * config.TierMultiplier, 0, MidpointRounding.AwayFromZero);

            var adultTotal = farePerAdult * adults;
            var childTotal = Math.Round(farePerAdult * config.PassengerFactor(PassengerType.Child) * children, 0, MidpointRounding.AwayFromZero);
            var fareTotal = adultTotal + childTotal;

            var result = new FareResult
            {
                DistanceKm = distanceKm,
                FarePerAdult = farePerAdult,
                FareTotal = fareTotal
            };

            result.Lines.Add(new FareLine
            {
                Code = "BASE",
                LabelEn = $"Base fare ({cabin})",
                LabelAr = $"السعر الأساسي ({cabin})",
                Amount = fareTotal
            });

            foreach (var tax in config.Taxes)
            {
                var amount = Math.Round(fareTotal * tax.Percent / 100m, 0, MidpointRounding.AwayFromZero);
                result.TaxTotal += amount;
                result.Lines.Add(new FareLine
                {
                    Code = tax.Code,
                    LabelEn = tax.LabelEn,
                    LabelAr = tax.LabelAr,
                    Amount = amount
                });
            }

            result.Total = result.FareTotal + result.TaxTotal;
            return result;
        }
    }
}
