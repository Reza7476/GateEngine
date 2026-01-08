using GateEngine.Domain.Entities.Roles;

namespace GateEngine.Domain.Entities.Users;
public class UserRole
{
    
    public string UserId { get; set; } = default!;
    public string RoleId { get; set; } = default!;
    public User User { get; set; }=default!;
    public Role Role { get; set; } = default!;

}
