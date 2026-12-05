
using JobHunter.Domain.Enums;

namespace JobHunter.Domain.Entities;

public class JobApplication
{
    private JobApplication()
    {
        // Required by EF Core.
    }

    public JobApplication(
        Guid jobPostingId,
        string? notes = null)
    {
        if (jobPostingId == Guid.Empty)
        {
            throw new ArgumentException(
                "Job posting ID is required.",
                nameof(jobPostingId));
        }

        Id = Guid.NewGuid();

        JobPostingId = jobPostingId;

        Stage = ApplicationStage.NotApplied;

        Notes = NormalizeOptional(notes, 10000);

        LastUpdatedAt = DateTimeOffset.UtcNow;
    }

    // Properties

    public Guid Id { get; private set; }

    public Guid JobPostingId { get; private set; }

    public ApplicationStage Stage
    {
        get;
        private set;
    }

    public DateTimeOffset? AppliedAt
    {
        get;
        private set;
    }

    public DateTimeOffset? ResponseReceivedAt
    {
        get;
        private set;
    }

    public DateTimeOffset? InterviewScheduledAt
    {
        get;
        private set;
    }

    public DateTimeOffset? InterviewCompletedAt
    {
        get;
        private set;
    }

    public string? Notes { get; private set; }

    public string? NextAction { get; private set; }

    public string? ContactName { get; private set; }

    public string? ContactEmail { get; private set; }

    public DateTimeOffset LastUpdatedAt
    {
        get;
        private set;
    }

    // Application lifecycle

    public ApplicationStatusHistory? ChangeStage(
        ApplicationStage stage,
        DateTimeOffset? eventAt = null,
        string? note = null)
    {
        if (!Enum.IsDefined(stage))
        {
            throw new ArgumentOutOfRangeException(
                nameof(stage));
        }

        var now = DateTimeOffset.UtcNow;

        eventAt = ValidateEventDate(
            eventAt,
            stage == ApplicationStage.InterviewScheduled,
            now);

        note = NormalizeOptional(note, 2000);

        var previousStage = Stage;

        // A date correction alone is not a stage transition.

        if (previousStage == stage)
        {
            ApplyEventDate(stage, eventAt);

            LastUpdatedAt = now;

            return null;
        }

        var history = new ApplicationStatusHistory(
            Id,
            previousStage,
            stage,
            now,
            eventAt,
            note);

        Stage = stage;

        ApplyEventDate(stage, eventAt);

        LastUpdatedAt = now;

        return history;
    }

    // Legacy application method

    public void MarkAsApplied(DateTimeOffset appliedAt)
    {
        var now = DateTimeOffset.UtcNow;

        if (appliedAt == default)
        {
            throw new ArgumentException(
                "Application date cannot be empty.",
                nameof(appliedAt));
        }

        if (appliedAt > now)
        {
            throw new ArgumentOutOfRangeException(
                nameof(appliedAt),
                "Application date cannot be in the future.");
        }

        AppliedAt = appliedAt.ToUniversalTime();

        LastUpdatedAt = now;
    }

    // Notes

    public void UpdateNotes(string? notes)
    {
        Notes = NormalizeOptional(notes, 10000);

        LastUpdatedAt = DateTimeOffset.UtcNow;
    }

    // Application details

    public void UpdateDetails(
        string? notes,
        string? nextAction,
        string? contactName,
        string? contactEmail)
    {
        var normalizedNotes =
            NormalizeOptional(notes, 10000);

        var normalizedAction =
            NormalizeOptional(nextAction, 1000);

        var normalizedName =
            NormalizeOptional(contactName, 200);

        var normalizedEmail =
            NormalizeOptional(contactEmail, 320);

        Notes = normalizedNotes;

        NextAction = normalizedAction;

        ContactName = normalizedName;

        ContactEmail = normalizedEmail;

        LastUpdatedAt = DateTimeOffset.UtcNow;
    }

    // Application dates

    public void UpdateDates(
        DateTimeOffset? appliedAt,
        DateTimeOffset? responseReceivedAt,
        DateTimeOffset? interviewScheduledAt,
        DateTimeOffset? interviewCompletedAt)
    {
        var now = DateTimeOffset.UtcNow;

        var applied =
            ValidateEventDate(
                appliedAt,
                false,
                now);

        var response =
            ValidateEventDate(
                responseReceivedAt,
                false,
                now);

        var scheduled =
            ValidateEventDate(
                interviewScheduledAt,
                true,
                now);

        var completed =
            ValidateEventDate(
                interviewCompletedAt,
                false,
                now);

        AppliedAt = applied;

        ResponseReceivedAt = response;

        InterviewScheduledAt = scheduled;

        InterviewCompletedAt = completed;

        LastUpdatedAt = now;
    }

    // Private helper methods

    private void ApplyEventDate(
        ApplicationStage stage,
        DateTimeOffset? eventAt)
    {
        if (!eventAt.HasValue)
        {
            return;
        }

        switch (stage)
        {
            case ApplicationStage.Applied:

                AppliedAt = eventAt;

                break;

            case ApplicationStage.ResponseReceived:

                ResponseReceivedAt = eventAt;

                break;

            case ApplicationStage.InterviewScheduled:

                InterviewScheduledAt = eventAt;

                break;

            case ApplicationStage.InterviewCompleted:

                InterviewCompletedAt = eventAt;

                break;
        }
    }

    private static DateTimeOffset? ValidateEventDate(
        DateTimeOffset? value,
        bool allowFuture,
        DateTimeOffset now)
    {
        if (!value.HasValue)
        {
            return null;
        }

        if (value.Value == default)
        {
            throw new ArgumentException(
                "Invalid event date.",
                nameof(value));
        }

        if (!allowFuture && value.Value > now)
        {
            throw new ArgumentException(
                "Event date cannot be in the future.",
                nameof(value));
        }

        return value.Value.ToUniversalTime();
    }

    private static string? NormalizeOptional(
        string? value,
        int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var normalized = value.Trim();

        if (normalized.Length > maxLength)
        {
            throw new ArgumentException(
                $"Value cannot exceed {maxLength} characters.");
        }

        return normalized;
    }
}
