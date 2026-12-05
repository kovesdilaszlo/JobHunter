
using JobHunter.Application.Services;
using JobHunter.Domain.Enums;
using Xunit;

namespace JobHunter.Test.Application.Services;

public sealed class ApplicationStageMapperTests
{
    [Theory]
    [InlineData(ApplicationStatus.New,
        ApplicationStage.NotApplied)]
    [InlineData(ApplicationStatus.Saved,
        ApplicationStage.NotApplied)]
    [InlineData(ApplicationStatus.Applied,
        ApplicationStage.Applied)]
    [InlineData(ApplicationStatus.Interview,
        ApplicationStage.InterviewUnknown)]
    [InlineData(ApplicationStatus.Rejected,
        ApplicationStage.RejectedUnknown)]
    [InlineData(ApplicationStatus.OfferReceived,
        ApplicationStage.OfferReceived)]
    public void FromLegacy_MapsWithoutInventingDetails(
        ApplicationStatus status,
        ApplicationStage expected)
    {
        Assert.Equal(
            expected,
            ApplicationStageMapper.FromLegacy(status));
    }

    [Theory]
    [InlineData(ApplicationStage.NotApplied,
        ApplicationStatus.New)]
    [InlineData(ApplicationStage.Applied,
        ApplicationStatus.Applied)]
    [InlineData(ApplicationStage.ResponseReceived,
        ApplicationStatus.Applied)]
    [InlineData(ApplicationStage.Screening,
        ApplicationStatus.Applied)]
    [InlineData(ApplicationStage.InterviewScheduled,
        ApplicationStatus.Interview)]
    [InlineData(ApplicationStage.InterviewCompleted,
        ApplicationStatus.Interview)]
    [InlineData(ApplicationStage.TechnicalAssessment,
        ApplicationStatus.Interview)]
    [InlineData(ApplicationStage.RejectedBeforeInterview,
        ApplicationStatus.Rejected)]
    [InlineData(ApplicationStage.RejectedAfterInterview,
        ApplicationStatus.Rejected)]
    [InlineData(ApplicationStage.OfferReceived,
        ApplicationStatus.OfferReceived)]
    [InlineData(ApplicationStage.OfferAccepted,
        ApplicationStatus.OfferReceived)]
    [InlineData(ApplicationStage.OfferDeclined,
        ApplicationStatus.Rejected)]
    [InlineData(ApplicationStage.Withdrawn,
        ApplicationStatus.Rejected)]
    [InlineData(ApplicationStage.NoResponse,
        ApplicationStatus.Applied)]
    [InlineData(ApplicationStage.RejectedUnknown,
        ApplicationStatus.Rejected)]
    [InlineData(ApplicationStage.InterviewUnknown,
        ApplicationStatus.Interview)]
    public void ToLegacy_MapsAllKnownStages(
        ApplicationStage stage,
        ApplicationStatus expected)
    {
        Assert.Equal(
            expected,
            ApplicationStageMapper.ToLegacy(stage));
    }

    [Fact]
    public void FromLegacy_InvalidStatus_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ApplicationStageMapper.FromLegacy(
                (ApplicationStatus)999));
    }

    [Fact]
    public void ToLegacy_InvalidStage_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ApplicationStageMapper.ToLegacy(
                (ApplicationStage)999));
    }
}
