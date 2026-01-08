using GateEngine.Domain.Entities.Users;
using GateEngine.Share.Interfaces;

namespace GateEngine.Application.Entities.UserRoles.Contracts;
public interface IUserRoleRepository : IRepository
{
    Task AddAsync(UserRole userRole);
    Task<bool> UserIsInRole(string userId, string roleId);
}
