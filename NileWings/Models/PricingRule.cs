namespace NileWings.Models
{
    public class PricingRule
    {
        public int Id { get; set; }
        public CabinClass CabinClass { get; set; }
        public decimal BaseFee { get; set; }
        public decimal RatePerKm { get; set; }
        public decimal MinFare { get; set; }
        public DateOnly EffectiveFrom { get; set; }
        public DateOnly? EffectiveTo { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class SeasonalMultiplier
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string NameAr { get; set; } = string.Empty;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public decimal Multiplier { get; set; }
        public int? RouteId { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class DemandTier
    {
        public int Id { get; set; }
        public byte MinOccupancyPct { get; set; }
        public byte MaxOccupancyPct { get; set; }
        public decimal Multiplier { get; set; }
    }

    public class PassengerDiscount
    {
        public int Id { get; set; }
        public PassengerType PassengerType { get; set; }
        public byte MinAge { get; set; }
        public byte MaxAge { get; set; }
        public decimal FareFactor { get; set; }
        public bool NeedsSeat { get; set; }
    }

    public class TaxRule
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public TaxType Type { get; set; }
        public decimal Value { get; set; }
        public bool AppliesPerTicket { get; set; } = true;
        public bool IsActive { get; set; } = true;
    }

    public class CancellationPolicy
    {
        public int Id { get; set; }
        public int MinHoursBeforeDeparture { get; set; }
        public byte RefundPercent { get; set; }
        public string Description { get; set; } = string.Empty;
        public string DescriptionAr { get; set; } = string.Empty;
    }
}
