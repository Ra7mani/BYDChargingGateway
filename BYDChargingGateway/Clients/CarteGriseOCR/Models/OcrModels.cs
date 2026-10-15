namespace BYDChargingGateway.Clients.CarteGriseOCR.Models;

public sealed class OcrExtractResponse
{
    public CarteGriseData Data             { get; init; } = new();
    public string         RawText          { get; init; } = string.Empty;
    public long           ProcessingTimeMs { get; init; }
}

public sealed class CarteGriseData
{
    public string?   NumeroImmatriculation          { get; init; }
    public DateTime? DatePremiereImmatriculation    { get; init; }
    public string?   NomProprietaire                { get; init; }
    public string?   Adresse                        { get; init; }
    public string?   MarqueVehicule                 { get; init; }
    public string?   NumeroVIN                      { get; init; }
    public string?   NumeroCIN                      { get; init; }
    public string?   TypeConstructeur               { get; init; }
    public string?   NumeroSerie                    { get; init; }
    public string?   RawNomComplet                  { get; init; }
    public double    ConfidenceScore                { get; init; }
}
