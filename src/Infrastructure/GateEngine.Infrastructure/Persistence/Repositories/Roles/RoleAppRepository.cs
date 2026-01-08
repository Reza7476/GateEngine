using GateEngine.Application.Entities.Roles.Contracts;
using GateEngine.Domain.Entities.Roles;
using GateEngine.Infrastructure.Persistence.DatabaseContext;
using Microsoft.EntityFrameworkCore;

namespace GateEngine.Infrastructure.Persistence.Repositories.Roles;
public class RoleAppRepository : IRoleRepository
{

    private readonly DbSet<Role> _roles;

    public RoleAppRepository(AppDbContext context)
    {
        _roles = context.Set<Role>();
    }

    public async Task AddAsync(Role role)
    {
        await _roles.AddAsync(role);
    }

    public async Task<string?> GetIdByName(string name)
    {
        return await _roles
            .Where(_ => _.Role_Name == name)
            .Select(_ => _.Role_Id)
            .FirstOrDefaultAsync();
    }
}
