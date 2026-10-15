using BYDChargingGateway.Clients.OTP;
using BYDChargingGateway.Clients.OTP.Models;
using Microsoft.AspNetCore.Mvc;
using Refit;

namespace BYDChargingGateway.Controllers;


[ApiController]
[Route("api/otp")]
[Produces("application/json")]
public sealed class OTPController : ControllerBase
{
    private readonly IOTPClient _client;
    private readonly ILogger<OTPController> _logger;

    public OTPController(IOTPClient client, ILogger<OTPController> logger)
    {
        _client = client;
        _logger = logger;
    }

    [HttpPost("send")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> SendAsync(
        [FromBody] OtpSendRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await _client.SendAsync(request, cancellationToken);
            return Ok(response);
        }
        catch (ApiException ex) when ((int)ex.StatusCode == 429)
        {
            return StatusCode(StatusCodes.Status429TooManyRequests,
                new { error = "Too many OTP requests. Please wait before retrying." });
        }
        catch (ApiException ex) when ((int)ex.StatusCode == 400)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (ApiException ex)
        {
            _logger.LogWarning(ex, "OTP service returned {StatusCode}", ex.StatusCode);
            return StatusCode((int)ex.StatusCode, new { error = ex.Message });
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "OTP service is unreachable");
            return StatusCode(StatusCodes.Status502BadGateway,
                new { error = "OTP service is unavailable.", details = ex.Message });
        }
    }

    [HttpPost("verify")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> VerifyAsync(
        [FromBody] OtpVerifyRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await _client.VerifyAsync(request, cancellationToken);
            return Ok(response);
        }
        catch (ApiException ex) when ((int)ex.StatusCode == 429)
        {
            return StatusCode(StatusCodes.Status429TooManyRequests,
                new { error = "Too many failed attempts." });
        }
        catch (ApiException ex) when ((int)ex.StatusCode == 400)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (ApiException ex)
        {
            _logger.LogWarning(ex, "OTP service returned {StatusCode}", ex.StatusCode);
            return StatusCode((int)ex.StatusCode, new { error = ex.Message });
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "OTP service is unreachable");
            return StatusCode(StatusCodes.Status502BadGateway,
                new { error = "OTP service is unavailable.", details = ex.Message });
        }
    }
}
