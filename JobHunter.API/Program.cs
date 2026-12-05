
using JobHunter.API.Middleware;
using JobHunter.API.Services;
using JobHunter.Application.Interfaces;
using JobHunter.Application.Services;
using JobHunter.Infrastructure;
using JobHunter.Infrastructure.Concurrency;
using JobHunter.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ==============================
// API configuration
// ==============================

builder.Services.AddControllers();

builder.Services.AddProblemDetails();

builder.Services.AddExceptionHandler<
    GlobalExceptionHandler>();

// ==============================
// Infrastructure
// ==============================

builder.Services.AddInfrastructure(
    builder.Configuration);
builder.Services.AddScoped<
    IJobApplicationRepository,
    JobApplicationRepository>();

// ==============================
// Application services
// ==============================

builder.Services.AddScoped<
    IJobService,
    JobService>();

builder.Services.AddScoped<
    IJobInteractionService,
    JobInteractionService>();

builder.Services.AddScoped<
    IJobApplicationService,
    JobApplicationService>();

builder.Services.AddScoped<
    IDuplicateDetectionService,
    DuplicateDetectionService>();

builder.Services.AddScoped<
    IJobSearchProfileService,
    JobSearchProfileService>();

// ==============================
// Import concurrency
// ==============================

builder.Services.AddSingleton<
    IJobImportLock,
    JobImportLock>();

builder.Services.AddScoped<JobImportService>();

builder.Services.AddScoped<IJobImportService>(
    serviceProvider =>
        new SynchronizedJobImportService(
            serviceProvider.GetRequiredService<
                JobImportService>(),

            serviceProvider.GetRequiredService<
                IJobImportLock>()));

// ==============================
// Search execution
// ==============================

builder.Services.AddScoped<
    ISearchImportRunner,
    ScopedSearchImportRunner>();

builder.Services.AddScoped<
    ISearchExecutionService,
    SearchExecutionService>();

// ==============================
// Build application
// ==============================

var app = builder.Build();
Console.WriteLine(
    $"IJobApplicationRepository registered: " +
    builder.Services.Any(x =>
        x.ServiceType == typeof(IJobApplicationRepository)));

// ==============================
// Middleware
// ==============================

app.UseExceptionHandler();

app.UseHttpsRedirection();

// ==============================
// REST API endpoints
// ==============================

app.MapControllers();

// ==============================
// Health endpoint
// ==============================

app.MapGet("/", () =>
    Results.Ok(new
    {
        Application = "JobHunter API",
        Status = "Running"
    }));

// ==============================
// Development diagnostics
// ==============================

if (app.Environment.IsDevelopment())
{
    app.MapGet("/debug/controllers", () =>
    {
        var manager = app.Services.GetRequiredService<
            Microsoft.AspNetCore.Mvc.ApplicationParts
                .ApplicationPartManager>();

        var feature = new Microsoft.AspNetCore.Mvc
            .Controllers.ControllerFeature();

        manager.PopulateFeature(feature);

        return Results.Ok(
            feature.Controllers
                .Select(x => x.FullName)
                .ToList());
    });

    app.MapGet("/debug/routes", () =>
    {
        return Results.Ok(
            ((IEndpointRouteBuilder)app)
                .DataSources
                .SelectMany(x => x.Endpoints)
                .OfType<RouteEndpoint>()
                .Select(x => new
                {
                    Route = x.RoutePattern.RawText,
                    Name = x.DisplayName
                })
                .ToList());
    });
}

// ==============================
// Start application
// ==============================

app.Run();

public partial class Program
{
}
