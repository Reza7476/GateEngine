using GateEngine.Application.Authentications.Contracts;
using GateEngine.Application.Authentications.Contracts.Dtos;
using GateEngine.Share.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace GateEngine.API.Controllers.Authentication;
[Route("api/authentication")]
[ApiController]
public class AuthenticationsController : ControllerBase
{

    private readonly IAuthenticationService _authenticateHandler;

    public AuthenticationsController(IAuthenticationService authenticateHandler)
    {
        _authenticateHandler = authenticateHandler;
    }

    [HttpPost("login-initial-admin")]
    public async Task<GetJwtTokenDto> LoginInitialAdmin([FromBody] LoginDto dto)
    {
        return await _authenticateHandler.LoginInitialAdmin(dto);
    }
}
