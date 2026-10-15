namespace BYDChargingGateway.Clients.KeyclockAuth.Models;

public sealed record LoginRequest(
    string UsernameOrEmail,
    string Password);

public sealed record RegisterRequest(
    string Username,
    string Email,
    string Password,
    string ConfirmPassword);

public sealed class AuthResponse
{
    public string   AccessToken { get; init; } = string.Empty;
    public string   TokenType   { get; init; } = "Bearer";
    public int      ExpiresIn   { get; init; }
    public AuthUser User        { get; init; } = new();
}

public sealed class AuthUser
{
    public string                    Id       { get; init; } = string.Empty;
    public string                    Username { get; init; } = string.Empty;
    public string?                   Email    { get; init; }
    public IReadOnlyCollection<string> Roles  { get; init; } = Array.Empty<string>();
}
