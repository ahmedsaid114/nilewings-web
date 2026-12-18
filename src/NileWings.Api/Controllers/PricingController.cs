using Microsoft.AspNetCore.Mvc;
using NileWings.Application.Abstractions;
using NileWings.Application.Dtos;
using NileWings.Application.Services;

namespace NileWings.Api.Controllers;

[ApiController]
[Route("api/pricing")]
public sealed class PricingController(IPricingService pricing, ICurrentUser currentUser) : ControllerBase
{
    /// <summary>Authoritative price for a booking. The client never sends an amount.</summary>
    [HttpPost("quote")]
    public async Task<ActionResult<QuoteDto>> Quote(QuoteRequest request, CancellationToken ct) =>
        Ok(await pricing.QuoteAsync(request, currentUser.UserId, ct));
}
