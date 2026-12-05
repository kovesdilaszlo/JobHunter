using JobHunter.Presentation.Models;
using JobHunter.Presentation.Services;
using Xunit;

namespace JobHunter.Test.Presentation.Services;

public sealed class JobFilteringServiceTests
{
    private readonly JobFilteringService _service = new();

    private readonly Dictionary<Guid, ApplicationStage>
        _stages = new();

    [Fact]
    public void DefaultFilter_ExcludesArchivedAndIgnored()
    {
        var active = PresentationTestData.CreateJob();

        var archived = PresentationTestData.CreateJob(
            archived: true);

        var ignored = PresentationTestData.CreateJob(
            ignored: true);

        var result = Filter(
            new[] { active, archived, ignored });

        Assert.Single(result);
        Assert.Equal(active.Id, result[0].Id);
    }

    [Fact]
    public void IncludeArchivedAndIgnored_ReturnsAllJobs()
    {
        var jobs = new[]
        {
            PresentationTestData.CreateJob(),
            PresentationTestData.CreateJob(archived: true),
            PresentationTestData.CreateJob(ignored: true)
        };

        var result = Filter(
            jobs,
            new JobFilterModel
            {
                IncludeArchived = true,
                IncludeIgnored = true
            });

        Assert.Equal(3, result.Count);
    }

    [Theory]
    [InlineData(SavedFilter.All, 2)]
    [InlineData(SavedFilter.Saved, 1)]
    [InlineData(SavedFilter.NotSaved, 1)]
    public void SavedFilter_ReturnsCorrectJobs(
        SavedFilter savedFilter,
        int expectedCount)
    {
        var jobs = new[]
        {
            PresentationTestData.CreateJob(saved: true),
            PresentationTestData.CreateJob(saved: false)
        };

        var result = Filter(
            jobs,
            new JobFilterModel
            {
                SavedStatus = savedFilter
            });

        Assert.Equal(expectedCount, result.Count);

        if (savedFilter == SavedFilter.Saved)
            Assert.All(result, x => Assert.True(x.IsSaved));

        if (savedFilter == SavedFilter.NotSaved)
            Assert.All(result, x => Assert.False(x.IsSaved));
    }

    [Theory]
    [InlineData(ViewingFilter.All, 2)]
    [InlineData(ViewingFilter.Viewed, 1)]
    [InlineData(ViewingFilter.Unread, 1)]
    public void ViewingFilter_ReturnsCorrectJobs(
        ViewingFilter viewingFilter,
        int expectedCount)
    {
        var jobs = new[]
        {
            PresentationTestData.CreateJob(viewed: true),
            PresentationTestData.CreateJob(viewed: false)
        };

        var result = Filter(
            jobs,
            new JobFilterModel
            {
                ViewingStatus = viewingFilter
            });

        Assert.Equal(expectedCount, result.Count);

        if (viewingFilter == ViewingFilter.Viewed)
            Assert.All(result, x => Assert.True(x.IsViewed));

        if (viewingFilter == ViewingFilter.Unread)
            Assert.All(result, x => Assert.False(x.IsViewed));
    }

    [Fact]
    public void TitleFilter_IsCaseInsensitive()
    {
        var matching = PresentationTestData.CreateJob(
            title: "Junior C# Developer");

        var other = PresentationTestData.CreateJob(
            title: "Data Analyst");

        var result = Filter(
            new[] { matching, other },
            new JobFilterModel
            {
                Title = "  c# developer  "
            });

        Assert.Single(result);
        Assert.Equal(matching.Id, result[0].Id);
    }

    [Fact]
    public void CombinedFilters_UseAndLogic()
    {
        var matching = PresentationTestData.CreateJob(
            title: "Junior Developer",
            company: "Example Kft.",
            location: "Budapest",
            saved: true);

        var wrongCompany = PresentationTestData.CreateJob(
            company: "Other Company",
            saved: true);

        var notSaved = PresentationTestData.CreateJob(
            company: "Example Kft.",
            saved: false);

        var result = Filter(
            new[] { matching, wrongCompany, notSaved },
            new JobFilterModel
            {
                Title = "Junior",
                Company = "Example",
                Location = "Budapest",
                SavedStatus = SavedFilter.Saved
            });

        Assert.Single(result);
        Assert.Equal(matching.Id, result[0].Id);
    }

    [Fact]
    public void GlobalSearch_MatchesDescription()
    {
        var matching = PresentationTestData.CreateJob(
            description: "ASP.NET Core and PostgreSQL");

        var other = PresentationTestData.CreateJob(
            description: "Customer support");

        var result = Filter(
            new[] { matching, other },
            new JobFilterModel
            {
                SearchText = "PostgreSQL"
            });

        Assert.Single(result);
        Assert.Equal(matching.Id, result[0].Id);
    }

