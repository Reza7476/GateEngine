using GateEngine.Application.Entities.Roles.Contracts.Dtos;
using GateEngine.Share.Interfaces;

namespace GateEngine.Application.Entities.Roles.Contracts;
public interface IRoleService : IService
{
    Task<string> Add(AddRoleDto dto);
}
