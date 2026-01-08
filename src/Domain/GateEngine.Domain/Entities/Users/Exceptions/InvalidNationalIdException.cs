using GateEngine.Domain.Exceptions;

namespace GateEngine.Domain.Entities.Users.Exceptions;
public sealed class InvalidNationalIdException : DomainException
{
    public InvalidNationalIdException(string message) : base(message)
    {
    }
}
