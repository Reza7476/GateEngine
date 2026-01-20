using GateEngine.Share.Dtos;

namespace GateEngine.Share.Interfaces;
public interface IJWTService : IService
{
   Task<GetJwtTokenDto> GenerateJwtToken(UserInfoForJwtToken dto);

}
