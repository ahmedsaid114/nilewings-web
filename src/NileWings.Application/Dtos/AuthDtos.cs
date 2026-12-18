namespace NileWings.Application.Dtos;

public sealed record RegisterRequest(string FullName, string Email, string Password, string? PhoneNumber);

public sealed record LoginRequest(string Email, string Password);

public sealed record RefreshRequest(string RefreshToken);

public sealed record UserDto(Guid Id, string FullName, string Email, string? PhoneNumber, IReadOnlyList<string> Roles);

public sealed record AuthResponse(string AccessToken, string RefreshToken, DateTime AccessTokenExpiresAt, UserDto User);
