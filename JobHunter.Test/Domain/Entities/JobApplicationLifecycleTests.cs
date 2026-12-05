
using JobHunter.Domain.Entities;
using JobHunter.Domain.Enums;
using Xunit;

namespace JobHunter.Test.Domain.Entities;

public sealed class JobApplicationLifecycleTests
{
    [Fact]
    public void Constructor_DefaultStage_IsNotApplied()
    {
        var application = CreateApplication();

        Assert.Equal(
            ApplicationStage.NotApplied,
            application.Stage);

        Assert.Null(application.AppliedAt);
        Assert.Null(application.ResponseReceivedAt);
        Assert.Null(application.InterviewScheduledAt);
        Assert.Null(application.InterviewCompletedAt);
    }

    [Fact]
    public void ChangeStage_Applied_CreatesHistory()
    {
        var application = CreateApplication();

        var eventAt = DateTimeOffset.UtcNow.AddDays(-1);

        var history = application.ChangeStage(
            ApplicationStage.Applied,
            eventAt,
            "CV submitted.");

        Assert.NotNull(history);

        Assert.Equal(
            ApplicationStage.Applied,
            application.Stage);

        Assert.Equal(
            ApplicationStage.NotApplied,
            history.FromStage);

        Assert.Equal(
            ApplicationStage.Applied,
            history.ToStage);

        Assert.Equal(application.Id, history.ApplicationId);

        Assert.Equal(eventAt, history.EventAt);

        Assert.Equal(eventAt, application.AppliedAt);

        Assert.Equal("CV submitted.", history.Note);
    }

    [Fact]
    public void ChangeStage_WithoutEventDate_DoesNotInventDate()
    {
        var application = CreateApplication();

        var history = application.ChangeStage(
            ApplicationStage.Applied);

        Assert.NotNull(history);

        Assert.Null(history.EventAt);

        Assert.Null(application.AppliedAt);
    }

    [Fact]
    public void ChangeStage_SameStage_DoesNotCreateHistory()
    {
        var application = CreateApplication();

        application.ChangeStage(
            ApplicationStage.Applied);

        var history = application.ChangeStage(
            ApplicationStage.Applied);

        Assert.Null(history);

        Assert.Equal(
            ApplicationStage.Applied,
            application.Stage);
    }

    [Fact]
    public void ChangeStage_SameStage_AllowsDateCorrection()
    {
        var application = CreateApplication();

        application.ChangeStage(
            ApplicationStage.Applied);

        var date = DateTimeOffset.UtcNow.AddDays(-2);

        var history = application.ChangeStage(
            ApplicationStage.Applied,
            date);

        Assert.Null(history);

        Assert.Equal(date, application.AppliedAt);
    }

    [Fact]
    public void ChangeStage_ResponseReceived_SetsResponseDate()
    {
        var application = CreateApplication();

        var date = DateTimeOffset.UtcNow.AddHours(-2);

        application.ChangeStage(
            ApplicationStage.ResponseReceived,
            date);

        Assert.Equal(
            ApplicationStage.ResponseReceived,
            application.Stage);

        Assert.Equal(
            date,
            application.ResponseReceivedAt);
    }

    [Fact]
    public void ChangeStage_InterviewScheduled_AllowsFutureDate()
    {
        var application = CreateApplication();

        var date = DateTimeOffset.UtcNow.AddDays(3);

        application.ChangeStage(
            ApplicationStage.InterviewScheduled,
            date);

        Assert.Equal(
            date,
            application.InterviewScheduledAt);
    }

    [Fact]
    public void ChangeStage_InterviewCompleted_SetsCompletedDate()
    {
        var application = CreateApplication();

        var date = DateTimeOffset.UtcNow.AddHours(-1);

        application.ChangeStage(
            ApplicationStage.InterviewCompleted,
            date);

        Assert.Equal(
            date,
            application.InterviewCompletedAt);
    }

    [Theory]
    [InlineData(ApplicationStage.Applied)]
    [InlineData(ApplicationStage.ResponseReceived)]
    [InlineData(ApplicationStage.InterviewCompleted)]
    [InlineData(ApplicationStage.RejectedAfterInterview)]
    public void ChangeStage_CompletedEventWithFutureDate_Throws(
        ApplicationStage stage)
    {
        var application = CreateApplication();

        Assert.Throws<ArgumentException>(() =>
            application.ChangeStage(
                stage,
                DateTimeOffset.UtcNow.AddDays(1)));

        Assert.Equal(
            ApplicationStage.NotApplied,
            application.Stage);
    }

