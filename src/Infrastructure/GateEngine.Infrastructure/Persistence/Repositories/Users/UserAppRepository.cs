using GateEngine.Application.Entities.Users.Contracts;
using GateEngine.Application.UseCases.Users.Contracts.Dtos;
using GateEngine.Domain.Entities.Roles;
using GateEngine.Domain.Entities.Users;
using GateEngine.Infrastructure.Persistence.DatabaseContext;
using Microsoft.EntityFrameworkCore;

namespace GateEngine.Infrastructure.Persistence.Repositories.Users;
public class UserAppRepository : IUserRepository
{

    private readonly DbSet<User> _users;
    private readonly DbSet<UserRole> _userRoles;
    private readonly DbSet<Role> _roles;



    public UserAppRepository(AppDbContext context)
    {
        _users = context.Set<User>();
        _userRoles = context.Set<UserRole>();
        _roles = context.Set<Role>();
    }

    public async Task AddAsync(User user)
    {
        await _users.AddAsync(user);
    }

    public async Task<User?> GetByNationalId(string nationalId)
    {
        return await _users.Where(_ => _.User_NationalId == nationalId).FirstOrDefaultAsync();
    }

    public async Task<GetUserInfoForLoginDto> GetUserInfoForLoginByNationalId(string userName)
    {
        var query = await (from user in _users
                           join userRole in _userRoles
                           on user.User_Id equals userRole.UserId
                           join role in _roles
                           on userRole.RoleId equals role.Role_Id
                           where user.User_NationalId == userName
                           select new GetUserInfoForLoginDto()
                           {
                               Email = user.User_Email,
                               Id = user.User_Id,
                               Mobile = user.User_Mobile,
                               Roles = new List<string> { role.Role_Name }
                           }).FirstAsync();
        return query;
    }

    public async Task<bool> IsExistByNationalId(string nationalId)
    {
        return await _users.AnyAsync(_ => _.User_NationalId == nationalId);
    }
}