    [Fact]
    public void UnknownCompanyOnly_ReturnsMissingCompanies()
    {
        var missing = PresentationTestData.CreateJob(
            company: null);

        var known = PresentationTestData.CreateJob(
            company: "Example Kft.");

        var result = Filter(
            new[] { missing, known },
            new JobFilterModel
            {
                UnknownCompanyOnly = true
            });

        Assert.Single(result);
        Assert.Equal(missing.Id, result[0].Id);
    }

    [Fact]
    public void UnknownLocationOnly_ReturnsMissingLocations()
    {
        var missing = PresentationTestData.CreateJob(
            location: null);

        var known = PresentationTestData.CreateJob();

        var result = Filter(
            new[] { missing, known },
            new JobFilterModel
            {
                UnknownLocationOnly = true
            });

        Assert.Single(result);
        Assert.Equal(missing.Id, result[0].Id);
    }

    [Fact]
    public void SourceFilter_MatchesRequestedProvider()
    {
        var manual = PresentationTestData.CreateJob(
            sourceType: JobSourceType.Manual);

        var jooble = PresentationTestData.CreateJob(
            sourceType: JobSourceType.Jooble);

        var result = Filter(
            new[] { manual, jooble },
            new JobFilterModel
            {
                SourceType = JobSourceType.Manual
            });

        Assert.Single(result);
        Assert.Equal(manual.Id, result[0].Id);
    }

    [Fact]
    public void WorkArrangementFilter_ReturnsMatchingJobs()
    {
        var remote = PresentationTestData.CreateJob(
            arrangement: WorkArrangement.Remote);

        var hybrid = PresentationTestData.CreateJob(
            arrangement: WorkArrangement.Hybrid);

        var result = Filter(
            new[] { remote, hybrid },
            new JobFilterModel
            {
                WorkArrangement = WorkArrangement.Remote
            });

        Assert.Single(result);
        Assert.Equal(remote.Id, result[0].Id);
    }

    [Fact]
    public void StageFilter_UsesActualApplicationStage()
    {
        var first = PresentationTestData.CreateJob();
        var second = PresentationTestData.CreateJob();

        _stages[first.Id] =
            ApplicationStage.RejectedAfterInterview;

        _stages[second.Id] =
            ApplicationStage.RejectedBeforeInterview;

        var result = Filter(
            new[] { first, second },
            new JobFilterModel
            {
                ApplicationStage =
                    ApplicationStage.RejectedAfterInterview
            });

        Assert.Single(result);
        Assert.Equal(first.Id, result[0].Id);
    }

    [Fact]
    public void StageFilter_NoApplication_IsNotApplied()
    {
        var job = PresentationTestData.CreateJob();

        var result = Filter(
            new[] { job },
            new JobFilterModel
            {
                ApplicationStage = ApplicationStage.NotApplied
            });

        Assert.Single(result);
    }

    [Fact]
    public void DiscoveredDateRange_IncludesBothBoundaries()
    {
        var first = PresentationTestData.CreateJob(
            discoveredAt: new DateTimeOffset(
                2026, 12, 1, 0, 0, 0, TimeSpan.Zero));

        var last = PresentationTestData.CreateJob(
            discoveredAt: new DateTimeOffset(
                2026, 12, 3, 23, 59, 0, TimeSpan.Zero));

        var outside = PresentationTestData.CreateJob(
            discoveredAt: new DateTimeOffset(
                2026, 12, 4, 0, 0, 0, TimeSpan.Zero));

        var result = Filter(
            new[] { first, last, outside },
            new JobFilterModel
            {
                DiscoveredFrom = new DateOnly(2026, 12, 1),
                DiscoveredTo = new DateOnly(2026, 12, 3)
            });

        Assert.Equal(2, result.Count);

        Assert.Contains(result, x => x.Id == first.Id);
        Assert.Contains(result, x => x.Id == last.Id);
    }

    [Fact]
    public void DateFilter_UsesProvidedTimeZone()
    {
        var zone = TimeZoneInfo.CreateCustomTimeZone(
            "TestZone",
            TimeSpan.FromHours(1),
            "TestZone",
            "TestZone");

        var job = PresentationTestData.CreateJob(
            discoveredAt: new DateTimeOffset(
                2026, 12, 1, 23, 30, 0, TimeSpan.Zero));

        var result = _service.FilterAndSort(
            new[] { job },
            _stages,
            new JobFilterModel
            {
                DiscoveredFrom = new DateOnly(2026, 12, 2),
                DiscoveredTo = new DateOnly(2026, 12, 2)
            },
            zone);

        Assert.Single(result);
    }

