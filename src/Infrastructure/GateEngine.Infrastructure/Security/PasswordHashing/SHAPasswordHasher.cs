using GateEngine.Share.Interfaces;
using SHA3.Net;
using System.Text;

namespace GateEngine.Infrastructure.Security.PasswordHashing;
public class SHAPasswordHasher : IPasswordHasher
{
    public string GeneratePasswordAsync(string password)
    {
        var data = Encoding.UTF8.GetBytes(password);
        var hashBytes = Sha3.Sha3256().ComputeHash(data);
        var hash = Convert.ToHexString(hashBytes);

        return $"{hash}";
    }


    public async Task<bool> Verify(
        string userSaltPassword,
        string password,
        string user_hashPassword)
    {
        var newPass = userSaltPassword + password;
        var hashPass = GeneratePasswordAsync(newPass);
        if (hashPass == user_hashPassword)
            return  true;
        else
            return false;
    }
}
