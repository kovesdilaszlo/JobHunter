
using JobHunter.Domain.Enums;

namespace JobHunter.Application.DTOs;

public sealed record UpdateJobDetailsRequest(
    string Title,
    string? Company,
    string? Location,
    string Description,
    WorkArrangement WorkArrangement);
