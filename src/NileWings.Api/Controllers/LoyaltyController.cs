using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NileWings.Application.Abstractions;
using NileWings.Application.Dtos;
using NileWings.Application.Services;

namespace NileWings.Api.Controllers;

[ApiController]
[Route("api/loyalty")]
[Authorize]
public sealed class LoyaltyController(ILoyaltyService loyalty, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet("me")]
    public async Task<ActionResult<LoyaltySummaryDto>> Me(CancellationToken ct)
    {
        if (currentUser.UserId is not { } userId) return Unauthorized();
        return Ok(await loyalty.GetSummaryAsync(userId, ct));
    }

    [HttpGet("me/transactions")]
    public async Task<ActionResult<PagedResult<PointTransactionDto>>> Transactions(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        if (currentUser.UserId is not { } userId) return Unauthorized();
        return Ok(await loyalty.GetTransactionsAsync(userId, page, pageSize, ct));
    }
}
