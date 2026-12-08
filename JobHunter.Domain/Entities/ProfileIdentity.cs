namespace JobHunter.Domain.Entities;

public sealed record ProfileIdentity(
    string FullName,
    string? Email = null,
    string? Phone = null,
    string? Location = null,
    string? Headline = null,
    string? Summary = null,
    string? PortfolioUrl = null,
    string? LinkedInUrl = null);
