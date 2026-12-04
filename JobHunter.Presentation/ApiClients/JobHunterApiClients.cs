
using System.Net;
using System.Net.Http.Json;
using JobHunter.Presentation.Models;

namespace JobHunter.Presentation.ApiClients;

public sealed class JobHunterApiClient
{
    private readonly HttpClient _httpClient;

    public JobHunterApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient
            ?? throw new ArgumentNullException(
                nameof(httpClient));
    }

    // Job postings

    public async Task<List<JobModel>> GetJobsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _httpClient
            .GetFromJsonAsync<List<JobModel>>(
                "api/jobs",
                cancellationToken)
            ?? new List<JobModel>();
    }

    public async Task<JobModel?> GetJobByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        using var response =
            await _httpClient.GetAsync(
                $"api/jobs/{id}",
                cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        return await ReadRequiredAsync<JobModel>(
            response,
            cancellationToken);
    }

    public async Task UpdateJobStatusAsync(
        Guid id,
        ApplicationStatus status,
        CancellationToken cancellationToken = default)
    {
        var request =
            new UpdateJobStatusModel(status);

        using var response =
            await _httpClient.PatchAsJsonAsync(
                $"api/jobs/{id}/status",
                request,
                cancellationToken);

        response.EnsureSuccessStatusCode();
    }

    public async Task ArchiveJobAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        using var response =
            await _httpClient.PatchAsync(
                $"api/jobs/{id}/archive",
                null,
                cancellationToken);

        response.EnsureSuccessStatusCode();
    }

    public async Task RestoreJobAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        using var response =
            await _httpClient.PatchAsync(
                $"api/jobs/{id}/restore",
                null,
                cancellationToken);

        response.EnsureSuccessStatusCode();
    }

    // Job interactions

    public async Task SetJobViewedAsync(
        Guid id,
        bool isViewed,
        CancellationToken cancellationToken = default)
    {
        var request =
            new UpdateJobViewedModel(isViewed);

        using var response =
            await _httpClient.PatchAsJsonAsync(
                $"api/jobs/{id}/viewed",
                request,
                cancellationToken);

        response.EnsureSuccessStatusCode();
    }

    public async Task SetJobSavedAsync(
        Guid id,
        bool isSaved,
        CancellationToken cancellationToken = default)
    {
        var request =
            new UpdateJobSavedModel(isSaved);

        using var response =
            await _httpClient.PatchAsJsonAsync(
                $"api/jobs/{id}/saved",
                request,
                cancellationToken);

        response.EnsureSuccessStatusCode();
    }

    public async Task SetJobIgnoredAsync(
        Guid id,
        bool isIgnored,
        CancellationToken cancellationToken = default)
    {
        var request =
            new UpdateJobIgnoredModel(isIgnored);

        using var response =
            await _httpClient.PatchAsJsonAsync(
                $"api/jobs/{id}/ignored",
                request,
                cancellationToken);

        response.EnsureSuccessStatusCode();
    }

    // Search profiles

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

    public async Task<SearchProfileModel?> GetProfileByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        using var response =
            await _httpClient.GetAsync(
                $"api/search-profiles/{id}",
                cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        return await ReadRequiredAsync<SearchProfileModel>(
            response,
            cancellationToken);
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

        return await ReadRequiredAsync<SearchProfileModel>(
            response,
            cancellationToken);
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
        bool isEnabled,
        CancellationToken cancellationToken = default)
    {
        var action = isEnabled
            ? "enable"
            : "disable";

        using var response =
            await _httpClient.PatchAsync(
                $"api/search-profiles/{id}/{action}",
                null,
                cancellationToken);

        response.EnsureSuccessStatusCode();
    }

    // Search execution

    public async Task<SearchExecutionModel> StartSearchAsync(
        StartSearchModel request,
        CancellationToken cancellationToken = default)
    {
        using var response =
            await _httpClient.PostAsJsonAsync(
                "api/search-executions",
                request,
                cancellationToken);

        return await ReadRequiredAsync<SearchExecutionModel>(
            response,
            cancellationToken);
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

    public async Task<SearchExecutionModel?>
        GetSearchExecutionAsync(
            Guid id,
            CancellationToken cancellationToken = default)
    {
        using var response =
            await _httpClient.GetAsync(
                $"api/search-executions/{id}",
                cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        return await ReadRequiredAsync<SearchExecutionModel>(
            response,
            cancellationToken);
    }

    // API quota

    public async Task<ApiQuotaModel> GetQuotaAsync(
        CancellationToken cancellationToken = default)
    {
        return await _httpClient
            .GetFromJsonAsync<ApiQuotaModel>(
                "api/quota/jooble",
                cancellationToken)
            ?? throw new InvalidOperationException(
                "The API returned no quota information.");
    }

    // Response handling

    private static async Task<T> ReadRequiredAsync<T>(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
        where T : class
    {
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<T>(
            cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException(
                "The API returned an empty response.");
    }
}
