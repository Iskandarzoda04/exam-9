using System.ComponentModel.DataAnnotations;

namespace Aplication.DTOs.Book;

public class UpdateBookDto
{
   

    [Required(ErrorMessage = "Title is required")]
    [MaxLength(200)]
    public string Title { get; set; } = null!;
 
    [Required(ErrorMessage = "Author is required")]
    [MaxLength(150)]
    public string Author { get; set; } = null!;
 
    [Required]
    [Range(0.01, 100000)]
    public decimal Price { get; set; }
 
    [Required]
    [Range(1000, 2100)]
    public int PublishedYear { get; set; }
 
    [Required]
    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }
}

