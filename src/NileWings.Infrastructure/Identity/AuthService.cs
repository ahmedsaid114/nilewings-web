using Microsoft.AspNetCore.Identity;
using NileWings.Application.Abstractions;
using NileWings.Application.Data;
using NileWings.Application.Dtos;
using NileWings.Application.Services;
using NileWings.Domain.Common;
using NileWings.Domain.Entities;

namespace NileWings.Infrastructure.Identity;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<AuthResponse?> RefreshAsync(string refreshToken, CancellationToken ct = default);
    Task LogoutAsync(string refreshToken, CancellationToken ct = default);
    Task<UserDto?> MeAsync(Guid userId, CancellationToken ct = default);
}

/// <summary>
/// Accounts live in <see cref="INileWingsStore"/>, not in ASP.NET Core Identity's tables. Only the
/// password hasher is borrowed from Identity; roles are a plain list on the user.
/// </summary>
public sealed class AuthService(
    INileWingsStore store,
    IPasswordHasher<ApplicationUser> hasher,
    ILoyaltyService loyalty,
    ITokenService tokens,
    IClock clock) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || !request.Email.Contains('@'))
            throw new DomainException("Enter a valid email address.");

        ValidatePassword(request.Password);

        var email = request.Email.Trim();
        if (await store.Users.AnyAsync(u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase), ct))
            throw DomainException.Conflict("An account with that email already exists.");

        var user = new ApplicationUser
        {
            Email = email,
            FullName = string.IsNullOrWhiteSpace(request.FullName) ? email.Split('@')[0] : request.FullName.Trim(),
            PhoneNumber = request.PhoneNumber,
            PreferredLanguage = "ar",
            Roles = ["Customer"],
            CreatedAt = clock.UtcNow
        };
        user.PasswordHash = hasher.HashPassword(user, request.Password);

        store.Add(user);
        await store.SaveChangesAsync(ct);

        await loyalty.EnsureAccountAsync(user.Id, ct);

        var pair = await tokens.IssueAsync(user, user.Roles, ct);
        return new AuthResponse(pair.AccessToken, pair.RefreshToken, pair.AccessTokenExpiresAt,
            new UserDto(user.Id, user.FullName, user.Email, user.PhoneNumber, user.Roles));
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var email = request.Email.Trim();
        var user = await store.Users.FirstOrDefaultAsync(
            u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase), ct);

        if (user is null)
            throw new DomainException("Email or password is incorrect.", 401);

        var check = hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (check == PasswordVerificationResult.Failed)
            throw new DomainException("Email or password is incorrect.", 401);

        if (check == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = hasher.HashPassword(user, request.Password);
            await store.SaveChangesAsync(ct);
        }

        if (!user.IsActive)
            throw new DomainException("This account is disabled.", 403);

        var roles = user.Roles.Count == 0 ? ["Customer"] : user.Roles;
        var pair = await tokens.IssueAsync(user, roles, ct);
        return new AuthResponse(pair.AccessToken, pair.RefreshToken, pair.AccessTokenExpiresAt,
            new UserDto(user.Id, user.FullName, user.Email, user.PhoneNumber, roles));
    }

    public async Task<AuthResponse?> RefreshAsync(string refreshToken, CancellationToken ct = default)
    {
        var pair = await tokens.RefreshAsync(refreshToken, ct);
        if (pair is null) return null;

        var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
        var email = handler.ReadJwtToken(pair.AccessToken).Claims
            .FirstOrDefault(c => c.Type == "email")?.Value ?? string.Empty;

        var user = await store.Users.FirstOrDefaultAsync(
            u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase), ct);
        if (user is null) return null;

        var roles = user.Roles.Count == 0 ? ["Customer"] : user.Roles;
        return new AuthResponse(pair.AccessToken, pair.RefreshToken, pair.AccessTokenExpiresAt,
            new UserDto(user.Id, user.FullName, user.Email, user.PhoneNumber, roles));
    }

    public Task LogoutAsync(string refreshToken, CancellationToken ct = default) => tokens.RevokeAsync(refreshToken, ct);

    public async Task<UserDto?> MeAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await store.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);
        if (user is null) return null;
        return new UserDto(user.Id, user.FullName, user.Email, user.PhoneNumber, user.Roles);
    }

    /// <summary>Same rules Identity was configured with: 8 characters, upper, lower and a digit.</summary>
    private static void ValidatePassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
            throw new DomainException("The password must be at least 8 characters.");
        if (!password.Any(char.IsUpper) || !password.Any(char.IsLower) || !password.Any(char.IsDigit))
            throw new DomainException("The password must contain an uppercase letter, a lowercase letter and a digit.");
    }
}
