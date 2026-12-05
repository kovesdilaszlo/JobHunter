using static JobHunter.Presentation.Localization.UiText;
namespace JobHunter.Presentation.Models;

public sealed class JobFilterModel
{
    // Global search

    public string SearchText { get; set; } = string.Empty;

    // Column filters

    public string Title { get; set; } = string.Empty;

    public string Company { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public WorkArrangement? WorkArrangement { get; set; }

    public JobSourceType? SourceType { get; set; }

    public ApplicationStage? ApplicationStage { get; set; }

    // Interaction filters

    public SavedFilter SavedStatus { get; set; } =
        SavedFilter.All;

    public ViewingFilter ViewingStatus { get; set; } =
        ViewingFilter.All;

    public bool UnknownCompanyOnly { get; set; }

    public bool UnknownLocationOnly { get; set; }

    public bool NeverViewedOnly { get; set; }

    public bool IncludeIgnored { get; set; }

    public bool IncludeArchived { get; set; }

    // Date filters

    public DateOnly? DiscoveredFrom { get; set; }

    public DateOnly? DiscoveredTo { get; set; }

    public DateOnly? LastViewedFrom { get; set; }

    public DateOnly? LastViewedTo { get; set; }

    // Sorting

    public JobSortColumn SortColumn { get; set; } =
        JobSortColumn.Default;

    public SortDirection SortDirection { get; set; } =
        SortDirection.Ascending;

    public void ToggleSort(JobSortColumn column)
    {
        if (SortColumn == column)
        {
            SortDirection =
                SortDirection == SortDirection.Ascending
                    ? SortDirection.Descending
                    : SortDirection.Ascending;

            return;
        }

        SortColumn = column;
        SortDirection = SortDirection.Ascending;
    }

    public string GetSortIndicator(JobSortColumn column)
    {
        if (SortColumn != column)
            return "↕";

        return SortDirection == SortDirection.Ascending
            ? "↑"
            : "↓";
    }

    public string? Validate()
    {
        if (DiscoveredFrom.HasValue &&
            DiscoveredTo.HasValue &&
            DiscoveredFrom.Value > DiscoveredTo.Value)
        {
            return L("Discovered date range is invalid.");
        }

        if (LastViewedFrom.HasValue &&
            LastViewedTo.HasValue &&
            LastViewedFrom.Value > LastViewedTo.Value)
        {
            return L("Last viewed date range is invalid.");
        }

        if (NeverViewedOnly &&
            (LastViewedFrom.HasValue ||
             LastViewedTo.HasValue))
        {
            return L("Never viewed cannot be combined with a last viewed date range.");
        }

        return null;
    }
}