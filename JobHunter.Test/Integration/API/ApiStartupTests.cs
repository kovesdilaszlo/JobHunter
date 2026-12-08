using System.Net;
using System.Text.Json;
using JobHunter.API;
using JobHunter.Application.Interfaces;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace JobHunter.Test.Integration.API;

public sealed class ApiStartupTests
    : IClassFixture<JobHunterApiFactory>,
      IDisposable
{
    private readonly JobHunterApiFactory _factory;

    private readonly HttpClient _client;

    public ApiStartupTests(
        JobHunterApiFactory factory)
    {
        _factory = factory;

        _client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false
            });
    }

    [Fact]
    public void EntryPointAssembly_IsJobHunterApi()
    {
        var assemblyName = typeof(ApiAssemblyMarker)
            .Assembly
            .GetName()
            .Name;

        Assert.Equal(
            "JobHunter.API",
            assemblyName);
    }

    [Fact]
    public void HostedApplication_IsJobHunterApi()
    {
        var environment = _factory.Services
            .GetRequiredService<IHostEnvironment>();

        Assert.Equal(
            "JobHunter.API",
            environment.ApplicationName);
    }

    [Fact]
    public async Task ApiRoot_ReturnsSuccess()
    {
        using var response = await _client.GetAsync("/");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        Assert.Equal(
            "application/json",
            response.Content.Headers.ContentType?.MediaType);

        var content =
            await response.Content.ReadAsStringAsync();

        using var document =
            JsonDocument.Parse(content);

        var root = document.RootElement;

        Assert.Equal(
            "JobHunter API",
            root.GetProperty("application").GetString());

        Assert.Equal(
            "Running",
            root.GetProperty("status").GetString());
    }

    [Theory]
    [InlineData(typeof(IJobRepository))]
    [InlineData(typeof(IJobApplicationRepository))]
    [InlineData(typeof(IJobSearchProfileRepository))]
    [InlineData(typeof(ISearchExecutionRepository))]
    [InlineData(typeof(IJobService))]
    [InlineData(typeof(IJobApplicationService))]
    [InlineData(typeof(IJobInteractionService))]
    [InlineData(typeof(IJobEditingService))]
    [InlineData(typeof(IDuplicateDetectionService))]
    [InlineData(typeof(IJobImportService))]
    [InlineData(typeof(IJobImportLock))]
    [InlineData(typeof(IJobSearchProfileService))]
    [InlineData(typeof(ISearchExecutionService))]
    [InlineData(typeof(ISearchImportRunner))]
    [InlineData(typeof(IApiQuotaService))]
    [InlineData(typeof(IProfessionalProfileRepository))]
    [InlineData(typeof(IProfessionalProfileService))]
    public void RequiredService_CanBeResolved(
        Type serviceType)
    {
        using var scope =
            _factory.Services.CreateScope();

        var service = scope.ServiceProvider
            .GetRequiredService(serviceType);

        Assert.NotNull(service);
    }

    [Theory]
    [InlineData(typeof(IJobRepository))]
    [InlineData(typeof(IJobApplicationRepository))]
    [InlineData(typeof(IJobSearchProfileRepository))]
    [InlineData(typeof(ISearchExecutionRepository))]
    [InlineData(typeof(IProfessionalProfileRepository))]
    public void Repository_HasSingleRegistration(
        Type repositoryType)
    {
        using var scope =
            _factory.Services.CreateScope();

        var registrations = scope.ServiceProvider
            .GetServices(repositoryType)
            .ToList();

        Assert.Single(registrations);
    }

    [Fact]
    public void ImportLock_IsSingleton()
    {
        using var firstScope =
            _factory.Services.CreateScope();

        using var secondScope =
            _factory.Services.CreateScope();

        var first = firstScope.ServiceProvider
            .GetRequiredService<IJobImportLock>();

        var second = secondScope.ServiceProvider
            .GetRequiredService<IJobImportLock>();

        Assert.Same(first, second);
    }

    [Fact]
    public void JobRepository_IsScoped()
    {
        using var firstScope =
            _factory.Services.CreateScope();

        using var secondScope =
            _factory.Services.CreateScope();

        var first = firstScope.ServiceProvider
            .GetRequiredService<IJobRepository>();

        var sameScope = firstScope.ServiceProvider
            .GetRequiredService<IJobRepository>();

        var second = secondScope.ServiceProvider
            .GetRequiredService<IJobRepository>();

        Assert.Same(first, sameScope);

        Assert.NotSame(first, second);
    }

    public void Dispose()
    {
        _client.Dispose();
    }
}