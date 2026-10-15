using BYDChargingGateway.Clients.KeyclockAuth.Models;
using Refit;

namespace BYDChargingGateway.Clients.KeyclockAuth;


public interface IKeyclockAuthClient
{
    [Post("/api/auth/register")]
    Task<AuthResponse> RegisterAsync(
        [Body] RegisterRequest request,
        CancellationToken cancellationToken = default);

    [Post("/api/auth/login")]
    Task<AuthResponse> LoginAsync(
        [Body] LoginRequest request,
        CancellationToken cancellationToken = default);
}
