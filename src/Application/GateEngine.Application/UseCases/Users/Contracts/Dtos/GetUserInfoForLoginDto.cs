namespace GateEngine.Application.UseCases.Users.Contracts.Dtos;
public class GetUserInfoForLoginDto
{
    public string Id { get; set; } = default!;
    public string Mobile { get; set; } = default!;
    public string? Email { get; set; }
    public List<string> Roles { get; set; } = new();

}
