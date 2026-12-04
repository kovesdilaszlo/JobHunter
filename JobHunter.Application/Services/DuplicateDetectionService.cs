
using System.Text.RegularExpressions;
using JobHunter.Application.DTOs;
using JobHunter.Application.Enums;
using JobHunter.Application.Interfaces;
using JobHunter.Domain.Utilities;

namespace JobHunter.Application.Services;

public sealed class DuplicateDetectionService
    : IDuplicateDetectionService
{
    private readonly IJobRepository _repository;

    public DuplicateDetectionService(
        IJobRepository repository)
    {
        _repository = repository
            ?? throw new ArgumentNullException(
                nameof(repository));
    }

    public async Task<DuplicateCheckResult> CheckAsync(
        DuplicateCheckRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!Enum.IsDefined(request.SourceType))
        {
            throw new ArgumentOutOfRangeException(
                nameof(request.SourceType));
        }

        var normalizedUrl =
            UrlNormalizer.Normalize(request.SourceUrl);

        var fingerprint =
            UrlNormalizer.CreateFingerprint(
                request.SourceUrl);

        var externalId =
            string.IsNullOrWhiteSpace(request.ExternalId)
                ? null
                : request.ExternalId.Trim();

        var jobs = await _repository.GetAllAsync(
            cancellationToken);

        // 1. Confirmed duplicate by provider and external ID.

        if (externalId is not null)
        {
            foreach (var job in jobs)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var match = job.Sources.Any(source =>
                    source.SourceType == request.SourceType &&
                    string.Equals(
                        source.ExternalId,
                        externalId,
                        StringComparison.Ordinal));

                if (match)
                {
                    return new DuplicateCheckResult(
                        DuplicateMatchType.ExternalId,
                        job.Id,
                        "Matching provider and external ID.");
                }
            }
        }

        // 2. Confirmed duplicate by normalized URL.

        foreach (var job in jobs)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var match = job.Sources.Any(source =>
                string.Equals(
                    source.UrlFingerprint,
                    fingerprint,
                    StringComparison.Ordinal) &&
                string.Equals(
                    source.NormalizedUrl,
                    normalizedUrl,
                    StringComparison.Ordinal));

            if (match)
            {
                return new DuplicateCheckResult(
                    DuplicateMatchType.NormalizedUrl,
                    job.Id,
                    "Matching normalized URL.");
            }
        }

        // 3. Possible duplicate by metadata.
        // Missing company or location cannot establish a match.

        if (!string.IsNullOrWhiteSpace(request.Title) &&
            !string.IsNullOrWhiteSpace(request.Company) &&
            !string.IsNullOrWhiteSpace(request.Location))
        {
            var title = NormalizeText(request.Title);

            var company = NormalizeText(request.Company);

            var location = NormalizeText(request.Location);

            foreach (var job in jobs)
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (string.IsNullOrWhiteSpace(job.Company) ||
                    string.IsNullOrWhiteSpace(job.Location))
                {
                    continue;
                }

                var match =
                    NormalizeText(job.Title) == title &&
                    NormalizeText(job.Company) == company &&
                    NormalizeText(job.Location) == location;

                if (match)
                {
                    return new DuplicateCheckResult(
                        DuplicateMatchType.PossibleMatch,
                        job.Id,
                        "Matching title, company and location.");
                }
            }
        }

        return new DuplicateCheckResult(
            DuplicateMatchType.None,
            null,
            "No duplicate was found.");
    }

    public static string NormalizeUrl(string url)
    {
        return UrlNormalizer.Normalize(url);
    }

    public static string NormalizeText(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        return Regex.Replace(
            value.Trim().ToLowerInvariant(),
            @"\s+",
            " ");
    }
}
