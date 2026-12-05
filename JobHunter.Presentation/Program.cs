using JobHunter.Presentation.ApiClients;
using JobHunter.Presentation.Components;
using JobHunter.Presentation.Services;

var builder = WebApplication.CreateBuilder(args);

// Blazor

builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();

// API client

var apiBaseUrl =
    builder.Configuration["ApiSettings:BaseUrl"]
    ?? throw new InvalidOperationException(
        "API base URL is missing.");

builder.Services.AddHttpClient<JobHunterApiClient>(
    client =>
    {
        client.BaseAddress = new Uri(apiBaseUrl);

        client.Timeout = TimeSpan.FromMinutes(5);
    });

// Presentation services

builder.Services.AddScoped<JobFilteringService>();

builder.Services.AddScoped<ApplicationFilteringService>();

builder.Services.AddScoped<DashboardService>();

var app = builder.Build();

// Middleware

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(
        "/Error",
        createScopeForErrors: true);

    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAntiforgery();

// Static files

app.MapStaticAssets();

// Blazor endpoints

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();