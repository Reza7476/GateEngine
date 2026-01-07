using GateEngine.Domain.Entities.Users;

namespace GateEngine.Domain.Entities.Categories;
public class Category
{
    public string Category_Id { get; set; } = default!;
    public string Category_Name { get; set; } = default!;
    public string? Category_Description { get; set; }
    public List<User> Users { get; set; } = new();
}
