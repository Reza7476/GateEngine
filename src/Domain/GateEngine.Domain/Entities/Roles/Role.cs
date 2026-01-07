using GateEngine.Domain.Entities.Users;

namespace GateEngine.Domain.Entities.Roles;
public class Role
{
    public string Role_Id { get; set; } = default!;
    public string Role_Name { get; set; } = default!;
    public string? Role_Description { get; set; }
    public List<UserRole> UserRoles { get; set; }=new ();
}
