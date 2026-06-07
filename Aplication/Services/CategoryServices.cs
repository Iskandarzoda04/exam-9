using Aplication.DTOs.Category;
using Aplication.Interfaces;
using Aplication.Repositories;
using Application.Result;
using Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Aplication.Services;

public class CategoryServices : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly ILogger<CategoryServices> _logger;

    public CategoryServices(ICategoryRepository categoryRepository, ILogger<CategoryServices> logger)
    {
        _categoryRepository = categoryRepository;
        _logger = logger;
    }

    public async Task<Result<CategoryDto>> CreateAsync(CreateCategoryDto dto)
    {
        try
        {
          
            if (string.IsNullOrWhiteSpace(dto.Name))
                return Result<CategoryDto>.Fail("Name is required", ErrorType.Validation);

            if (dto.Name.Length < 2)
                return Result<CategoryDto>.Fail("Name is too short", ErrorType.Validation);

            if (dto.Name.Length > 100)
                return Result<CategoryDto>.Fail("Name is too long", ErrorType.Validation);

            var category = new Category
            {
                Name = dto.Name.Trim(),
                Description = dto.Description
            };

            await _categoryRepository.AddAsync(category);

            _logger.LogInformation("Category created: {Name}", category.Name);

            return Result<CategoryDto>.Ok(new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while creating category");
            return Result<CategoryDto>.Fail("Internal server error", ErrorType.ServerError);
        }
    }

   
    public async Task<Result<List<CategoryDto>>> GetAllAsync()
    {
        try
        {
            var categories = await _categoryRepository.GetAllAsync();

            var result = categories.Select(x => new CategoryDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description
            }).ToList();

            _logger.LogInformation("Fetched categories: {Count}", result.Count);

            return Result<List<CategoryDto>>.Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while getting categories");
            return Result<List<CategoryDto>>.Fail("Internal server error", ErrorType.ServerError);
        }
    }

  
    public async Task<Result<CategoryDto>> GetByIdAsync(int id)
    {
        try
        {

            var category = await _categoryRepository.GetByIdAsync(id);

            if (category == null)
                return Result<CategoryDto>.Fail("Category not found", ErrorType.NotFound);

            return Result<CategoryDto>.Ok(new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while getting category {Id}", id);
            return Result<CategoryDto>.Fail("Internal server error", ErrorType.ServerError);
        }
    }

    
    public async Task<Result<CategoryDto>> UpdateAsync(int id, UpdateCategoryDto dto)
    {
        try
        {
            var category = await _categoryRepository.GetByIdAsync(id);


            if (string.IsNullOrWhiteSpace(dto.Name))
                return Result<CategoryDto>.Fail("Name is required", ErrorType.Validation);

            if (dto.Name.Length < 2)
                return Result<CategoryDto>.Fail("Name is too short", ErrorType.Validation);

            if (dto.Name.Length > 100)
                return Result<CategoryDto>.Fail("Name is too long", ErrorType.Validation);


            category.Name = dto.Name;
            category.Description = dto.Description;

            await _categoryRepository.UpdateAsync(category);

            _logger.LogInformation("Category updated: {Id}", id);

            return Result<CategoryDto>.Ok(new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while updating category {Id}", id);
            return Result<CategoryDto>.Fail("Internal server error", ErrorType.ServerError);
        }
    }

    
    public async Task<Result<bool>> DeleteAsync(int id)
    {
        try
        {
            if (id <= 0)
                return Result<bool>.Fail("Invalid Id", ErrorType.Validation);

            var result = await _categoryRepository.DeleteAsync(id);

            if (!result)
                return Result<bool>.Fail("Category not found", ErrorType.NotFound);

            _logger.LogInformation("Category deleted: {Id}", id);

            return Result<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while deleting category {Id}", id);
            return Result<bool>.Fail("Internal server error", ErrorType.ServerError);
        }
    }
}