    [Fact]
    public void LastViewedDateRange_ExcludesNeverViewedJobs()
    {
        var viewed = PresentationTestData.CreateJob(
            viewed: true,
            lastViewedAt: PresentationTestData.ReferenceDate);

        var neverViewed = PresentationTestData.CreateJob();

        var result = Filter(
            new[] { viewed, neverViewed },
            new JobFilterModel
            {
                LastViewedFrom = new DateOnly(2026, 12, 1)
            });

        Assert.Single(result);
        Assert.Equal(viewed.Id, result[0].Id);
    }

    [Fact]
    public void NeverViewedFilter_UsesViewingHistory()
    {
        var previouslyViewed =
            PresentationTestData.CreateJob(
                viewed: false,
                lastViewedAt: PresentationTestData.ReferenceDate);

        var neverViewed =
            PresentationTestData.CreateJob();

        var result = Filter(
            new[] { previouslyViewed, neverViewed },
            new JobFilterModel
            {
                NeverViewedOnly = true
            });

        Assert.Single(result);
        Assert.Equal(neverViewed.Id, result[0].Id);
    }

    [Theory]
    [InlineData(SortDirection.Ascending)]
    [InlineData(SortDirection.Descending)]
    public void CompanySort_AlwaysPlacesUnknownLast(
        SortDirection direction)
    {
        var alpha = PresentationTestData.CreateJob(
            company: "Alpha");

        var beta = PresentationTestData.CreateJob(
            company: "Beta");

        var unknown = PresentationTestData.CreateJob(
            company: null);

        var result = Filter(
            new[] { unknown, beta, alpha },
            new JobFilterModel
            {
                SortColumn = JobSortColumn.Company,
                SortDirection = direction
            });

        Assert.Equal(unknown.Id, result[2].Id);

        Assert.Equal(
            direction == SortDirection.Ascending
                ? alpha.Id
                : beta.Id,
            result[0].Id);
    }

    [Theory]
    [InlineData(SortDirection.Ascending)]
    [InlineData(SortDirection.Descending)]
    public void LastViewedSort_AlwaysPlacesNullLast(
        SortDirection direction)
    {
        var first = PresentationTestData.CreateJob(
            lastViewedAt: PresentationTestData.ReferenceDate);

        var second = PresentationTestData.CreateJob(
            lastViewedAt:
                PresentationTestData.ReferenceDate.AddDays(1));

        var missing = PresentationTestData.CreateJob();

        var result = Filter(
            new[] { missing, second, first },
            new JobFilterModel
            {
                SortColumn = JobSortColumn.LastViewedAt,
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
    public void Sorting_EqualValues_UsesDeterministicIdOrder()
    {
        var first = PresentationTestData.CreateJob();
        var second = PresentationTestData.CreateJob();

        var result = Filter(
            new[] { second, first },
            new JobFilterModel
            {
                SortColumn = JobSortColumn.Title
            });

        var expected = new[] { first.Id, second.Id }
            .OrderBy(x => x)
            .ToArray();

        Assert.Equal(
            expected,
            result.Select(x => x.Id).ToArray());
    }

    [Fact]
    public void InvalidDateRange_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            Filter(
                Array.Empty<JobModel>(),
                new JobFilterModel
                {
                    DiscoveredFrom = new DateOnly(2026, 12, 5),
                    DiscoveredTo = new DateOnly(2026, 12, 1)
                }));
    }

    [Fact]
    public void ToggleSort_SameColumn_ReversesDirection()
    {
        var filter = new JobFilterModel();

        filter.ToggleSort(JobSortColumn.Company);

        Assert.Equal(
            SortDirection.Ascending,
            filter.SortDirection);

        filter.ToggleSort(JobSortColumn.Company);

        Assert.Equal(
            SortDirection.Descending,
            filter.SortDirection);
    }

    [Fact]
    public void EmptyResult_ReturnsEmptyCollection()
    {
        var result = Filter(
            new[] { PresentationTestData.CreateJob() },
            new JobFilterModel
            {
                Title = "Nonexistent position"
            });

        Assert.Empty(result);
    }

    private IReadOnlyList<JobModel> Filter(
        IEnumerable<JobModel> jobs,
        JobFilterModel? filter = null)
    {
        return _service.FilterAndSort(
            jobs,
            _stages,
            filter ?? new JobFilterModel(),
            TimeZoneInfo.Utc);
    }
}