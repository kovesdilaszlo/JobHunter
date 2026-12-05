using JobHunter.Presentation.Models;
using JobHunter.Presentation.Services;
using Xunit;

namespace JobHunter.Test.Presentation.Services;

public sealed class ApplicationFilteringServiceTests
{
    private readonly ApplicationFilteringService
        _service = new();

    [Fact]
    public void BuildRows_CombinesJobAndApplication()
    {
        var job = PresentationTestData.CreateJob(
            saved: true);

        var application =
            PresentationTestData.CreateApplication(
                job,
                ApplicationStage.InterviewScheduled);

        var result = _service.BuildRows(
            new[] { job },
            new[] { application });

        Assert.Single(result);

        Assert.Equal(job.Id, result[0].JobPostingId);
        Assert.Equal(application.Id, result[0].Id);

        Assert.True(result[0].IsSaved);

        Assert.Equal(
            ApplicationStage.InterviewScheduled,
            result[0].Stage);
    }

    [Fact]
    public void BuildRows_PreservesArchivedApplications()
    {
        var job = PresentationTestData.CreateJob(
            archived: true);

        var application =
            PresentationTestData.CreateApplication(job);

        var result = _service.BuildRows(
            new[] { job },
            new[] { application });

        Assert.Single(result);
        Assert.True(result[0].Job.IsArchived);
    }

    [Fact]
    public void BuildRows_PreservesIgnoredApplications()
    {
        var job = PresentationTestData.CreateJob(
            ignored: true);

        var application =
            PresentationTestData.CreateApplication(job);

        var result = _service.BuildRows(
            new[] { job },
            new[] { application });

        Assert.Single(result);
        Assert.True(result[0].Job.IsIgnored);
    }

    [Fact]
    public void BuildRows_MissingJob_Throws()
    {
        var job = PresentationTestData.CreateJob();

        var application =
            PresentationTestData.CreateApplication(job);

        Assert.Throws<InvalidOperationException>(() =>
            _service.BuildRows(
                Array.Empty<JobModel>(),
                new[] { application }));
    }

    [Theory]
    [InlineData(SavedFilter.All, 2)]
    [InlineData(SavedFilter.Saved, 1)]
    [InlineData(SavedFilter.NotSaved, 1)]
    public void SavedFilter_ReturnsCorrectApplications(
        SavedFilter savedFilter,
        int expectedCount)
    {
        var rows = new[]
        {
            PresentationTestData.CreateRow(saved: true),
            PresentationTestData.CreateRow(saved: false)
        };

        var result = Filter(
            rows,
            new ApplicationFilterModel
            {
                SavedStatus = savedFilter
            });

        Assert.Equal(expectedCount, result.Count);

        if (savedFilter == SavedFilter.Saved)
            Assert.All(result, x => Assert.True(x.IsSaved));

        if (savedFilter == SavedFilter.NotSaved)
            Assert.All(result, x => Assert.False(x.IsSaved));
    }

    [Fact]
    public void StageFilter_DistinguishesRejectionStages()
    {
        var before = PresentationTestData.CreateRow(
            stage: ApplicationStage.RejectedBeforeInterview);

        var after = PresentationTestData.CreateRow(
            stage: ApplicationStage.RejectedAfterInterview);

        var result = Filter(
            new[] { before, after },
            new ApplicationFilterModel
            {
                Stage =
                    ApplicationStage.RejectedAfterInterview
            });

        Assert.Single(result);
        Assert.Equal(after.Id, result[0].Id);
    }

    [Fact]
    public void CombinedFilters_UseAndLogic()
    {
        var matching = PresentationTestData.CreateRow(
            company: "Example Kft.",
            saved: true,
            stage: ApplicationStage.Applied);

        var rejected = PresentationTestData.CreateRow(
            company: "Example Kft.",
            saved: true,
            stage: ApplicationStage.RejectedUnknown);

        var other = PresentationTestData.CreateRow(
            company: "Other Company",
            saved: true,
            stage: ApplicationStage.Applied);

        var result = Filter(
            new[] { matching, rejected, other },
            new ApplicationFilterModel
            {
                Company = "Example",
                SavedStatus = SavedFilter.Saved,
                Stage = ApplicationStage.Applied
            });

        Assert.Single(result);
        Assert.Equal(matching.Id, result[0].Id);
    }

