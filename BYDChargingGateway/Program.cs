using BYDChargingGateway.Clients.CarteGriseOCR;
using BYDChargingGateway.Clients.KeyclockAuth;
using BYDChargingGateway.Clients.OTP;
using BYDChargingGateway.Configuration;
using Microsoft.OpenApi.Models;
using Refit;

var builder = WebApplication.CreateBuilder(args);

// ── Configuration ────────────────────────────────────────────────────────────
builder.Services.Configure<ExternalServicesOptions>(
    builder.Configuration.GetSection(ExternalServicesOptions.SectionName));

var extServices = builder.Configuration
    .GetSection(ExternalServicesOptions.SectionName)
    .Get<ExternalServicesOptions>()
    ?? throw new InvalidOperationException(
        $"Missing configuration section '{ExternalServicesOptions.SectionName}'.");

// ── Refit typed clients ──────────────────────────────────────────────────────
builder.Services
    .AddRefitClient<ICarteGriseOCRClient>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(extServices.CarteGriseOCR.BaseUrl));

builder.Services
    .AddRefitClient<IKeyclockAuthClient>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(extServices.KeyclockAuth.BaseUrl));

builder.Services
    .AddRefitClient<IOTPClient>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(extServices.OTP.BaseUrl));

// ── MVC + CORS ───────────────────────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

// ── Swagger / OpenAPI ────────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title       = "BYD Charging Gateway",
        Version     = "v1",
        Description = "API gateway that proxies CarteGriseOCR, KeyclockAuth, and OTP microservices."
    });

    // Include XML doc comments if the file is present (enable in .csproj with <GenerateDocumentationFile>)
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);

    // Bearer token support in Swagger UI
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name         = "Authorization",
        Type         = SecuritySchemeType.Http,
        Scheme       = "Bearer",
        BearerFormat = "JWT",
        In           = ParameterLocation.Header,
        Description  = "Enter your JWT token. Example: Bearer eyJhbGci..."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id   = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ── Build ────────────────────────────────────────────────────────────────────
var app = builder.Build();

// ── Middleware pipeline ──────────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(ui =>
    {
        // Gateway's own endpoints
        ui.SwaggerEndpoint("/swagger/v1/swagger.json", "BYD Charging Gateway (this)");

        // Aggregated external service docs
        // NOTE: the upstream services must be running for these tabs to load.
        ui.SwaggerEndpoint(extServices.CarteGriseOCR.SwaggerUrl, "CarteGrise OCR Service");
        ui.SwaggerEndpoint(extServices.KeyclockAuth.SwaggerUrl,  "Keyclock Auth Service");
        ui.SwaggerEndpoint(extServices.OTP.SwaggerUrl,           "OTP Service");

        ui.RoutePrefix = "swagger";
    });
}

app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
