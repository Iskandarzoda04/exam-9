namespace Aplication.DTOs.Analytic;

public class BookDetailsDto
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Category { get; set; } = null!;
    public List<BorrowHistoryDto> Borrows { get; set; } = new();
}