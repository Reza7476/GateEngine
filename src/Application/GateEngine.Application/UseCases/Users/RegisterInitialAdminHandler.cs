using GateEngine.Application.Entities.Roles.Contracts;
using GateEngine.Application.Entities.Roles.Contracts.Dtos;
using GateEngine.Application.Entities.UserRoles.Contracts;
using GateEngine.Application.Entities.UserRoles.Contracts.Dtos;
using GateEngine.Application.Entities.Users.Contracts;
using GateEngine.Application.Entities.Users.Contracts.Dtos;
using GateEngine.Application.UseCases.Contracts.Dtos;
using GateEngine.Application.UseCases.Users.Contracts;
using GateEngine.Domain.Entities.Users.Extensions;
using GateEngine.Share.Interfaces;

namespace GateEngine.Application.UseCases.Users;
public class RegisterInitialAdminHandler : IRegisterInitialAdminHandler
{
    private readonly IUserService _userService;
    private readonly IRoleService _roleService;
    private readonly IUserRoleService _userRoleService;
    private readonly IUnitOfWork _unitOfWork;


    public RegisterInitialAdminHandler(
        IUserService userService,
        IRoleService roleService,
        IUserRoleService userRoleService,
        IUnitOfWork unitOfWork)
    {
        _userService = userService;
        _roleService = roleService;
        _userRoleService = userRoleService;
        _unitOfWork = unitOfWork;
    }

    public async Task HandlerAsync(AddInitialAdminHandlerDto dto)
    {
        dto.NationalId.ValidNationalId();

        await _unitOfWork.Begin();
        try
        {
            var userId = await _userService.CreateInitialAdminAsync(new AddUserDto()
            {
                CategoryId = dto.CategoryId,
                Email = dto.Email,
                FatherName = dto.FatherName,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Mobile = dto.Mobile,
                NationalId = dto.NationalId,
                Password = dto.Password,
            });

            if (!string.IsNullOrEmpty(userId))
            {
                var roleId = await _roleService.Add(new AddRoleDto()
                {
                    Description = "Medis engineer for add admin.",
                    Name = SystemRole.MedisAdmin,
                });

                await _userRoleService.Add(new AddUserRoleDto()
                {
                    RoleId = roleId,
                    UserId = userId
                });
            }

            await _unitOfWork.Commit();
        }
        catch
        {

            await _unitOfWork.RollBack();
        }
    }
}
