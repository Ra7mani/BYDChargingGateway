namespace BYDChargingGateway.Configuration;

public sealed class ExternalServicesOptions
{
    public const string SectionName = "ExternalServices";

    public ServiceEndpointOptions CarteGriseOCR { get; init; } = new();
    public ServiceEndpointOptions KeyclockAuth  { get; init; } = new();
    public ServiceEndpointOptions OTP           { get; init; } = new();
}

public sealed class ServiceEndpointOptions
{
    public string BaseUrl    { get; init; } = string.Empty;

    public string SwaggerUrl { get; init; } = string.Empty;
}
