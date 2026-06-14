using Host.Polymarket;
using Host.Polymarket.Alerts;
using Host.Polymarket.Clob;
using Host.Polymarket.Gamma;
using Host.Polymarket.Services;
using Host.Telegram;
using Polly;
using Polly.Extensions.Http;
using Refit;
using Serilog;

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Debug)
    .MinimumLevel.Override("Microsoft.AspNetCore", Serilog.Events.LogEventLevel.Debug)
    .Enrich.FromLogContext()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

try
{
    Log.Information("Starting LudoMarket host");

    var builder = WebApplication.CreateBuilder(args);
    builder.Host.UseSerilog();

    // Add services to the container.
    // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
    builder.Services.AddOpenApi();

    // Configure Polymarket settings
    builder.Services.Configure<PolymarketSettings>(
        builder.Configuration.GetSection(PolymarketSettings.SectionName));

    // Configure alert settings
    builder.Services.Configure<AlertSettings>(
        builder.Configuration.GetSection(AlertSettings.SectionName));
    builder.Services.AddMemoryCache();
    builder.Services.AddSingleton<MarketStateStore>();

    // Configure Gamma API client with Polly retry policy
    builder.Services
        .AddRefitClient<IGammaApi>()
        .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://gamma-api.polymarket.com"))
        .AddPolicyHandler(GetRetryPolicy());

    // Configure WebSocket client and hosted service
    builder.Services.AddSingleton<ClobWebSocketClient>();
    builder.Services.AddHostedService<MarketWatcherService>();

    // Configure Telegram notifications
    builder.Services.Configure<TelegramSettings>(
        builder.Configuration.GetSection(TelegramSettings.SectionName));
    builder.Services.AddHttpClient<ITelegramNotificationService, TelegramNotificationService>();

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }

    app.UseHttpsRedirection();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

// Polly retry policy for transient HTTP errors
static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
{
    return HttpPolicyExtensions
        .HandleTransientHttpError()
        .WaitAndRetryAsync(3, retryAttempt =>
            TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
}