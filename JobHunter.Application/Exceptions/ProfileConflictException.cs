namespace JobHunter.Application.Exceptions;

public sealed class ProfileConflictException : Exception
{
    public ProfileConflictException(Exception? inner = null)
        : base("ProfileConflict", inner) { }
}