    [Theory]
    [InlineData(ApplicationStage.RejectedBeforeInterview)]
    [InlineData(ApplicationStage.RejectedAfterInterview)]
    public void ChangeStage_Rejection_PreservesExactReason(
        ApplicationStage stage)
    {
        var application = CreateApplication();

        application.ChangeStage(
            ApplicationStage.Applied);

        var history = application.ChangeStage(stage);

        Assert.NotNull(history);

        Assert.Equal(stage, application.Stage);
        Assert.Equal(stage, history.ToStage);
    }

    [Fact]
    public void ChangeStage_AllowsSkippedStages()
    {
        var application = CreateApplication();

        application.ChangeStage(
            ApplicationStage.OfferReceived);

        Assert.Equal(
            ApplicationStage.OfferReceived,
            application.Stage);
    }

    [Fact]
    public void ChangeStage_AllowsCorrections()
    {
        var application = CreateApplication();

        application.ChangeStage(
            ApplicationStage.RejectedAfterInterview);

        var history = application.ChangeStage(
            ApplicationStage.InterviewCompleted,
            note: "Corrected incorrect stage.");

        Assert.NotNull(history);

        Assert.Equal(
            ApplicationStage.RejectedAfterInterview,
            history.FromStage);

        Assert.Equal(
            ApplicationStage.InterviewCompleted,
            history.ToStage);
    }

    [Fact]
    public void ChangeStage_InvalidStage_Throws()
    {
        var application = CreateApplication();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            application.ChangeStage(
                (ApplicationStage)999));

        Assert.Equal(
            ApplicationStage.NotApplied,
            application.Stage);
    }

    [Fact]
    public void UpdateDetails_StoresNormalizedValues()
    {
        var application = CreateApplication();

        application.UpdateDetails(
            "  Interview preparation  ",
            "  Prepare SQL questions  ",
            "  Example Recruiter  ",
            "  recruiter@example.com  ");

        Assert.Equal(
            "Interview preparation",
            application.Notes);

        Assert.Equal(
            "Prepare SQL questions",
            application.NextAction);

        Assert.Equal(
            "Example Recruiter",
            application.ContactName);

        Assert.Equal(
            "recruiter@example.com",
            application.ContactEmail);
    }

    [Fact]
    public void UpdateDetails_EmptyValues_StoreNull()
    {
        var application = CreateApplication();

        application.UpdateDetails(
            " ",
            "",
            null,
            " ");

        Assert.Null(application.Notes);
        Assert.Null(application.NextAction);
        Assert.Null(application.ContactName);
        Assert.Null(application.ContactEmail);
    }

    [Fact]
    public void UpdateDetails_InvalidLength_DoesNotPartiallyUpdate()
    {
        var application = CreateApplication();

        application.UpdateDetails(
            "Original notes",
            null,
            null,
            null);

        Assert.Throws<ArgumentException>(() =>
            application.UpdateDetails(
                "Updated notes",
                new string('x', 1001),
                null,
                null));

        Assert.Equal(
            "Original notes",
            application.Notes);
    }

    [Fact]
    public void UpdateDates_AllowsClearingIncorrectDates()
    {
        var application = CreateApplication();

        application.ChangeStage(
            ApplicationStage.Applied,
            DateTimeOffset.UtcNow.AddDays(-1));

        application.UpdateDates(
            null,
            null,
            null,
            null);

        Assert.Null(application.AppliedAt);

        Assert.Equal(
            ApplicationStage.Applied,
            application.Stage);
    }

    [Fact]
    public void UpdateDates_InvalidFutureDate_DoesNotChangeOtherDates()
    {
        var application = CreateApplication();

        Assert.Throws<ArgumentException>(() =>
            application.UpdateDates(
                DateTimeOffset.UtcNow.AddDays(-1),
                DateTimeOffset.UtcNow.AddDays(1),
                null,
                null));

        Assert.Null(application.AppliedAt);
        Assert.Null(application.ResponseReceivedAt);
    }

    private static JobApplication CreateApplication()
    {
        return new JobApplication(Guid.NewGuid());
    }
}
