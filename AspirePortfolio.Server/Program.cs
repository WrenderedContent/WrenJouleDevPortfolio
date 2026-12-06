using AspirePortfolio.Server.Interfaces;
using AspirePortfolio.Server.Services;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

// Dependency injection
builder.Services.AddMemoryCache();

// REAL API CALLS!!!
var appVersion = Assembly.GetEntryAssembly()?.GetName().Version?.ToString(3) ?? "1.0.0";
builder.Services.AddHttpClient("ZipClient", client =>
{
    // This API lets us convert US zip codes to Latitude + Longitude
    client.BaseAddress = new Uri("https://zippopotam.us/");
});

builder.Services.AddHttpClient("NwsClient", (sp, client) =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    string userHeader = $"{config["Server:Site"]}/{appVersion} ({config["Server:GitHub"]})";
    client.BaseAddress = new Uri("https://api.weather.gov/");
    client.DefaultRequestHeaders.Add("User-Agent", userHeader);
    client.DefaultRequestHeaders.Add("Accept", "application/geo+json");
});


builder.Services.AddScoped<IWeatherService, UsZipCodeWeatherService>();

// Add services for controllers
builder.Services.AddProblemDetails();
builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();
app.UseHttpsRedirection();
app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapDefaultEndpoints();

app.UseFileServer();
app.MapFallbackToFile("index.html");

app.Run();


