
using JobHunter.Domain.Enums;

namespace JobHunter.Domain.Entities;

public sealed class ApplicationStatusHistory
{
    private ApplicationStatusHistory()
    {
        // Required by EF Core.
    }

    internal ApplicationStatusHistory(
        Guid applicationId,
        ApplicationStage? fromStage,
        ApplicationStage toStage,
        DateTimeOffset changedAt,
        DateTimeOffset? eventAt,
        string? note)
    {
        if (applicationId == Guid.Empty)
        {
            throw new ArgumentException(
                "Application ID is required.",
                nameof(applicationId));
        }

        if (!Enum.IsDefined(toStage))
        {
            throw new ArgumentOutOfRangeException(
                nameof(toStage));
        }

        if (fromStage.HasValue &&
            !Enum.IsDefined(fromStage.Value))
        {
            throw new ArgumentOutOfRangeException(
                nameof(fromStage));
        }

        if (note?.Length > 2000)
        {
            throw new ArgumentException(
                "History note cannot exceed 2000 characters.",
                nameof(note));
        }

        Id = Guid.NewGuid();

        ApplicationId = applicationId;

        FromStage = fromStage;

        ToStage = toStage;

        ChangedAt = changedAt.ToUniversalTime();

        EventAt = eventAt?.ToUniversalTime();

        Note = string.IsNullOrWhiteSpace(note)
            ? null
            : note.Trim();
    }

    public Guid Id { get; private set; }

    public Guid ApplicationId { get; private set; }

    public ApplicationStage? FromStage
    {
        get;
        private set;
    }

    public ApplicationStage ToStage
    {
        get;
        private set;
    }

    public DateTimeOffset ChangedAt
    {
        get;
        private set;
    }

    public DateTimeOffset? EventAt
    {
        get;
        private set;
    }

    public string? Note
    {
        get;
        private set;
    }
}
