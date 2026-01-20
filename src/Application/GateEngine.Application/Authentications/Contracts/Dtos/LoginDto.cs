namespace GateEngine.Application.Authentications.Contracts.Dtos;
public class LoginDto
{
    public string UserName { get; set; } = default!;
    public string Password { get; set; } = default!;
}
