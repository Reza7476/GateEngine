using GateEngine.Application.Entities.Users.Contracts;
using GateEngine.Domain.Entities.Users;
using GateEngine.Infrastructure.Persistence.DatabaseContext;
using Microsoft.EntityFrameworkCore;

namespace GateEngine.Infrastructure.Persistence.Repositories.Users;
public class UserAppRepository : IUserRepository
{

    private readonly DbSet<User> _users;

    public UserAppRepository( AppDbContext context)
    {
        _users = context.Set<User>();
    }

    public async Task AddAsync(User user)
    {
        await _users.AddAsync(user);
    }

    public async Task<bool> IsExistByNationalId(string nationalId)
    {
        return await _users.AnyAsync(_=>_.User_NationalId==nationalId);
    }
}
