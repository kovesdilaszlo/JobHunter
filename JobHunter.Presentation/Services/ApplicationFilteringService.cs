using JobHunter.Presentation.Models;

namespace JobHunter.Presentation.Services;

public sealed class ApplicationFilteringService
{
    public IReadOnlyList<ApplicationListRow> BuildRows(
        IEnumerable<JobModel> jobs,
        IEnumerable<JobApplicationModel> applications)
    {
        ArgumentNullException.ThrowIfNull(jobs);
        ArgumentNullException.ThrowIfNull(applications);

        var jobsById = jobs.ToDictionary(x => x.Id);

        var rows = new List<ApplicationListRow>();

        foreach (var application in applications)
        {
            if (!jobsById.TryGetValue(
                application.JobPostingId,
                out var job))
            {
                throw new InvalidOperationException(
                    $"Job posting {application.JobPostingId} " +
                    "could not be found.");
            }

            rows.Add(new ApplicationListRow(job, application));
        }

        return rows;
    }

    public IReadOnlyList<ApplicationListRow> FilterAndSort(
        IEnumerable<ApplicationListRow> rows,
        ApplicationFilterModel filter,
        TimeZoneInfo? timeZone = null)
    {
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(filter);

        var validationError = filter.Validate();

        if (validationError is not null)
        {
            throw new ArgumentException(
                validationError,
                nameof(filter));
        }

        timeZone ??= TimeZoneInfo.Local;

        var query = rows

            .Where(x => MatchesGlobalSearch(
                x, filter.SearchText))

            .Where(x => ContainsText(
                x.Title, filter.Title))

            .Where(x => ContainsText(
                x.Company, filter.Company))

            .Where(x => ContainsText(
                x.NextAction, filter.NextAction))

            .Where(x =>
                !filter.UnknownCompanyOnly ||
                string.IsNullOrWhiteSpace(x.Job.Company))

            .Where(x =>
                !filter.EmptyNextActionOnly ||
                string.IsNullOrWhiteSpace(x.NextAction))

            .Where(x =>
                !filter.Stage.HasValue ||
                x.Stage == filter.Stage.Value)

            .Where(x => filter.SavedStatus switch
            {
                SavedFilter.Saved => x.IsSaved,
                SavedFilter.NotSaved => !x.IsSaved,
                _ => true
            })

            .Where(x =>
                !filter.UnknownAppliedDateOnly ||
                !x.AppliedAt.HasValue)

            .Where(x =>
                !filter.UnknownInterviewDateOnly ||
                !x.InterviewDate.HasValue)

            .Where(x => MatchesDateRange(
                x.AppliedAt,
                filter.AppliedFrom,
                filter.AppliedTo,
                timeZone))

            .Where(x => MatchesDateRange(
                x.InterviewDate,
                filter.InterviewFrom,
                filter.InterviewTo,
                timeZone));

        return ApplySorting(query, filter)
            .ThenBy(x => x.Id)
            .ToList();
    }

    private static bool MatchesGlobalSearch(
        ApplicationListRow row,
        string? search)
    {
        if (string.IsNullOrWhiteSpace(search))
            return true;

        return ContainsText(row.Title, search)
            || ContainsText(row.Company, search)
            || ContainsText(row.NextAction, search)
            || ContainsText(row.Application.Notes, search);
    }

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

        var local = TimeZoneInfo.ConvertTime(
            value.Value,
            timeZone);

        var date = DateOnly.FromDateTime(local.DateTime);

        return (!from.HasValue || date >= from.Value)
            && (!to.HasValue || date <= to.Value);
    }

    private static IOrderedEnumerable<ApplicationListRow>
        ApplySorting(
            IEnumerable<ApplicationListRow> rows,
            ApplicationFilterModel filter)
    {
        var asc =
            filter.SortDirection == SortDirection.Ascending;

        return filter.SortColumn switch
        {
            ApplicationSortColumn.Title =>
                SortText(rows, x => x.Title, asc),

            ApplicationSortColumn.Company =>
                SortText(rows, x => x.Job.Company, asc),

            ApplicationSortColumn.Stage =>
                SortValue(rows, x => x.Stage, asc),

            ApplicationSortColumn.SavedStatus =>
                SortValue(rows, x => x.IsSaved, asc),

            ApplicationSortColumn.AppliedAt =>
                SortDate(rows, x => x.AppliedAt, asc),

            ApplicationSortColumn.InterviewDate =>
                SortDate(rows, x => x.InterviewDate, asc),

            ApplicationSortColumn.LastUpdatedAt =>
                SortValue(
                    rows,
                    x => x.Application.LastUpdatedAt,
                    asc),

            ApplicationSortColumn.NextAction =>
                SortText(rows, x => x.NextAction, asc),

            _ => rows.OrderByDescending(
                x => x.Application.LastUpdatedAt)
        };
    }

    private static IOrderedEnumerable<ApplicationListRow>
        SortText(
            IEnumerable<ApplicationListRow> rows,
            Func<ApplicationListRow, string?> selector,
            bool ascending)
    {
        var ordered = rows.OrderBy(
            x => string.IsNullOrWhiteSpace(selector(x)));

        return ascending
            ? ordered.ThenBy(
                selector,
                StringComparer.OrdinalIgnoreCase)

            : ordered.ThenByDescending(
                selector,
                StringComparer.OrdinalIgnoreCase);
    }

    private static IOrderedEnumerable<ApplicationListRow>
        SortValue<T>(
            IEnumerable<ApplicationListRow> rows,
            Func<ApplicationListRow, T> selector,
            bool ascending)
    {
        return ascending
            ? rows.OrderBy(selector)
            : rows.OrderByDescending(selector);
    }

    private static IOrderedEnumerable<ApplicationListRow>
        SortDate(
            IEnumerable<ApplicationListRow> rows,
            Func<ApplicationListRow, DateTimeOffset?> selector,
            bool ascending)
    {
        var ordered = rows.OrderBy(
            x => !selector(x).HasValue);

        return ascending
            ? ordered.ThenBy(selector)
            : ordered.ThenByDescending(selector);
    }
}