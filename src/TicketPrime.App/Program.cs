using CineTop.App.Components;
using CineTop.App.Services;
using Microsoft.AspNetCore.Components.Server;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.Configure<CircuitOptions>(options =>
{
    options.DetailedErrors = builder.Environment.IsDevelopment();
});
var apiBaseUrl = builder.Configuration["CineTopApi:BaseUrl"];
if (string.IsNullOrWhiteSpace(apiBaseUrl))
{
    if (!builder.Environment.IsDevelopment())
        throw new InvalidOperationException("Configure a variável CineTopApi__BaseUrl no ambiente de produção.");

    apiBaseUrl = "http://localhost:5248/";
}
builder.Services.AddHttpClient<CineTopApiClient>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
});
builder.Services.AddScoped<UserSessionState>();
builder.Services.AddScoped<CartState>();
builder.Services.AddScoped<AuthOverlayState>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
