using static JobHunter.Presentation.Localization.UiText;
namespace JobHunter.Presentation.Models;

public sealed class ApplicationFilterModel
{
    public string SearchText { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Company { get; set; } = string.Empty;

    public string NextAction { get; set; } = string.Empty;

    public ApplicationStage? Stage { get; set; }

    public SavedFilter SavedStatus { get; set; } =
        SavedFilter.All;

    public bool UnknownCompanyOnly { get; set; }

    public bool UnknownAppliedDateOnly { get; set; }

    public bool UnknownInterviewDateOnly { get; set; }

    public bool EmptyNextActionOnly { get; set; }

    public DateOnly? AppliedFrom { get; set; }

    public DateOnly? AppliedTo { get; set; }

    public DateOnly? InterviewFrom { get; set; }

    public DateOnly? InterviewTo { get; set; }

    public ApplicationSortColumn SortColumn { get; set; } =
        ApplicationSortColumn.Default;

    public SortDirection SortDirection { get; set; } =
        SortDirection.Ascending;

    public void ToggleSort(ApplicationSortColumn column)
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

    public string GetSortIndicator(
        ApplicationSortColumn column)
    {
        if (SortColumn != column)
            return "↕";

        return SortDirection == SortDirection.Ascending
            ? "↑"
            : "↓";
    }

    public string? Validate()
    {
        if (AppliedFrom.HasValue &&
            AppliedTo.HasValue &&
            AppliedFrom.Value > AppliedTo.Value)
        {
            return L("Applied date range is invalid.");
        }

        if (InterviewFrom.HasValue &&
            InterviewTo.HasValue &&
            InterviewFrom.Value > InterviewTo.Value)
        {
            return L("Interview date range is invalid.");
        }

        if (UnknownAppliedDateOnly &&
            (AppliedFrom.HasValue || AppliedTo.HasValue))
        {
            return L("Unknown applied date cannot be combined with an applied date range.");
        }

        if (UnknownInterviewDateOnly &&
            (InterviewFrom.HasValue ||
             InterviewTo.HasValue))
        {
            return L("Unknown interview date cannot be combined with an interview date range.");
        }

        return null;
    }
}