using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using SalaryCalculator.GatewayApi;
using SalaryCalculator.GatewayApi.Clients;
using SalaryCalculator.GatewayApi.Endpoints;
using SalaryCalculator.GatewayApi.Middleware;
using SalaryCalculator.GatewayApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptions<DownstreamServices>()
    .Bind(builder.Configuration.GetSection(DownstreamServices.SectionName))
    .Validate(services => services.IsValid(), "The Services section of appsettings.json has invalid values.")
    .ValidateOnStart();

builder.Services.AddHttpClient<ISalaryClient, SalaryClient>((serviceProvider, client) =>
{
    var services = serviceProvider.GetRequiredService<IOptions<DownstreamServices>>().Value;
    client.BaseAddress = new Uri(services.SalaryBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(services.TimeoutSeconds);
});

builder.Services.AddHttpClient<ITaxClient, TaxClient>((serviceProvider, client) =>
{
    var services = serviceProvider.GetRequiredService<IOptions<DownstreamServices>>().Value;
    client.BaseAddress = new Uri(services.TaxBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(services.TimeoutSeconds);
});

builder.Services.AddTransient<ICalculationService, CalculationService>();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;
    options.SerializerOptions.PropertyNameCaseInsensitive = false;
    options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});
builder.Services.AddExceptionHandler<GatewayExceptionHandler>();
// A malformed request body is a 400 in every environment (Development would otherwise throw and show up as a 500).
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Serves the built React page from wwwroot, so one URL (http://localhost:5000) is enough once the page is built.
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/health", () => TypedResults.Ok(new { status = "ok" })).ExcludeFromDescription();
app.MapCalculationEndpoints();

app.Run();
