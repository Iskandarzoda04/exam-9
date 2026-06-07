namespace Aplication.DTOs.Analytic;

public class TopBorrowedBookDto
{
    public string BookTitle { get; set; } = null!;
    public int TotalBorrows { get; set; }
}