using GateEngine.Application.Entities.UserRoles.Contracts.Dtos;
using GateEngine.Share.Interfaces;

namespace GateEngine.Application.Entities.UserRoles.Contracts;
public interface IUserRoleService : IService
{
    Task Add(AddUserRoleDto dto);
}
