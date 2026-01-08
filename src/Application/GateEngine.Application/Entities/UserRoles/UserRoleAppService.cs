using GateEngine.Application.Entities.UserRoles.Contracts;
using GateEngine.Application.Entities.UserRoles.Contracts.Dtos;
using GateEngine.Domain.Entities.Users;
using GateEngine.Share.Interfaces;

namespace GateEngine.Application.Entities.UserRoles;
public class UserRoleAppService : IUserRoleService
{
    private readonly IUserRoleRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    public UserRoleAppService(
        IUserRoleRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task Add(AddUserRoleDto dto)
    {

        if (!await _repository.UserIsInRole(dto.UserId, dto.RoleId))
        {
            var userRole = new UserRole()
            {
                RoleId = dto.RoleId,
                UserId = dto.UserId,
            };
            await _repository.AddAsync(userRole);
            await _unitOfWork.Complete();
        }
    }
}
