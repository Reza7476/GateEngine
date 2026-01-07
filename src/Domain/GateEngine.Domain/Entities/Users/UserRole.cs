using GateEngine.Domain.Entities.Roles;

namespace GateEngine.Domain.Entities.Users;
public class UserRole
{
    public UserRole()
    {
        User = new User();
        Role = new Role();
    }
    public string UserId { get; set; } = default!;
    public string RoleId { get; set; } = default!;
    public User User { get; set; }
    public Role Role { get; set; }

}
