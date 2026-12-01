
using JobHunter.Presentation.ApiClients;
using JobHunter.Presentation.Components;

var builder = WebApplication.CreateBuilder(args);

// Blazor Interactive Server
builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();

// API HTTP client
var apiBaseUrl =
    builder.Configuration["ApiSettings:BaseUrl"]
    ?? throw new InvalidOperationException(
        "API base URL is missing.");

builder.Services.AddHttpClient<JobHunterApiClient>(
    client =>
    {
        client.BaseAddress = new Uri(apiBaseUrl);

        client.Timeout =
            TimeSpan.FromMinutes(5);
    });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
