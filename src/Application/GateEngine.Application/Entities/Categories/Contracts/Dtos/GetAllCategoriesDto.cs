namespace GateEngine.Application.Entities.Categories.Contracts.Dtos;
public class GetAllCategoriesDto
{
    public string Id { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
}
