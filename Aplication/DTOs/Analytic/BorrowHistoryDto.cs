namespace Aplication.DTOs.Analytic;

public class BorrowHistoryDto
{
    public string BookTitle { get; set; } = null!;
    public DateTime BorrowDate { get; set; }
    public DateTime? ReturnDate { get; set; }
}