using GateEngine.Application.Entities.Roles.Contracts;
using GateEngine.Application.Entities.Roles.Contracts.Dtos;
using GateEngine.Domain.Entities.Roles;
using GateEngine.Share.Interfaces;

namespace GateEngine.Application.Entities.Roles;
public class RoleAppService : IRoleService
{
    private readonly IRoleRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public RoleAppService(
        IRoleRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<string> Add(AddRoleDto dto)
    {
        var roleId = await _repository.GetIdByName(dto.Name);
        if (roleId == null)
        {
            var role = new Role()
            {
                Role_Description = dto.Description,
                Role_Name = dto.Name,
                Role_Id = Guid.NewGuid().ToString()
            };

            await _repository.AddAsync(role);
            await _unitOfWork.Complete();
            roleId = role.Role_Id;
        }
        return roleId;
    }
}
