using GateEngine.Domain.Exceptions;

namespace GateEngine.Domain.Entities.Users.Exceptions;
public sealed class AccountLockedException : DomainException
{
    public DateTime  LockUnit { get; }

    public AccountLockedException(DateTime lockedUntil) : base("Account is locked")
    {
        LockUnit = lockedUntil; 
    }
}
