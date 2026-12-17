using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using SalaryCalculator.TaxApi;
using SalaryCalculator.TaxApi.Endpoints;
using SalaryCalculator.TaxApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptions<TaxRules>()
    .Bind(builder.Configuration.GetSection(TaxRules.SectionName))
    .Validate(rules => rules.IsValid(), "The TaxRules section of appsettings.json has invalid values.")
    .ValidateOnStart();

builder.Services.AddSingleton<ISlabTaxCalculator, SlabTaxCalculator>();
builder.Services.AddSingleton<IRebateCalculator, RebateCalculator>();
builder.Services.AddSingleton<ISurchargeCalculator, SurchargeCalculator>();
builder.Services.AddSingleton<ITaxCalculator, NewRegimeTaxCalculator>();
builder.Services.AddSingleton<ITaxRequestValidator, TaxRequestValidator>();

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
app.MapTaxEndpoints();

app.Run();
