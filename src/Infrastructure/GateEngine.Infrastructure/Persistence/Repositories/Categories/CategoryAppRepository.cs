using GateEngine.Application.Entities.Categories.Contracts;
using GateEngine.Domain.Entities.Categories;
using GateEngine.Infrastructure.Persistence.DatabaseContext;
using Microsoft.EntityFrameworkCore;

namespace GateEngine.Infrastructure.Persistence.Repositories.Categories;
public class CategoryAppRepository : ICategoryRepository
{

    private readonly DbSet<Category> _categories;

    public CategoryAppRepository( AppDbContext context)
    {
        _categories = context.Set<Category>();
    }

    public async Task AddAsync(Category category)
    {
        await _categories.AddAsync(category);
    }

    public async Task<bool> IsExistByName(string name)
    {
        return await _categories.AnyAsync(_ => _.Category_Name == name);
    }
}
