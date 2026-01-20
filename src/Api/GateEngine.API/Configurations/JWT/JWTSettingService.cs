using GateEngine.Share.Dtos;
using GateEngine.Share.Interfaces;

namespace GateEngine.API.Configurations.JWT;

public class JWTSettingService : IJWTSettingService
{
    public JwtSettingDto JwtSetting { get; private set; }
    public JWTSettingService(  IHostEnvironment env)
    {

        var environmentName = env.EnvironmentName;
        var contentRootPath=env.ContentRootPath;
        JwtSetting = environmentName.Equals("Development", StringComparison.OrdinalIgnoreCase) ?
            LoadFromEnvironmentVariable(contentRootPath) :
            LoadFromSecrets(contentRootPath);
    }
    private JwtSettingDto LoadFromEnvironmentVariable(string contentRootPath)
    {
        var privateKeyPath = Path.Combine(contentRootPath, "Keys", "jwt_private.pem");
        var privateKey=File.ReadAllText(privateKeyPath);

        return new JwtSettingDto
        {
            PrivateKey = privateKey,
            Issuer = "Issuer",
            Audience = "audience",
            AccessTokenExpirationMinutes = 10,
        };
    }

    private JwtSettingDto LoadFromSecrets(string contentRootPath)
    {
        var secretsPath = Path.Combine(contentRootPath, "Private", "Secrets.json");
        if (!File.Exists(secretsPath))
            throw new FileNotFoundException($"Secrets file not found at {secretsPath}");

        var config = new ConfigurationBuilder()
            .AddJsonFile(secretsPath, optional: false, reloadOnChange: true)
            .Build();

        return new JwtSettingDto
        {
            PrivateKey = config["JwtConfig:Key"]!,
            Issuer = config["JwtConfig:Issuer"]!,
            Audience = config["JwtConfig:Audience"]!,
            AccessTokenExpirationMinutes = int.Parse(config["JwtConfig:AccessTokenExpirationMinutes"]!),
        };
    }
}
