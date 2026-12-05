using JobHunter.Presentation.Models;

namespace JobHunter.Presentation.Services;

public sealed class JobFilteringService
{
    public IReadOnlyList<JobModel> FilterAndSort(
        IEnumerable<JobModel> jobs,
        IReadOnlyDictionary<Guid, ApplicationStage> stages,
        JobFilterModel filter,
        TimeZoneInfo? timeZone = null)
    {
        ArgumentNullException.ThrowIfNull(jobs);
        ArgumentNullException.ThrowIfNull(stages);
        ArgumentNullException.ThrowIfNull(filter);

        var validationError = filter.Validate();

        if (validationError is not null)
        {
            throw new ArgumentException(
                validationError,
                nameof(filter));
        }

        timeZone ??= TimeZoneInfo.Local;

        var query = jobs
            .Where(job =>
                filter.IncludeArchived ||
                !job.IsArchived)

            .Where(job =>
                filter.IncludeIgnored ||
                !job.IsIgnored)

            .Where(job =>
                MatchesGlobalSearch(
                    job,
                    filter.SearchText))

            .Where(job =>
                ContainsText(
                    job.Title,
                    filter.Title))

            .Where(job =>
                ContainsText(
                    job.DisplayCompany,
                    filter.Company))

            .Where(job =>
                ContainsText(
                    job.DisplayLocation,
                    filter.Location))

            .Where(job =>
                !filter.UnknownCompanyOnly ||
                string.IsNullOrWhiteSpace(job.Company))

            .Where(job =>
                !filter.UnknownLocationOnly ||
                string.IsNullOrWhiteSpace(job.Location))

            .Where(job =>
                !filter.WorkArrangement.HasValue ||
                job.WorkArrangement ==
                    filter.WorkArrangement.Value)

            .Where(job =>
                !filter.SourceType.HasValue ||
                job.Sources.Any(source =>
                    source.SourceType ==
                        filter.SourceType.Value))

            .Where(job =>
                !filter.ApplicationStage.HasValue ||
                GetStage(job.Id, stages) ==
                    filter.ApplicationStage.Value)

            .Where(job =>
                MatchesSavedStatus(
                    job.IsSaved,
                    filter.SavedStatus))

            .Where(job =>
                MatchesViewingStatus(
                    job.IsViewed,
                    filter.ViewingStatus))

            .Where(job =>
                !filter.NeverViewedOnly ||
                !job.LastViewedAt.HasValue)

            .Where(job =>
                MatchesDateRange(
                    job.DiscoveredAt,
                    filter.DiscoveredFrom,
                    filter.DiscoveredTo,
                    timeZone))

            .Where(job =>
                MatchesDateRange(
                    job.LastViewedAt,
                    filter.LastViewedFrom,
                    filter.LastViewedTo,
                    timeZone));

        return ApplySorting(
                query,
                stages,
                filter)
            .ToList();
    }

    // Global search

    private static bool MatchesGlobalSearch(
        JobModel job,
        string? search)
    {
        if (string.IsNullOrWhiteSpace(search))
            return true;

        return ContainsText(job.Title, search)
            || ContainsText(job.DisplayCompany, search)
            || ContainsText(job.DisplayLocation, search)
            || ContainsText(job.Description, search)
            || job.Sources.Any(source =>
                ContainsText(
                    source.SourceType.ToString(),
                    search));
    }

    // Text filtering

    private static bool ContainsText(
        string? value,
        string? search)
    {
        if (string.IsNullOrWhiteSpace(search))
            return true;

        return value?.Contains(
            search.Trim(),
            StringComparison.OrdinalIgnoreCase)
            ?? false;
    }

    // Saved filtering

    private static bool MatchesSavedStatus(
        bool isSaved,
        SavedFilter filter)
    {
        return filter switch
        {
            SavedFilter.Saved => isSaved,

            SavedFilter.NotSaved => !isSaved,

            _ => true
        };
    }

    // Viewing filtering

    private static bool MatchesViewingStatus(
        bool isViewed,
        ViewingFilter filter)
    {
        return filter switch
        {
            ViewingFilter.Viewed => isViewed,

            ViewingFilter.Unread => !isViewed,

            _ => true
        };
    }

    // Date filtering

