using GateEngine.Application.Entities.Categories.Contracts;
using GateEngine.Application.Entities.Categories.Contracts.Dtos;
using GateEngine.Domain.Entities.Categories;
using GateEngine.Infrastructure.Persistence.DatabaseContext;
using Microsoft.EntityFrameworkCore;

namespace GateEngine.Infrastructure.Persistence.Repositories.Categories;
public class CategoryAppRepository : ICategoryRepository
{

    private readonly DbSet<Category> _categories;

    public CategoryAppRepository(AppDbContext context)
    {
        _categories = context.Set<Category>();
    }

    public async Task AddAsync(Category category)
    {
        await _categories.AddAsync(category);
    }

    public async Task<List<GetAllCategoriesDto>> GetAll()
    {
        return await _categories
            .Select(_ => new GetAllCategoriesDto()
            {
                Id = _.Category_Id,
                Name = _.Category_Name,
                Description = _.Category_Description
            }).ToListAsync();
    }

    public async Task<bool> IsExistByName(string name)
    {
        return await _categories.AnyAsync(_ => _.Category_Name == name);
    }
}
