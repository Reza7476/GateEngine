namespace GateEngine.Share.Dtos;
public class UserInfoForJwtToken
{
    public string UserId { get; set; } = default!;
    public string? Email { get; set; }
    public string Mobile { get; set; } = default!;
    public string UserName { get; set; } = default!;
    public List<string> UserRoles { get; set; } = new();
}
