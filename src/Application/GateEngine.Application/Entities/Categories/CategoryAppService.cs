using GateEngine.Application.Entities.Categories.Contracts;
using GateEngine.Application.Entities.Categories.Contracts.Dtos;
using GateEngine.Application.Entities.Categories.Exceptions;
using GateEngine.Domain.Entities.Categories;
using GateEngine.Share.Interfaces;

namespace GateEngine.Application.Entities.Categories;
public class CategoryAppService : ICategoryService
{

    private readonly ICategoryRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CategoryAppService(
        ICategoryRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<string> Add(AddCategoryDto dto)
    {
        if (await _repository.IsExistByName(dto.Name))
        {
            throw new CategoryNameIsDuplicateException();
        }

        var category = new Category()
        {
            Category_Description = dto.Description,
            Category_Name = dto.Name,
            Category_Id = Guid.NewGuid().ToString()
        };
        await _repository.AddAsync(category);
        await _unitOfWork.Complete();
        return category.Category_Id;
    }

    public async Task<List<GetAllCategoriesDto>> GetAll()
    {
        return await _repository.GetAll();
    }
}
