using GateEngine.Application;
using GateEngine.Application.Entities.Categories.Contracts;
using GateEngine.Application.Entities.Categories.Contracts.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GateEngine.API.Controllers.Categories;

[Route("api/categories")]
[ApiController]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpPost]
    public async Task<string> Add([FromBody]AddCategoryDto dto)
    {
        return await _categoryService.Add(dto);
    }

    [HttpGet("all")]
    [Authorize(Roles =SystemRole.MedisAdmin)]
    public async Task<List<GetAllCategoriesDto>> GetAllCategories()
    {
        return await _categoryService.GetAll();
    }
}
