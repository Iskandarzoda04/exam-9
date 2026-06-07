namespace Aplication.DTOs.Analytic;

public class TopReaderDto
{
    public int MemberId { get; set; }
    public string MemberName { get; set; } = null!;
    public int TotalBooksRead { get; set; }
}