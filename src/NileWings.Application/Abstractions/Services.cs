using NileWings.Domain.Entities;

namespace NileWings.Application.Abstractions;

public interface IClock
{
    DateTime UtcNow { get; }
    DateOnly TodayUtc { get; }
}

public sealed class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
    public DateOnly TodayUtc => DateOnly.FromDateTime(DateTime.UtcNow);
}

/// <summary>Identity of the caller, resolved from the JWT by the API layer.</summary>
public interface ICurrentUser
{
    Guid? UserId { get; }
    string? Email { get; }
    bool IsAuthenticated { get; }
    bool IsInRole(string role);
}

public sealed record TokenPair(string AccessToken, string RefreshToken, DateTime AccessTokenExpiresAt);

public interface ITokenService
{
    Task<TokenPair> IssueAsync(ApplicationUser user, IReadOnlyList<string> roles, CancellationToken ct = default);
    Task<TokenPair?> RefreshAsync(string refreshToken, CancellationToken ct = default);
    Task RevokeAsync(string refreshToken, CancellationToken ct = default);
    Task RevokeAllForUserAsync(Guid userId, CancellationToken ct = default);
}

public interface IEmailSender
{
    Task SendAsync(string to, string subject, string htmlBody, CancellationToken ct = default);
}

/// <summary>Stand-in for a real PSP. Swapping in Paymob means implementing this one interface.</summary>
public interface IPaymentGateway
{
    Task<PaymentResult> ChargeAsync(decimal amount, string currency, string method, string idempotencyKey, CancellationToken ct = default);
    Task<RefundResult> RefundAsync(string providerRef, decimal amount, CancellationToken ct = default);
}

public sealed record PaymentResult(bool Succeeded, string ProviderRef, string? FailureReason = null);
public sealed record RefundResult(bool Succeeded, string ProviderRef);

public interface ITicketPdfGenerator
{
    byte[] Generate(Booking booking);
}
