using Microsoft.AspNetCore.Mvc;
using NileWings.Application.Abstractions;
using NileWings.Application.Dtos;
using NileWings.Application.Services;
using NileWings.Domain.Enums;

namespace NileWings.Api.Controllers;

[ApiController]
[Route("api")]
public sealed class FlightsController(IFlightSearchService search, ISeatService seats, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet("airports")]
    public async Task<ActionResult<IReadOnlyList<AirportDto>>> Airports(CancellationToken ct) =>
        Ok(await search.AirportsAsync(ct));

    [HttpGet("routes/popular")]
    public async Task<ActionResult<IReadOnlyList<PopularRouteDto>>> Popular(CancellationToken ct) =>
        Ok(await search.PopularRoutesAsync(ct));

    [HttpGet("flights/search")]
    public async Task<ActionResult<FlightSearchResult>> Search(
        [FromQuery] string from, [FromQuery] string to, [FromQuery] DateOnly date,
        [FromQuery] CabinClass cabin = CabinClass.Economy, [FromQuery] int pax = 1, CancellationToken ct = default) =>
        Ok(await search.SearchAsync(from, to, date, cabin, pax, ct));

    [HttpGet("flights/price-calendar")]
    public async Task<ActionResult<IReadOnlyList<PriceCalendarDay>>> PriceCalendar(
        [FromQuery] string from, [FromQuery] string to, [FromQuery] DateOnly start,
        [FromQuery] CabinClass cabin = CabinClass.Economy, [FromQuery] int days = 7, CancellationToken ct = default) =>
        Ok(await search.PriceCalendarAsync(from, to, cabin, start, days, ct));

    [HttpGet("flights/{id:int}")]
    public async Task<ActionResult<FlightDetailDto>> Detail(int id, CancellationToken ct) =>
        Ok(await search.DetailAsync(id, ct));

    [HttpGet("flights/{id:int}/seats")]
    public async Task<ActionResult<SeatMapDto>> SeatMap(int id, CancellationToken ct) =>
        Ok(await seats.GetMapAsync(id, currentUser.UserId, ct));

    [HttpPost("flights/{id:int}/seats/{seatId:long}/hold")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public async Task<ActionResult<object>> Hold(int id, long seatId, CancellationToken ct)
    {
        if (currentUser.UserId is not { } userId) return Unauthorized();
        var until = await seats.HoldAsync(id, seatId, userId, ct);
        return Ok(new { heldUntilUtc = until });
    }

    [HttpDelete("flights/{id:int}/seats/{seatId:long}/hold")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public async Task<IActionResult> Release(int id, long seatId, CancellationToken ct)
    {
        if (currentUser.UserId is not { } userId) return Unauthorized();
        await seats.ReleaseAsync(id, seatId, userId, ct);
        return NoContent();
    }
}
