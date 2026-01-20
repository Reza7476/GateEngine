using GateEngine.Application.UseCases.Users.Contracts.Dtos;
using GateEngine.Domain.Entities.Users;
using GateEngine.Share.Interfaces;

namespace GateEngine.Application.Entities.Users.Contracts;
public interface IUserRepository : IRepository
{
    Task AddAsync(User user);
    Task<User?> GetByNationalId(string userName);
    Task<GetUserInfoForLoginDto> GetUserInfoForLoginByNationalId(string userName);
    Task<bool> IsExistByNationalId(string nationalId);
}
