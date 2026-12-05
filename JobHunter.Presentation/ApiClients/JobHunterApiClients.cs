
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

    public Task<List<JobModel>> GetJobsAsync(
        CancellationToken cancellationToken = default)
    {
        return GetListAsync<JobModel>(
            "api/jobs",
            cancellationToken);
    }

    public Task<JobModel?> GetJobByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return GetOptionalAsync<JobModel>(
            $"api/jobs/{id}",
            cancellationToken);
    }

    public Task UpdateJobStatusAsync(
        Guid id,
        ApplicationStatus status,
        CancellationToken cancellationToken = default)
    {
        return PatchAsync(
            $"api/jobs/{id}/status",
            new UpdateJobStatusModel(status),
            cancellationToken);
    }

    public Task ArchiveJobAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return PatchWithoutBodyAsync(
            $"api/jobs/{id}/archive",
            cancellationToken);
    }

    public Task RestoreJobAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return PatchWithoutBodyAsync(
            $"api/jobs/{id}/restore",
            cancellationToken);
    }

    // Job editing and manual import

    public async Task UpdateJobDetailsAsync(
        Guid id,
        UpdateJobDetailsModel request,
        CancellationToken cancellationToken = default)
    {
        using var response =
            await _httpClient.PutAsJsonAsync(
                $"api/jobs/{id}/details",
                request,
                cancellationToken);

        response.EnsureSuccessStatusCode();
    }

    public async Task<CreateJobResultModel>
        ImportManualJobAsync(
            ManualJobImportModel request,
            CancellationToken cancellationToken = default)
    {
        using var response =
            await _httpClient.PostAsJsonAsync(
                "api/jobs/import-url",
                request,
                cancellationToken);

        return await ReadRequiredAsync<
            CreateJobResultModel>(
                response,
                cancellationToken);
    }

    // Job interactions

    public Task SetJobViewedAsync(
        Guid id,
        bool isViewed,
        CancellationToken cancellationToken = default)
    {
        return PatchAsync(
            $"api/jobs/{id}/viewed",
            new UpdateJobViewedModel(isViewed),
            cancellationToken);
    }

    public Task SetJobSavedAsync(
        Guid id,
        bool isSaved,
        CancellationToken cancellationToken = default)
    {
        return PatchAsync(
            $"api/jobs/{id}/saved",
            new UpdateJobSavedModel(isSaved),
            cancellationToken);
    }

    public Task SetJobIgnoredAsync(
        Guid id,
        bool isIgnored,
        CancellationToken cancellationToken = default)
    {
        return PatchAsync(
            $"api/jobs/{id}/ignored",
            new UpdateJobIgnoredModel(isIgnored),
            cancellationToken);
    }

    // Applications

    public Task<List<JobApplicationModel>>
        GetApplicationsAsync(
            CancellationToken cancellationToken = default)
    {
        return GetListAsync<JobApplicationModel>(
            "api/applications",
            cancellationToken);
    }

    public Task<JobApplicationModel?>
        GetApplicationByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
    {
        return GetOptionalAsync<JobApplicationModel>(
            $"api/applications/{id}",
            cancellationToken);
    }

    public Task<JobApplicationModel?>
        GetApplicationByJobIdAsync(
            Guid jobPostingId,
            CancellationToken cancellationToken = default)
    {
        return GetOptionalAsync<JobApplicationModel>(
            $"api/applications/job/{jobPostingId}",
            cancellationToken);
    }

    public async Task<JobApplicationModel>
        CreateApplicationAsync(
            CreateJobApplicationModel request,
            CancellationToken cancellationToken = default)
    {
        using var response =
            await _httpClient.PostAsJsonAsync(
                "api/applications",
                request,
                cancellationToken);

        return await ReadRequiredAsync<
            JobApplicationModel>(
                response,
                cancellationToken);
    }

    public Task ChangeApplicationStageAsync(
        Guid id,
        UpdateApplicationStageModel request,
        CancellationToken cancellationToken = default)
    {
        return PatchAsync(
            $"api/applications/{id}/stage",
            request,
            cancellationToken);
    }

    public Task UpdateApplicationDetailsAsync(
        Guid id,
        UpdateApplicationDetailsModel request,
        CancellationToken cancellationToken = default)
    {
        return PatchAsync(
            $"api/applications/{id}/details",
            request,
            cancellationToken);
    }

    public Task UpdateApplicationDatesAsync(
        Guid id,
        UpdateApplicationDatesModel request,
        CancellationToken cancellationToken = default)
    {
        return PatchAsync(
            $"api/applications/{id}/dates",
            request,
            cancellationToken);
    }

    public Task<List<ApplicationStatusHistoryModel>>
        GetApplicationHistoryAsync(
            Guid id,
            CancellationToken cancellationToken = default)
    {
        return GetListAsync<ApplicationStatusHistoryModel>(
            $"api/applications/{id}/history",
            cancellationToken);
    }

    // Search profiles

    public Task<List<SearchProfileModel>>
        GetSearchProfilesAsync(
            CancellationToken cancellationToken = default)
    {
        return GetListAsync<SearchProfileModel>(
            "api/search-profiles",
            cancellationToken);
    }

    public Task<SearchProfileModel?> GetProfileByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return GetOptionalAsync<SearchProfileModel>(
            $"api/search-profiles/{id}",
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

    public Task SetProfileEnabledAsync(
        Guid id,
        bool isEnabled,
        CancellationToken cancellationToken = default)
    {
        var action = isEnabled ? "enable" : "disable";

        return PatchWithoutBodyAsync(
            $"api/search-profiles/{id}/{action}",
            cancellationToken);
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

    public Task<List<SearchExecutionModel>>
        GetSearchHistoryAsync(
            int count = 50,
            CancellationToken cancellationToken = default)
    {
        return GetListAsync<SearchExecutionModel>(
            $"api/search-executions?count={count}",
            cancellationToken);
    }

    public Task<SearchExecutionModel?>
        GetSearchExecutionAsync(
            Guid id,
            CancellationToken cancellationToken = default)
    {
        return GetOptionalAsync<SearchExecutionModel>(
            $"api/search-executions/{id}",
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

    // HTTP helpers

    private async Task<List<T>> GetListAsync<T>(
        string url,
        CancellationToken cancellationToken)
    {
        return await _httpClient.GetFromJsonAsync<List<T>>(
            url,
            cancellationToken)
            ?? new List<T>();
    }

    private async Task<T?> GetOptionalAsync<T>(
        string url,
        CancellationToken cancellationToken)
        where T : class
    {
        using var response =
            await _httpClient.GetAsync(
                url,
                cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        return await ReadRequiredAsync<T>(
            response,
            cancellationToken);
    }

    private async Task PatchAsync<T>(
        string url,
        T request,
        CancellationToken cancellationToken)
    {
        using var response =
            await _httpClient.PatchAsJsonAsync(
                url,
                request,
                cancellationToken);

        response.EnsureSuccessStatusCode();
    }

    private async Task PatchWithoutBodyAsync(
        string url,
        CancellationToken cancellationToken)
    {
        using var response =
            await _httpClient.PatchAsync(
                url,
                null,
                cancellationToken);

        response.EnsureSuccessStatusCode();
    }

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
