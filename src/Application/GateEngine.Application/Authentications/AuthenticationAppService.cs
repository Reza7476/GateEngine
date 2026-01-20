using GateEngine.Application.Authentications.Contracts;
using GateEngine.Application.Authentications.Contracts.Dtos;
using GateEngine.Application.Entities.Users.Contracts;
using GateEngine.Domain.Entities.Users.Exceptions;
using GateEngine.Share.Dtos;
using GateEngine.Share.Interfaces;

namespace GateEngine.Application.Authentications;
public class AuthenticationAppService : IAuthenticationService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _hasher;
    private readonly IJWTService _jwtService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeService _dateTimeService;

    public AuthenticationAppService(
        IUserRepository userRepository,
        IPasswordHasher hasher,
        IJWTService jwtService,
        IUnitOfWork unitOfWork,
        IDateTimeService dateTimeService)
    {
        _userRepository = userRepository;
        _hasher = hasher;
        _jwtService = jwtService;
        _unitOfWork = unitOfWork;
        _dateTimeService = dateTimeService;
    }

    public async Task<GetJwtTokenDto> LoginInitialAdmin(LoginDto dto)
    {
        var user = await _userRepository.GetByNationalId(dto.UserName);

        if (user == null)
            throw new UserNotFoundException("UserNotFound");

        if (user.User_LockUntil != null && user.User_LockUntil > DateTime.Now)
            throw new AccountLockedException(user.User_LockUntil.Value);


        if (!await _hasher.Verify(
            user.User_SaltPassword!,
            dto.Password, user.User_HashPassword!))
        {
            
            user.User_LoginFailedCount++;

            if (user.User_LoginFailedCount >= 
                
                )
            {
                user.User_LockUntil = _dateTimeService.Now.AddMinutes(10);
            }
            
            await _unitOfWork.Commit();

            throw new InvalidPasswordException(10 - user.User_LoginFailedCount);
        }

        user.User_LockUntil = null;
        user.User_LoginFailedCount = 0;
        await _unitOfWork.Commit();


        var userIfo = await _userRepository.GetUserInfoForLoginByNationalId(dto.UserName);

        var jwtToken = await _jwtService.GenerateJwtToken(new UserInfoForJwtToken()
        {
            UserId = userIfo.Id,
            UserRoles = userIfo.Roles,
            Email = userIfo.Email,
            Mobile = userIfo.Mobile,
            UserName = dto.UserName
        });

        return jwtToken;
    }
}
