namespace GateEngine.Share.Interfaces;
public interface IPasswordHasher : IService
{
    string GeneratePasswordAsync(string password);
    Task<bool> Verify(string userSaltPassword, string password, string user_hashPassword);
}