    [Fact]
    public void TitleFilter_IsCaseInsensitive()
    {
        var first = PresentationTestData.CreateRow(
            title: "Junior C# Developer");

        var second = PresentationTestData.CreateRow(
            title: "Data Analyst");

        var result = Filter(
            new[] { first, second },
            new ApplicationFilterModel
            {
                Title = "c# developer"
            });

        Assert.Single(result);
        Assert.Equal(first.Id, result[0].Id);
    }

    [Fact]
    public void NextActionFilter_MatchesText()
    {
        var first = PresentationTestData.CreateRow(
            nextAction: "Prepare SQL interview");

        var second = PresentationTestData.CreateRow(
            nextAction: "Send CV");

        var result = Filter(
            new[] { first, second },
            new ApplicationFilterModel
            {
                NextAction = "sql"
            });

        Assert.Single(result);
        Assert.Equal(first.Id, result[0].Id);
    }

    [Fact]
    public void EmptyNextActionFilter_ReturnsMissingValues()
    {
        var missing = PresentationTestData.CreateRow(
            nextAction: null);

        var known = PresentationTestData.CreateRow(
            nextAction: "Prepare CV");

        var result = Filter(
            new[] { missing, known },
            new ApplicationFilterModel
            {
                EmptyNextActionOnly = true
            });

        Assert.Single(result);
        Assert.Equal(missing.Id, result[0].Id);
    }

    [Fact]
    public void UnknownCompanyFilter_ReturnsMissingCompanies()
    {
        var missing = PresentationTestData.CreateRow(
            company: null);

        var known = PresentationTestData.CreateRow();

        var result = Filter(
            new[] { missing, known },
            new ApplicationFilterModel
            {
                UnknownCompanyOnly = true
            });

        Assert.Single(result);
        Assert.Equal(missing.Id, result[0].Id);
    }

    [Fact]
    public void AppliedDateRange_ExcludesUnknownDates()
    {
        var dated = PresentationTestData.CreateRow(
            appliedAt: PresentationTestData.ReferenceDate);

        var missing = PresentationTestData.CreateRow();

        var result = Filter(
            new[] { dated, missing },
            new ApplicationFilterModel
            {
                AppliedFrom = new DateOnly(2026, 12, 1),
                AppliedTo = new DateOnly(2026, 12, 1)
            });

        Assert.Single(result);
        Assert.Equal(dated.Id, result[0].Id);
    }

    [Fact]
    public void InterviewDateRange_IncludesMatchingDates()
    {
        var matching = PresentationTestData.CreateRow(
            interviewDate:
                PresentationTestData.ReferenceDate.AddDays(3));

        var outside = PresentationTestData.CreateRow(
            interviewDate:
                PresentationTestData.ReferenceDate.AddDays(10));

        var result = Filter(
            new[] { matching, outside },
            new ApplicationFilterModel
            {
                InterviewFrom = new DateOnly(2026, 12, 4),
                InterviewTo = new DateOnly(2026, 12, 5)
            });

        Assert.Single(result);
        Assert.Equal(matching.Id, result[0].Id);
    }

    [Fact]
    public void UnknownAppliedDateFilter_ReturnsMissingDates()
    {
        var known = PresentationTestData.CreateRow(
            appliedAt: PresentationTestData.ReferenceDate);

        var unknown = PresentationTestData.CreateRow();

        var result = Filter(
            new[] { known, unknown },
            new ApplicationFilterModel
            {
                UnknownAppliedDateOnly = true
            });

        Assert.Single(result);
        Assert.Equal(unknown.Id, result[0].Id);
    }

    [Fact]
    public void UnknownInterviewDateFilter_ReturnsMissingDates()
    {
        var known = PresentationTestData.CreateRow(
            interviewDate: PresentationTestData.ReferenceDate);

        var unknown = PresentationTestData.CreateRow();

        var result = Filter(
            new[] { known, unknown },
            new ApplicationFilterModel
            {
                UnknownInterviewDateOnly = true
            });

        Assert.Single(result);
        Assert.Equal(unknown.Id, result[0].Id);
    }

