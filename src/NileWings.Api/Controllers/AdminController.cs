using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NileWings.Application.Abstractions;
using NileWings.Application.Dtos;
using NileWings.Application.Services;

namespace NileWings.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin,Agent")]
public sealed class AdminController(IAdminService admin, IPricingService pricing, ICurrentUser currentUser) : ControllerBase
{
    private bool IsAdmin => currentUser.IsInRole("Admin");
    private Guid ActorId => currentUser.UserId ?? Guid.Empty;

    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardDto>> Dashboard(CancellationToken ct) =>
        Ok(await admin.DashboardAsync(ct));

    [HttpGet("flights")]
    public async Task<ActionResult<IReadOnlyList<AdminFlightDto>>> Flights([FromQuery] DateOnly? date, CancellationToken ct) =>
        Ok(await admin.FlightsAsync(date, ct));

    [HttpPut("flights/{id:int}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SetStatus(int id, SetFlightStatusRequest request, CancellationToken ct)
    {
        await admin.SetFlightStatusAsync(id, request, ActorId, ct);
        return NoContent();
    }

    [HttpGet("pricing-rules")]
    public async Task<ActionResult<IReadOnlyList<PricingRuleDto>>> PricingRules(CancellationToken ct) =>
        Ok(await admin.PricingRulesAsync(ct));

    [HttpPost("pricing-rules")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PricingRuleDto>> CreatePricingRule(SavePricingRuleRequest request, CancellationToken ct) =>
        Ok(await admin.SavePricingRuleAsync(null, request, ActorId, ct));

    [HttpPut("pricing-rules/{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PricingRuleDto>> UpdatePricingRule(int id, SavePricingRuleRequest request, CancellationToken ct) =>
        Ok(await admin.SavePricingRuleAsync(id, request, ActorId, ct));

    [HttpGet("seasons")]
    public async Task<ActionResult<IReadOnlyList<SeasonDto>>> Seasons(CancellationToken ct) =>
        Ok(await admin.SeasonsAsync(ct));

    [HttpPost("seasons")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SeasonDto>> CreateSeason(SaveSeasonRequest request, CancellationToken ct) =>
        Ok(await admin.SaveSeasonAsync(null, request, ActorId, ct));

    [HttpPut("seasons/{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SeasonDto>> UpdateSeason(int id, SaveSeasonRequest request, CancellationToken ct) =>
        Ok(await admin.SaveSeasonAsync(id, request, ActorId, ct));

    [HttpGet("demand-tiers")]
    public async Task<ActionResult<IReadOnlyList<DemandTierDto>>> DemandTiers(CancellationToken ct) =>
        Ok(await admin.DemandTiersAsync(ct));

    [HttpPut("demand-tiers/{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<DemandTierDto>> UpdateDemandTier(int id, SaveDemandTierRequest request, CancellationToken ct) =>
        Ok(await admin.SaveDemandTierAsync(id, request, ActorId, ct));

    [HttpGet("taxes")]
    public async Task<ActionResult<IReadOnlyList<TaxRuleDto>>> Taxes(CancellationToken ct) =>
        Ok(await admin.TaxRulesAsync(ct));

    [HttpPut("taxes/{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<TaxRuleDto>> UpdateTax(int id, SaveTaxRuleRequest request, CancellationToken ct) =>
        Ok(await admin.SaveTaxRuleAsync(id, request, ActorId, ct));

    [HttpGet("passenger-discounts")]
    public async Task<ActionResult<IReadOnlyList<PassengerDiscountDto>>> PassengerDiscounts(CancellationToken ct) =>
        Ok(await admin.PassengerDiscountsAsync(ct));

    [HttpPut("passenger-discounts/{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PassengerDiscountDto>> UpdatePassengerDiscount(int id, SavePassengerDiscountRequest request, CancellationToken ct) =>
        Ok(await admin.SavePassengerDiscountAsync(id, request, ActorId, ct));

    [HttpGet("cancellation-policies")]
    public async Task<ActionResult<IReadOnlyList<CancellationPolicyDto>>> CancellationPolicies(CancellationToken ct) =>
        Ok(await admin.CancellationPoliciesAsync(ct));

    /// <summary>Price simulator: try a route and occupancy before saving a rule.</summary>
    [HttpPost("pricing/simulate")]
    public async Task<ActionResult<QuoteDto>> Simulate(SimulateRequest request, CancellationToken ct) =>
        Ok(await pricing.SimulateAsync(request.RouteId, request.Cabin, request.OccupancyPercent, request.Date, request.PointsToUse, ct));

    [HttpGet("reports/revenue")]
    public async Task<ActionResult<IReadOnlyList<RevenueReportDto>>> Revenue([FromQuery] int days = 30, CancellationToken ct = default) =>
        Ok(await admin.RevenueReportAsync(days, ct));

    [HttpGet("reports/load-factor")]
    public async Task<ActionResult<IReadOnlyList<LoadFactorRowDto>>> LoadFactor([FromQuery] int days = 14, CancellationToken ct = default) =>
        Ok(await admin.LoadFactorReportAsync(days, ct));

    [HttpGet("bookings")]
    public async Task<ActionResult<IReadOnlyList<AdminBookingRowDto>>> Bookings([FromQuery] string? search, CancellationToken ct) =>
        Ok(await admin.BookingsAsync(search, ct));

    [HttpGet("customers")]
    public async Task<ActionResult<IReadOnlyList<CustomerRowDto>>> Customers(CancellationToken ct) =>
        Ok(await admin.CustomersAsync(ct));

    [HttpGet("loyalty")]
    public async Task<ActionResult<IReadOnlyList<LoyaltyRowDto>>> Loyalty(CancellationToken ct) =>
        Ok(await admin.LoyaltyAsync(ct));

    [HttpGet("routes")]
    public async Task<ActionResult<object>> Routes([FromServices] IFlightSearchService search, CancellationToken ct)
    {
        var airports = await search.AirportsAsync(ct);
        return Ok(airports);
    }
}
