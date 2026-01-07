using System.ComponentModel.DataAnnotations;

namespace GateEngine.Application.Entities.Categories.Contracts.Dtos;
public class AddCategoryDto
{
    [Required]
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
}
