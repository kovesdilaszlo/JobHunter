using JobHunter.API;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Hosting;

namespace JobHunter.Test.Integration.API;

public sealed class JobHunterApiFactory
    : WebApplicationFactory<ApiAssemblyMarker>
{
    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        builder.UseEnvironment(Environments.Development);
    }
}