using GateEngine.Domain.Entities.Roles;
using GateEngine.Share.Interfaces;

namespace GateEngine.Application.Entities.Roles.Contracts;
public interface IRoleRepository : IRepository
{
    Task AddAsync(Role role);
    Task<string?> GetIdByName(string name);
}
