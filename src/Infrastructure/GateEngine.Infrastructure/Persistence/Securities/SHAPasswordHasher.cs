using GateEngine.Share.Interfaces;
using SHA3.Net;
using System.Security.Cryptography;
using System.Text;

namespace GateEngine.Infrastructure.Persistence.Securities;
public class SHAPasswordHasher : IPasswordHasher
{
    public string GeneratePasswordAsync(string password)
    {
        var saltBytes = RandomNumberGenerator.GetBytes(16);
        var salt = Convert.ToHexString(saltBytes);

        var data = Encoding.UTF8.GetBytes(password + salt);
        var hashBytes = Sha3.Sha3256().ComputeHash(data);
        var hash = Convert.ToHexString(hashBytes);

        return $"{salt}:{hash}";
    }
}
