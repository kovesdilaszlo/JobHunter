
namespace JobHunter.Application.Exceptions;

public sealed class ApplicationAlreadyExistsException
    : Exception
{
    public ApplicationAlreadyExistsException(Guid jobPostingId)
        : base("An application already exists for this job posting.")
    {
        JobPostingId = jobPostingId;
    }

    public Guid JobPostingId { get; }
}
