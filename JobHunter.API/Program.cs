using JobHunter.API.Middleware;
using JobHunter.API.Services;
using JobHunter.Application.Interfaces;
using JobHunter.Application.Services;
using JobHunter.Infrastructure;
using JobHunter.Infrastructure.Concurrency;

var builder = WebApplication.CreateBuilder(args);

// API configuration

builder.Services.AddControllers();

builder.Services.AddProblemDetails();

builder.Services.AddExceptionHandler<
    GlobalExceptionHandler>();

// Dependency injection validation

builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes = true;
    options.ValidateOnBuild = true;
});

// Infrastructure

builder.Services.AddInfrastructure(
    builder.Configuration);

// Application services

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
    IJobEditingService,
    JobEditingService>();

builder.Services.AddScoped<
    IDuplicateDetectionService,
    DuplicateDetectionService>();

builder.Services.AddScoped<
    IJobSearchProfileService,
    JobSearchProfileService>();

builder.Services.AddScoped<IProfessionalProfileService, ProfessionalProfileService>();

// Import concurrency

builder.Services.AddSingleton<
    IJobImportLock,
    JobImportLock>();

builder.Services.AddScoped<JobImportService>();

builder.Services.AddScoped<IJobImportService>(
    serviceProvider =>
        new SynchronizedJobImportService(
            serviceProvider
                .GetRequiredService<JobImportService>(),

            serviceProvider
                .GetRequiredService<IJobImportLock>()));

// Search execution

builder.Services.AddScoped<
    ISearchImportRunner,
    ScopedSearchImportRunner>();

builder.Services.AddScoped<
    ISearchExecutionService,
    SearchExecutionService>();

var app = builder.Build();

// Middleware

app.UseExceptionHandler();

app.UseHttpsRedirection();

// Endpoints

app.MapControllers();

app.MapGet("/", () => Results.Ok(new
{
    Application = "JobHunter API",
    Status = "Running"
}));

app.Run();

public partial class Program
{
}