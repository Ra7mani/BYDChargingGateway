using BYDChargingGateway.Clients.KeyclockAuth;
using BYDChargingGateway.Clients.KeyclockAuth.Models;
using Microsoft.AspNetCore.Mvc;
using Refit;

namespace BYDChargingGateway.Controllers;


[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public sealed class KeyclockAuthController : ControllerBase
{
    private readonly IKeyclockAuthClient _client;
    private readonly ILogger<KeyclockAuthController> _logger;

    public KeyclockAuthController(
        IKeyclockAuthClient client,
        ILogger<KeyclockAuthController> logger)
    {
        _client = client;
        _logger = logger;
    }

    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> RegisterAsync(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _client.RegisterAsync(request, cancellationToken);
            return Ok(result);
        }
        catch (ApiException ex) when ((int)ex.StatusCode == 400)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (ApiException ex)
        {
            _logger.LogWarning(ex, "KeycloakAuth service returned {StatusCode}", ex.StatusCode);
            return StatusCode((int)ex.StatusCode, new { error = ex.Message });
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "KeycloakAuth service is unreachable");
            return StatusCode(StatusCodes.Status502BadGateway,
                new { error = "Authentication service is unavailable.", details = ex.Message });
        }
    }

    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> LoginAsync(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var token = await _client.LoginAsync(request, cancellationToken);
            return Ok(token);
        }
        catch (ApiException ex) when ((int)ex.StatusCode == 401)
        {
            return Unauthorized(new { error = "Invalid credentials." });
        }
        catch (ApiException ex)
        {
            _logger.LogWarning(ex, "KeycloakAuth service returned {StatusCode}", ex.StatusCode);
            return StatusCode((int)ex.StatusCode, new { error = ex.Message });
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "KeycloakAuth service is unreachable");
            return StatusCode(StatusCodes.Status502BadGateway,
                new { error = "Authentication service is unavailable.", details = ex.Message });
        }
    }
}
