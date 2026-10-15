using BYDChargingGateway.Clients.CarteGriseOCR;
using Microsoft.AspNetCore.Mvc;
using Refit;

namespace BYDChargingGateway.Controllers;


[ApiController]
[Route("api/carte-grise-ocr")]
[Produces("application/json")]
public sealed class CarteGriseOCRController : ControllerBase
{
    private readonly ICarteGriseOCRClient _client;
    private readonly ILogger<CarteGriseOCRController> _logger;

    public CarteGriseOCRController(
        ICarteGriseOCRClient client,
        ILogger<CarteGriseOCRController> logger)
    {
        _client = client;
        _logger = logger;
    }

    [HttpPost("extract")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> ExtractAsync(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
            return BadRequest(new { error = "A non-empty file is required." });

        try
        {
            var streamPart = new StreamPart(file.OpenReadStream(), file.FileName, file.ContentType);
            var result = await _client.ExtractAsync(streamPart, cancellationToken);
            return Ok(result);
        }
        catch (ApiException ex)
        {
            _logger.LogWarning(ex, "CarteGriseOCR service returned {StatusCode}", ex.StatusCode);
            return StatusCode((int)ex.StatusCode, new { error = ex.Message });
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "CarteGriseOCR service is unreachable");
            return StatusCode(StatusCodes.Status502BadGateway,
                new { error = "CarteGriseOCR service is unavailable.", details = ex.Message });
        }
    }

}