    [Theory]
    [InlineData(SortDirection.Ascending)]
    [InlineData(SortDirection.Descending)]
    public void CompanySort_PlacesMissingCompaniesLast(
        SortDirection direction)
    {
        var alpha = PresentationTestData.CreateRow(
            company: "Alpha");

        var beta = PresentationTestData.CreateRow(
            company: "Beta");

        var missing = PresentationTestData.CreateRow(
            company: null);

        var result = Filter(
            new[] { missing, beta, alpha },
            new ApplicationFilterModel
            {
                SortColumn = ApplicationSortColumn.Company,
                SortDirection = direction
            });

        Assert.Equal(missing.Id, result[2].Id);

        Assert.Equal(
            direction == SortDirection.Ascending
                ? alpha.Id
                : beta.Id,
            result[0].Id);
    }

    [Theory]
    [InlineData(SortDirection.Ascending)]
    [InlineData(SortDirection.Descending)]
    public void AppliedDateSort_PlacesMissingDatesLast(
        SortDirection direction)
    {
        var first = PresentationTestData.CreateRow(
            appliedAt: PresentationTestData.ReferenceDate);

        var second = PresentationTestData.CreateRow(
            appliedAt:
                PresentationTestData.ReferenceDate.AddDays(1));

        var missing = PresentationTestData.CreateRow();

        var result = Filter(
            new[] { missing, second, first },
            new ApplicationFilterModel
            {
                SortColumn = ApplicationSortColumn.AppliedAt,
                SortDirection = direction
            });

        Assert.Equal(missing.Id, result[2].Id);

        Assert.Equal(
            direction == SortDirection.Ascending
                ? first.Id
                : second.Id,
            result[0].Id);
    }

    [Fact]
    public void NextActionSort_Ascending_PlacesNullLast()
    {
        var first = PresentationTestData.CreateRow(
            nextAction: "Apply");

        var second = PresentationTestData.CreateRow(
            nextAction: "Prepare interview");

        var missing = PresentationTestData.CreateRow();

        var result = Filter(
            new[] { second, missing, first },
            new ApplicationFilterModel
            {
                SortColumn = ApplicationSortColumn.NextAction
            });

        Assert.Equal(first.Id, result[0].Id);
        Assert.Equal(second.Id, result[1].Id);
        Assert.Equal(missing.Id, result[2].Id);
    }

    [Fact]
    public void DefaultSort_UsesLatestUpdateFirst()
    {
        var older = PresentationTestData.CreateRow(
            updatedAt: PresentationTestData.ReferenceDate);

        var newer = PresentationTestData.CreateRow(
            updatedAt:
                PresentationTestData.ReferenceDate.AddDays(1));

        var result = Filter(new[] { older, newer });

        Assert.Equal(newer.Id, result[0].Id);
    }

    [Fact]
    public void InvalidAppliedRange_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            Filter(
                Array.Empty<ApplicationListRow>(),
                new ApplicationFilterModel
                {
                    AppliedFrom = new DateOnly(2026, 12, 5),
                    AppliedTo = new DateOnly(2026, 12, 1)
                }));
    }

    [Fact]
    public void ConflictingUnknownDateFilter_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            Filter(
                Array.Empty<ApplicationListRow>(),
                new ApplicationFilterModel
                {
                    UnknownAppliedDateOnly = true,
                    AppliedFrom = new DateOnly(2026, 12, 1)
                }));
    }

    [Fact]
    public void ToggleSort_ChangesDirection()
    {
        var filter = new ApplicationFilterModel();

        filter.ToggleSort(ApplicationSortColumn.Company);

        Assert.Equal(
            SortDirection.Ascending,
            filter.SortDirection);

        filter.ToggleSort(ApplicationSortColumn.Company);

        Assert.Equal(
            SortDirection.Descending,
            filter.SortDirection);
    }

    [Fact]
    public void EmptyResult_ReturnsEmptyCollection()
    {
        var result = Filter(
            new[] { PresentationTestData.CreateRow() },
            new ApplicationFilterModel
            {
                Company = "Nonexistent Company"
            });

        Assert.Empty(result);
    }

    private IReadOnlyList<ApplicationListRow> Filter(
        IEnumerable<ApplicationListRow> rows,
        ApplicationFilterModel? filter = null)
    {
        return _service.FilterAndSort(
            rows,
            filter ?? new ApplicationFilterModel(),
            TimeZoneInfo.Utc);
    }
}