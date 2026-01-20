using GateEngine.Application.Authentications.Contracts.Dtos;
using GateEngine.Share.Dtos;
using GateEngine.Share.Interfaces;

namespace GateEngine.Application.Authentications.Contracts;
public interface IAuthenticationService : IService
{
    Task<GetJwtTokenDto> LoginInitialAdmin(LoginDto dto);
}
