namespace Aplication.DTOs.Analytic;

public class ActiveBorrowDto
{
    public int BorrowId { get; set; }
    public string BookTitle { get; set; } = null!;
    public string MemberName { get; set; } = null!;
    public DateTime BorrowDate { get; set; }
}