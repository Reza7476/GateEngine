using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;

namespace GateEngine.API.Configurations.JWT;

public static class JWTAuthenticationExtension
{
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration,
        IWebHostEnvironment env)
    {
        string publicKeyPem = "";
        string privateKeyPem = "";
        var basePath = env.ContentRootPath;
        if (env.IsDevelopment())
        {
           // publicKeyPem = Environment.GetEnvironmentVariable("JWT_PUBLIC_KEY")!;
            publicKeyPem = File.ReadAllText(Path.Combine(basePath, "keys", "jwt_public.pem"));
            //privateKeyPem =Environment.GetEnvironmentVariable("JWT_PRIVATE_KEY")!;
            privateKeyPem = File.ReadAllText(Path.Combine(basePath, "keys", "jwt_private.pem"));
        }
        var rsa = RSA.Create();
        rsa.ImportFromPem(publicKeyPem);
        var key = new RsaSecurityKey(rsa);

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = "Issuer",

                    ValidateAudience = true,
                    ValidAudience = "Audience",

                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,

                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = key
                };
            });
        return services;
    }
}
