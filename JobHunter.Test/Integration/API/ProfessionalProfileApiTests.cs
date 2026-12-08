using System.Net;
using System.Net.Http.Json;
using JobHunter.API;
using JobHunter.Application.DTOs;
using JobHunter.Domain.Entities;
using JobHunter.Domain.Enums;
using JobHunter.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace JobHunter.Test.Integration.API;

public sealed class ProfessionalProfileApiTests
{
    private const string Route = "/api/professional-profile";
    private static readonly ProfileIdentity Identity = new("Synthetic Applicant", Email: "test@example.com");

    private sealed class ProfileApiHost : IDisposable
    {
        private readonly SqliteConnection _connection = new("Data Source=:memory:;Foreign Keys=True");
        private readonly WebApplicationFactory<ApiAssemblyMarker> _rootFactory = new();
        private readonly WebApplicationFactory<ApiAssemblyMarker> _factory;
        public HttpClient Client { get; }

        public ProfileApiHost()
        {
            _connection.Open();
            _factory = _rootFactory.WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Development");
                builder.ConfigureTestServices(services =>
                {
                    services.RemoveAll<DbContextOptions<JobHunterDbContext>>();
                    services.RemoveAll<IDbContextOptionsConfiguration<JobHunterDbContext>>();
                    services.RemoveAll<JobHunterDbContext>();
                    services.AddDbContext<JobHunterDbContext>(options => options.UseSqlite(_connection));
                });
            });
            Client = _factory.CreateClient(new WebApplicationFactoryClientOptions
            { BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false });
            using var scope = _factory.Services.CreateScope();
            scope.ServiceProvider.GetRequiredService<JobHunterDbContext>().Database.EnsureCreated();
        }

        public void Dispose()
        {
            Client.Dispose();
            _rootFactory.Dispose();
            _connection.Dispose();
        }
    }

    [Fact]
    public async Task Profile_CreateReadUpdateExportDelete_UsesIsolatedDatabase()
    {
        using var host = new ProfileApiHost();
        var client = host.Client;
        using (var missing = await client.GetAsync(Route)) Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        var skill = new ProfileEntryData(Guid.NewGuid(), ProfileEntryKind.Skill, "C#", "Programming", Level: "Intermediate");
        using var create = await client.PutAsJsonAsync(Route, new SaveProfessionalProfileRequest(null, Identity, [skill]));
        Assert.Equal(HttpStatusCode.OK, create.StatusCode);
        var created = await create.Content.ReadFromJsonAsync<ProfessionalProfileDto>();
        Assert.NotNull(created);
        var read = await client.GetFromJsonAsync<ProfessionalProfileDto>(Route);
        Assert.NotNull(read);
        Assert.Equal(created.Version, read.Version);
        using var update = await client.PutAsJsonAsync(Route,
            new SaveProfessionalProfileRequest(read.Version, Identity with { Headline = "Updated" }, [skill]));
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        var updated = await update.Content.ReadFromJsonAsync<ProfessionalProfileDto>();
        Assert.NotNull(updated);
        using var export = await client.GetAsync($"{Route}/export");
        Assert.Equal(HttpStatusCode.OK, export.StatusCode);
        Assert.Equal("application/json", export.Content.Headers.ContentType?.MediaType);
        Assert.True(export.Headers.CacheControl?.NoStore == true);
        Assert.Contains("jobhunter-professional-profile.json", export.Content.Headers.ContentDisposition?.ToString() ?? "");
        var exported = await export.Content.ReadFromJsonAsync<ProfessionalProfileDto>();
        Assert.Equal("Updated", exported?.Identity.Headline);
        using var delete = await client.DeleteAsync($"{Route}?version={updated.Version:D}");
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        using var after = await client.GetAsync(Route);
        Assert.Equal(HttpStatusCode.NotFound, after.StatusCode);
    }

    [Fact]
    public async Task Profile_InvalidRequest_Returns400AndDoesNotSave()
    {
        using var host = new ProfileApiHost();
        var skill = new ProfileEntryData(Guid.NewGuid(), ProfileEntryKind.Skill, "SQL", "Database", Level: "Advanced", IsVerified: true);
        using var response = await host.Client.PutAsJsonAsync(Route, new SaveProfessionalProfileRequest(null, Identity, [skill]));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("ProfileEvidenceRequired", await response.Content.ReadAsStringAsync());
        using var missing = await host.Client.GetAsync(Route);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Profile_StaleUpdateAndDelete_Return409()
    {
        using var host = new ProfileApiHost();
        using var create = await host.Client.PutAsJsonAsync(Route, new SaveProfessionalProfileRequest(null, Identity, []));
        create.EnsureSuccessStatusCode();
        var created = (await create.Content.ReadFromJsonAsync<ProfessionalProfileDto>())!;
        using var update = await host.Client.PutAsJsonAsync(Route, new SaveProfessionalProfileRequest(created.Version, Identity, []));
        update.EnsureSuccessStatusCode();
        using var stale = await host.Client.PutAsJsonAsync(Route, new SaveProfessionalProfileRequest(created.Version, Identity, []));
        Assert.Equal(HttpStatusCode.Conflict, stale.StatusCode);
        using var delete = await host.Client.DeleteAsync($"{Route}?version={created.Version:D}");
        Assert.Equal(HttpStatusCode.Conflict, delete.StatusCode);
    }
}
