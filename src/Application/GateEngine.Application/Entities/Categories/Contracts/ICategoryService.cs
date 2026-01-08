using GateEngine.Application.Entities.Categories.Contracts.Dtos;
using GateEngine.Share.Interfaces;

namespace GateEngine.Application.Entities.Categories.Contracts;
public interface ICategoryService : IService
{
    Task<string> Add(AddCategoryDto dto);
    Task<List<GetAllCategoriesDto>> GetAll();
}
