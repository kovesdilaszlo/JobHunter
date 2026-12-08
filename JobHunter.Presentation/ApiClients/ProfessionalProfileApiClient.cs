using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using JobHunter.Presentation.Models;

namespace JobHunter.Presentation.ApiClients;

public sealed class ProfessionalProfileApiClient(HttpClient client)
{
    private const string Route = "api/professional-profile";

    public async Task<ProfessionalProfileModel?> GetAsync(CancellationToken cancellationToken = default)
    {
        using var response = await client.GetAsync(Route, cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        await CheckAsync(response, cancellationToken);
        return await ReadAsync(response, cancellationToken);
    }

    public async Task<ProfessionalProfileModel> SaveAsync(ProfessionalProfileModel model,
        CancellationToken cancellationToken = default)
    {
        using var response = await client.PutAsJsonAsync(Route,
            new { model.Version, model.Identity, model.Entries }, cancellationToken);
        await CheckAsync(response, cancellationToken);
        return await ReadAsync(response, cancellationToken);
    }

    public async Task DeleteAsync(Guid version, CancellationToken cancellationToken = default)
    {
        using var response = await client.DeleteAsync($"{Route}?version={version:D}", cancellationToken);
        await CheckAsync(response, cancellationToken);
    }

    public async Task<string> ExportAsync(CancellationToken cancellationToken = default)
    {
        using var response = await client.GetAsync($"{Route}/export", cancellationToken);
        await CheckAsync(response, cancellationToken);
        return await response.Content.ReadAsStringAsync(cancellationToken);
    }

    private static async Task<ProfessionalProfileModel> ReadAsync(HttpResponseMessage response,
        CancellationToken cancellationToken)
        => await response.Content.ReadFromJsonAsync<ProfessionalProfileModel>(cancellationToken: cancellationToken)
            ?? throw new ProfileRequestException("ProfileUnavailable");

    private static async Task CheckAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode) return;
        if (response.StatusCode == HttpStatusCode.Conflict) throw new ProfileRequestException("ProfileConflict");
        if (response.StatusCode == HttpStatusCode.NotFound) throw new ProfileRequestException("ProfileNotFound");
        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            string? code = null;
            try
            {
                using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
                if (body.RootElement.TryGetProperty("code", out var value)) code = value.GetString();
            }
            catch (JsonException) { }
            throw new ProfileRequestException(code ?? "ProfileInvalidRequest");
        }
        throw new ProfileRequestException("ProfileUnavailable");
    }
}
