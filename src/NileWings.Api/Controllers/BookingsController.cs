using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NileWings.Application.Abstractions;
using NileWings.Application.Dtos;
using NileWings.Application.Services;
using NileWings.Domain.Enums;

namespace NileWings.Api.Controllers;

[ApiController]
[Route("api/bookings")]
[Authorize]
public sealed class BookingsController(IBookingService bookings, ICurrentUser currentUser) : ControllerBase
{
    private bool IsStaff => currentUser.IsInRole("Admin") || currentUser.IsInRole("Agent");

    [HttpPost]
    public async Task<ActionResult<BookingDetailDto>> Create(CreateBookingRequest request, CancellationToken ct)
    {
        if (currentUser.UserId is not { } userId) return Unauthorized();
        var booking = await bookings.CreateAsync(request, userId, ct);
        return CreatedAtAction(nameof(Get), new { pnr = booking.Pnr }, booking);
    }

    /// <summary>Simulated payment. Send an Idempotency-Key header so a double click charges once.</summary>
    [HttpPost("{pnr}/pay")]
    public async Task<ActionResult<BookingDetailDto>> Pay(string pnr, PayRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey, CancellationToken ct)
    {
        if (currentUser.UserId is not { } userId) return Unauthorized();
        var key = string.IsNullOrWhiteSpace(idempotencyKey) ? $"{pnr}-{request.Method}" : idempotencyKey;
        return Ok(await bookings.PayAsync(pnr, userId, request.Method, key, ct));
    }

    [HttpGet("my")]
    public async Task<ActionResult<IReadOnlyList<BookingSummaryDto>>> My(CancellationToken ct)
    {
        if (currentUser.UserId is not { } userId) return Unauthorized();
        return Ok(await bookings.MyAsync(userId, ct));
    }

    [HttpGet("{pnr}")]
    public async Task<ActionResult<BookingDetailDto>> Get(string pnr, CancellationToken ct) =>
        Ok(await bookings.GetAsync(pnr, currentUser.UserId, IsStaff, ct));

    [HttpPost("{pnr}/check-in")]
    public async Task<ActionResult<BookingDetailDto>> CheckIn(string pnr, CancellationToken ct) =>
        Ok(await bookings.CheckInAsync(pnr, currentUser.UserId, IsStaff, ct));

    [HttpPost("{pnr}/cancel")]
    public async Task<ActionResult<CancelResult>> Cancel(string pnr, CancellationToken ct) =>
        Ok(await bookings.CancelAsync(pnr, currentUser.UserId, IsStaff, ct));

    [HttpGet("{pnr}/ticket.pdf")]
    public async Task<IActionResult> TicketPdf(string pnr, [FromServices] ITicketPdfGenerator pdf, CancellationToken ct)
    {
        var booking = await bookings.GetEntityAsync(pnr, currentUser.UserId, IsStaff, ct);
        var bytes = pdf.Generate(booking);
        return File(bytes, "application/pdf", $"nilewings-{booking.Pnr}.pdf");
    }
}
