using GateEngine.Application.Entities.Users.Contracts.Dtos;
using GateEngine.Share.Interfaces;

namespace GateEngine.Application.Entities.Users.Contracts;
public interface IUserService : IService
{
    Task<string?> CreateInitialAdminAsync(AddUserDto dto);
}
