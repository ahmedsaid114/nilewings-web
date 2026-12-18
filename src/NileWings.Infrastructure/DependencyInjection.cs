using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NileWings.Application.Abstractions;
using NileWings.Application.Services;
using NileWings.Domain.Entities;
using NileWings.Infrastructure.BackgroundJobs;
using NileWings.Infrastructure.Data;
using NileWings.Infrastructure.Identity;
using NileWings.Infrastructure.Services;

namespace NileWings.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the whole backend. There is no database in this build: <see cref="INileWingsStore"/>
    /// resolves to <see cref="InMemoryStore"/>, which holds no data. To connect a real database,
    /// implement <see cref="INileWingsStore"/> and change the one line that registers it.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddSingleton<InMemoryStore>();
        services.AddSingleton<INileWingsStore>(sp => sp.GetRequiredService<InMemoryStore>());
        services.AddSingleton<IPasswordHasher<ApplicationUser>, PasswordHasher<ApplicationUser>>();

        services.Configure<JwtOptions>(config.GetSection(JwtOptions.SectionName));

        services.AddSingleton<IClock, SystemClock>();
        services.AddScoped<ITokenService, JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IPricingService, PricingService>();
        services.AddScoped<ILoyaltyService, LoyaltyService>();
        services.AddScoped<ISeatService, SeatService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IFlightSearchService, FlightSearchService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddSingleton<IEmailSender, LogEmailSender>();
        services.AddSingleton<IPaymentGateway, MockPaymentGateway>();
        services.AddSingleton<ITicketPdfGenerator, TicketPdfGenerator>();

        services.AddHostedService<BookingMaintenanceService>();

        return services;
    }
}
