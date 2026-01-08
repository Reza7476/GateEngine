using GateEngine.Domain.Entities.Users;
using GateEngine.Share.Interfaces;

namespace GateEngine.Application.Entities.Users.Contracts;
public interface IUserRepository : IRepository
{
    Task AddAsync(User user);
    Task<bool> IsExistByNationalId(string nationalId);
}
