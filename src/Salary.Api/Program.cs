using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using SalaryCalculator.SalaryApi;
using SalaryCalculator.SalaryApi.Endpoints;
using SalaryCalculator.SalaryApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptions<SalaryRules>()
    .Bind(builder.Configuration.GetSection(SalaryRules.SectionName))
    .Validate(rules => rules.IsValid(), "The SalaryRules section of appsettings.json has invalid values.")
    .ValidateOnStart();

builder.Services.AddSingleton<IProvidentFundCalculator, ProvidentFundCalculator>();
builder.Services.AddSingleton<ISalaryStructureCalculator, SalaryStructureCalculator>();
builder.Services.AddSingleton<ISalaryRequestValidator, SalaryRequestValidator>();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;
    options.SerializerOptions.PropertyNameCaseInsensitive = false;
    options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});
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

app.MapGet("/health", () => TypedResults.Ok(new { status = "ok" })).ExcludeFromDescription();
app.MapSalaryEndpoints();

app.Run();
