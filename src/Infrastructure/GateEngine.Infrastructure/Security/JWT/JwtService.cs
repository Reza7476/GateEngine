using GateEngine.Share.Dtos;
using GateEngine.Share.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;

namespace GateEngine.Infrastructure.Security.JWT;
public class JwtService : IJWTService
{

    private readonly RsaSecurityKey _privateKey;
    private readonly JwtSettingDto _jwtSettingDto;


    public JwtService(IJWTSettingService jwtSettingService)
    {
        _jwtSettingDto = jwtSettingService.JwtSetting;
        var ras = RSA.Create();
        ras.ImportFromPem(_jwtSettingDto.PrivateKey);
        _privateKey = new RsaSecurityKey(ras);

    }

    public async Task<GetJwtTokenDto> GenerateJwtToken(UserInfoForJwtToken dto)
    {
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, dto.UserId),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim("Mobile",dto.Mobile),
            new Claim("Email",dto.Email?? " "),
            new Claim("UserName",dto.UserName)
        };

        claims.AddRange(dto.UserRoles.Select(r => new Claim(ClaimTypes.Role, r)));

        var credentials = new SigningCredentials(_privateKey, SecurityAlgorithms.RsaSha256);

        var token = new JwtSecurityToken(
            issuer: "Issuer",
            audience: "Audience",
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: credentials);


        var jwtToken = new JwtSecurityTokenHandler().WriteToken(token);
        return new GetJwtTokenDto
        {
            Token = jwtToken.ToString()
        };
    }
}
