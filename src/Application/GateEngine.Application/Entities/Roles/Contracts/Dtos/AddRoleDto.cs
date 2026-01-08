using System.ComponentModel.DataAnnotations;

namespace GateEngine.Application.Entities.Roles.Contracts.Dtos;
public class AddRoleDto
{
    [Required]
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
}
