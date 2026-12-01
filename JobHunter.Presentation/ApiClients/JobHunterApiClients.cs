
using System.Net.Http.Json;
using JobHunter.Presentation.Models;

namespace JobHunter.Presentation.ApiClients;

public sealed class JobHunterApiClient
{
    private readonly HttpClient _httpClient;

    public JobHunterApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<JobModel>> GetJobsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _httpClient
            .GetFromJsonAsync<List<JobModel>>(
                "api/jobs",
                cancellationToken)
            ?? new List<JobModel>();
    }

    public async Task<List<SearchProfileModel>>
        GetSearchProfilesAsync(
            CancellationToken cancellationToken = default)
    {
        return await _httpClient
            .GetFromJsonAsync<List<SearchProfileModel>>(
                "api/search-profiles",
                cancellationToken)
            ?? new List<SearchProfileModel>();
    }

    public async Task<List<SearchExecutionModel>>
        GetSearchHistoryAsync(
            int count = 50,
            CancellationToken cancellationToken = default)
    {
        return await _httpClient
            .GetFromJsonAsync<List<SearchExecutionModel>>(
                $"api/search-executions?count={count}",
                cancellationToken)
            ?? new List<SearchExecutionModel>();
    }

    public async Task<ApiQuotaModel> GetQuotaAsync(
        CancellationToken cancellationToken = default)
    {
        return await _httpClient
            .GetFromJsonAsync<ApiQuotaModel>(
                "api/quota/jooble",
                cancellationToken)
            ?? throw new InvalidOperationException(
                "API quota data is unavailable.");
    }

    public async Task<SearchProfileModel> CreateProfileAsync(
        CreateSearchProfileModel request,
        CancellationToken cancellationToken = default)
    {
        using var response =
            await _httpClient.PostAsJsonAsync(
                "api/search-profiles",
                request,
                cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<SearchProfileModel>(
                cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException(
                "Profile creation returned no data.");
    }

    public async Task UpdateProfileAsync(
        Guid id,
        UpdateSearchProfileModel request,
        CancellationToken cancellationToken = default)
    {
        using var response =
            await _httpClient.PutAsJsonAsync(
                $"api/search-profiles/{id}",
                request,
                cancellationToken);

        response.EnsureSuccessStatusCode();
    }

    public async Task SetProfileEnabledAsync(
        Guid id,
        bool enabled,
        CancellationToken cancellationToken = default)
    {
        var action = enabled ? "enable" : "disable";

        await SendPatchAsync(
            $"api/search-profiles/{id}/{action}",
            cancellationToken);
    }

    public async Task<SearchExecutionModel> StartSearchAsync(
        StartSearchModel request,
        CancellationToken cancellationToken = default)
    {
        using var response =
            await _httpClient.PostAsJsonAsync(
                "api/search-executions",
                request,
                cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<SearchExecutionModel>(
                cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException(
                "Search execution returned no data.");
    }

    public async Task UpdateJobStatusAsync(
        Guid id,
        ApplicationStatus status,
        CancellationToken cancellationToken = default)
    {
        using var response =
            await _httpClient.PatchAsJsonAsync(
                $"api/jobs/{id}/status",
                new UpdateJobStatusModel(status),
                cancellationToken);

        response.EnsureSuccessStatusCode();
    }

    public Task ArchiveJobAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return SendPatchAsync(
            $"api/jobs/{id}/archive",
            cancellationToken);
    }

    public Task RestoreJobAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return SendPatchAsync(
            $"api/jobs/{id}/restore",
            cancellationToken);
    }

    private async Task SendPatchAsync(
        string endpoint,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Patch,
            endpoint);

        using var response =
            await _httpClient.SendAsync(
                request,
                cancellationToken);

        response.EnsureSuccessStatusCode();
    }
}
