using System.ComponentModel.DataAnnotations;

namespace Aplication.DTOs.Book;

public class CreateBookDto
{
    [Required(ErrorMessage = "Title is required")]
    [MaxLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    public string Title { get; set; } = null!;
 
    [Required(ErrorMessage = "Author is required")]
    [MaxLength(150, ErrorMessage = "Author name cannot exceed 150 characters")]
    public string Author { get; set; } = null!;
 
    [Required(ErrorMessage = "Price is required")]
    [Range(0.01, 100000, ErrorMessage = "Price must be between 0.01 and 100,000")]
    public decimal Price { get; set; }
 
    [Required(ErrorMessage = "Published year is required")]
    [Range(1000, 2100, ErrorMessage = "Published year must be between 1000 and 2100")]
    public int PublishedYear { get; set; }
 
    [Required(ErrorMessage = "CategoryId is required")]
    [Range(1, int.MaxValue, ErrorMessage = "CategoryId must be a positive number")]
    public int CategoryId { get; set; }
}
