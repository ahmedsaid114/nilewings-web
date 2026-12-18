using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NileWings.Application.Abstractions;
using NileWings.Application.Services;

namespace NileWings.Infrastructure.BackgroundJobs;

/// <summary>
/// Replaces the Hangfire recurring jobs from the spec with a plain hosted service, so the app
/// needs no extra infrastructure. Runs every minute: expired 15-minute holds and abandoned
/// pending bookings are released; expired points are burned once an hour.
/// </summary>
public sealed class BookingMaintenanceService(IServiceScopeFactory scopeFactory, ILogger<BookingMaintenanceService> logger)
    : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);
    private DateTime _lastPointsSweep = DateTime.MinValue;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var seats = scope.ServiceProvider.GetRequiredService<ISeatService>();
                await seats.ReleaseExpiredAsync(stoppingToken);

                if (DateTime.UtcNow - _lastPointsSweep > TimeSpan.FromHours(1))
                {
                    var loyalty = scope.ServiceProvider.GetRequiredService<ILoyaltyService>();
                    var expired = await loyalty.ExpirePointsAsync(stoppingToken);
                    if (expired > 0) logger.LogInformation("Expired {Points} loyalty points", expired);
                    _lastPointsSweep = DateTime.UtcNow;
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Booking maintenance sweep failed");
            }

            if (!await timer.WaitForNextTickAsync(stoppingToken)) break;
        }
    }
}
