namespace TaskPulse.Application.Common.Exceptions;

public class IdentityOperationException : Exception
{
    public IEnumerable<string> Errors { get; }

    public IdentityOperationException(IEnumerable<string> errors)
        : base("Identity operation failed: " + string.Join("; ", errors))
    {
        Errors = errors;
    }
}
