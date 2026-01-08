using GateEngine.Application.Entities.UserRoles.Contracts;
using GateEngine.Domain.Entities.Users;
using GateEngine.Infrastructure.Persistence.DatabaseContext;
using Microsoft.EntityFrameworkCore;

namespace GateEngine.Infrastructure.Persistence.Repositories.UserRoles;
public class UserRoleAppRepository : IUserRoleRepository
{
    private readonly DbSet<UserRole> _userRoles;

    public UserRoleAppRepository(AppDbContext context)
    {
        _userRoles = context.Set<UserRole>();    
    }

    public async Task AddAsync(UserRole userRole)
    {
        await _userRoles.AddAsync(userRole);
    }

    public async Task<bool> UserIsInRole(string userId, string roleId)
    {
        return await _userRoles.AnyAsync(_ => _.RoleId == roleId && _.UserId == userId);
    }
}
