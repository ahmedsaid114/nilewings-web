using Microsoft.Extensions.Logging;
using NileWings.Application.Abstractions;

namespace NileWings.Infrastructure.Services;

/// <summary>
/// Simulated PSP. It behaves like a real one: it takes an idempotency key, returns a provider
/// reference, and can be made to fail deterministically for testing.
/// </summary>
public sealed class MockPaymentGateway(ILogger<MockPaymentGateway> logger) : IPaymentGateway
{
    public Task<PaymentResult> ChargeAsync(decimal amount, string currency, string method, string idempotencyKey, CancellationToken ct = default)
    {
        if (amount <= 0)
            return Task.FromResult(new PaymentResult(false, string.Empty, "The amount must be greater than zero."));

        if (idempotencyKey.StartsWith("decline", StringComparison.OrdinalIgnoreCase))
        {
            logger.LogWarning("Mock gateway declined {Amount} {Currency} ({Method})", amount, currency, method);
            return Task.FromResult(new PaymentResult(false, string.Empty, "The card was declined by the issuer."));
        }

        var reference = $"mock_{Guid.NewGuid():N}";
        logger.LogInformation("Mock gateway charged {Amount} {Currency} via {Method} -> {Reference}", amount, currency, method, reference);
        return Task.FromResult(new PaymentResult(true, reference));
    }

    public Task<RefundResult> RefundAsync(string providerRef, decimal amount, CancellationToken ct = default)
    {
        logger.LogInformation("Mock gateway refunded {Amount} for {Reference}", amount, providerRef);
        return Task.FromResult(new RefundResult(true, providerRef));
    }
}
