using Aplication.DTOs.Book;

namespace Aplication.DTOs.Analytic;

public class CategoryWithBooksDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = null!;
    public List<BookDto> Books { get; set; } = [];
}