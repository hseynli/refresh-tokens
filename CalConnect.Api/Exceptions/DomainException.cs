namespace CalConnect.Api.Exceptions;

internal sealed class DomainException : Exception
{
    public DomainException(string message)
        : base(message)
    {
    }
}
