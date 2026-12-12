namespace Application.DTOs.Payment;

public class DebtorDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public string Month { get; set; } = string.Empty;
    public decimal CoursePrice { get; set; }
    public decimal AmountPaid { get; set; }
    public decimal Debt { get; set; }
}
