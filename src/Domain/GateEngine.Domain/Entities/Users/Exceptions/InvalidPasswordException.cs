using GateEngine.Domain.Exceptions;

namespace GateEngine.Domain.Entities.Users.Exceptions;

public sealed class InvalidPasswordException : DomainException
{

    public int RemainingAttempts { get; }

    public InvalidPasswordException(int remaining) : base("Invalid Password")
    {
        RemainingAttempts= remaining;   
    }


}
