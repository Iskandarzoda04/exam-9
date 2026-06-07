using System.ComponentModel.DataAnnotations;

namespace Aplication.DTOs.Category;

public class UpdateCategoryDto
{
    [Required(ErrorMessage = "Name is required")]
    [MinLength(2, ErrorMessage = "Name must be at least 2 characters")]
    [MaxLength(100, ErrorMessage = "Name must not exceed 100 characters")]
    public string Name { get; set; } = null!;

    [MaxLength(250, ErrorMessage = "Description must not exceed 250 characters")]
    public string? Description { get; set; }
}
