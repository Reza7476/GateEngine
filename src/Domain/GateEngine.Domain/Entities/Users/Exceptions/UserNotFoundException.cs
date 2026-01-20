using GateEngine.Domain.Exceptions;

namespace GateEngine.Domain.Entities.Users.Exceptions;
public sealed class UserNotFoundException : NotFoundException
{
    public UserNotFoundException(string message) : base(message)
    {
    }
}
