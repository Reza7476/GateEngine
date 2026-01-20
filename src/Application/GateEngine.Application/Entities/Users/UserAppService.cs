using GateEngine.Application.Entities.Users.Contracts;
using GateEngine.Application.Entities.Users.Contracts.Dtos;
using GateEngine.Domain.Entities.Users;
using GateEngine.Domain.Entities.Users.Extensions;
using GateEngine.Share.Interfaces;

namespace GateEngine.Application.Entities.Users;
public class UserAppService : IUserService
{
    private readonly IUserRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeService _dateTimeService;
    private readonly IPasswordHasher _passwordHasher;

    public UserAppService(
        IUserRepository repository,
        IUnitOfWork unitOfWork,
        IDateTimeService dateTimeService,
        IPasswordHasher passwordHasher)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _dateTimeService = dateTimeService;
        _passwordHasher = passwordHasher;
    }

    public async Task<string?> CreateInitialAdminAsync(AddUserDto dto)
    {
        dto.NationalId.ValidNationalId();
        var userId = string.Empty;
        if (!await _repository.IsExistByNationalId(dto.NationalId))
        {
            var saltPassword = Guid.NewGuid().ToString();
            dto.Password = saltPassword + dto.Password;
            var hashPassword = _passwordHasher.GeneratePasswordAsync(dto.Password!);

            var user = new User()
            {
                User_NationalId = dto.NationalId,
                CategoryId = dto.CategoryId,
                User_UpdatedAt = _dateTimeService.Now,
                User_Id = Guid.NewGuid().ToString(),
                User_FirstName = dto.FirstName,
                User_LastName = dto.LastName,
                User_Email = dto.Email,
                User_FatherName = dto.FatherName,
                User_Mobile = dto.Mobile,
                User_HashPassword = hashPassword,
                User_SaltPassword = saltPassword
            };
            await _repository.AddAsync(user);
            await _unitOfWork.Complete();
            userId = user.User_Id;
        }

        return userId;
    }
}
