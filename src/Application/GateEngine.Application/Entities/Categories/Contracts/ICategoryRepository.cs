using GateEngine.Application.Entities.Categories.Contracts.Dtos;
using GateEngine.Domain.Entities.Categories;
using GateEngine.Share.Interfaces;

namespace GateEngine.Application.Entities.Categories.Contracts;
public interface ICategoryRepository : IRepository
{
    Task AddAsync(Category category);
    Task<List<GetAllCategoriesDto>> GetAll();
    Task<bool> IsExistByName(string name);
}