    private static bool MatchesDateRange(
        DateTimeOffset? value,
        DateOnly? from,
        DateOnly? to,
        TimeZoneInfo timeZone)
    {
        if (!from.HasValue && !to.HasValue)
            return true;

        if (!value.HasValue)
            return false;

        var localDateTime = TimeZoneInfo.ConvertTime(
            value.Value,
            timeZone);

        var date = DateOnly.FromDateTime(
            localDateTime.DateTime);

        if (from.HasValue && date < from.Value)
            return false;

        if (to.HasValue && date > to.Value)
            return false;

        return true;
    }

    // Application stage

    private static ApplicationStage GetStage(
        Guid jobId,
        IReadOnlyDictionary<Guid, ApplicationStage> stages)
    {
        return stages.TryGetValue(jobId, out var stage)
            ? stage
            : ApplicationStage.NotApplied;
    }

    // Sorting

    private static IOrderedEnumerable<JobModel> ApplySorting(
        IEnumerable<JobModel> jobs,
        IReadOnlyDictionary<Guid, ApplicationStage> stages,
        JobFilterModel filter)
    {
        var ascending =
            filter.SortDirection == SortDirection.Ascending;

        IOrderedEnumerable<JobModel> ordered =
            filter.SortColumn switch
            {
                JobSortColumn.Title =>
                    SortText(
                        jobs,
                        job => job.Title,
                        ascending),

                JobSortColumn.Company =>
                    SortText(
                        jobs,
                        job => job.Company,
                        ascending),

                JobSortColumn.Location =>
                    SortText(
                        jobs,
                        job => job.Location,
                        ascending),

                JobSortColumn.WorkArrangement =>
                    SortText(
                        jobs,
                        job => GetArrangementLabel(
                            job.WorkArrangement),
                        ascending),

                JobSortColumn.ViewingStatus =>
                    SortValue(
                        jobs,
                        job => job.IsViewed,
                        ascending),

                JobSortColumn.SavedStatus =>
                    SortValue(
                        jobs,
                        job => job.IsSaved,
                        ascending),

                JobSortColumn.ApplicationStage =>
                    SortValue(
                        jobs,
                        job => GetStage(job.Id, stages),
                        ascending),

                JobSortColumn.DiscoveredAt =>
                    SortValue(
                        jobs,
                        job => job.DiscoveredAt,
                        ascending),

                JobSortColumn.LastViewedAt =>
                    SortNullableDate(
                        jobs,
                        job => job.LastViewedAt,
                        ascending),

                _ => jobs
                    .OrderBy(job => job.IsViewed)
                    .ThenByDescending(
                        job => job.DiscoveredAt)
            };

        return ordered.ThenBy(job => job.Id);
    }

    private static string? GetArrangementLabel(
        WorkArrangement arrangement)
    {
        return arrangement switch
        {
            WorkArrangement.Unknown => null,
            WorkArrangement.OnSite => "On-site",
            WorkArrangement.Hybrid => "Hybrid",
            WorkArrangement.Remote => "Remote",
            _ => arrangement.ToString()
        };
    }

    private static IOrderedEnumerable<JobModel> SortText(
        IEnumerable<JobModel> jobs,
        Func<JobModel, string?> selector,
        bool ascending)
    {
        var ordered = jobs.OrderBy(job =>
            string.IsNullOrWhiteSpace(selector(job)));

        return ascending
            ? ordered.ThenBy(
                selector,
                StringComparer.OrdinalIgnoreCase)

            : ordered.ThenByDescending(
                selector,
                StringComparer.OrdinalIgnoreCase);
    }

    private static IOrderedEnumerable<JobModel> SortValue<T>(
        IEnumerable<JobModel> jobs,
        Func<JobModel, T> selector,
        bool ascending)
    {
        return ascending
            ? jobs.OrderBy(selector)
            : jobs.OrderByDescending(selector);
    }

    private static IOrderedEnumerable<JobModel>
        SortNullableDate(
            IEnumerable<JobModel> jobs,
            Func<JobModel, DateTimeOffset?> selector,
            bool ascending)
    {
        var ordered = jobs.OrderBy(job =>
            !selector(job).HasValue);

        return ascending
            ? ordered.ThenBy(selector)
            : ordered.ThenByDescending(selector);
    }
}