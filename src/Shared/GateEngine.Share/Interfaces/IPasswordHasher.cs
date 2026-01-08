namespace GateEngine.Share.Interfaces;
public interface IPasswordHasher : IService
{
    string GeneratePasswordAsync(string password);

}
