using System.Globalization;
using JobHunter.Presentation.ApiClients;
using JobHunter.Presentation.Components;
using JobHunter.Presentation.Services;
using Microsoft.AspNetCore.Localization;

var builder = WebApplication.CreateBuilder(args);

// Blazor

builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();

// Localization

builder.Services.AddLocalization(options =>
{
    options.ResourcesPath = "Resources";
});

builder.Services.Configure<RequestLocalizationOptions>(
    options =>
    {
        var supportedCultures = new[]
        {
            new CultureInfo("en-US"),
            new CultureInfo("hu-HU")
        };

        options.DefaultRequestCulture =
            new RequestCulture("en-US");

        options.SupportedCultures =
            supportedCultures;

        options.SupportedUICultures =
            supportedCultures;

        options.RequestCultureProviders =
            new List<IRequestCultureProvider>
            {
                new CookieRequestCultureProvider()
            };
    });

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

builder.Services.AddHttpClient<ProfessionalProfileApiClient>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.Timeout = TimeSpan.FromMinutes(1);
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

app.UseRequestLocalization();

app.UseAntiforgery();

app.MapStaticAssets();

// Blazor endpoints

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();