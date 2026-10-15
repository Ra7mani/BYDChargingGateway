using BYDChargingGateway.Clients.CarteGriseOCR.Models;
using Refit;

namespace BYDChargingGateway.Clients.CarteGriseOCR;


public interface ICarteGriseOCRClient
{
    [Multipart]
    [Post("/api/cartegrise/extract")]
    Task<OcrExtractResponse> ExtractAsync(
        [AliasAs("file")] StreamPart file,
        CancellationToken cancellationToken = default);
}
