using Domain.Enums;

namespace Application.DTOs.Student;

public class StudentProfilePaymentDto
{
    public int Id { get; set; }
    public int GroupId { get; set; }
    public decimal Amount { get; set; }
    public string ForMonth { get; set; } = string.Empty;
    public PaymentMethod Method { get; set; }
    public DateTime PaidAt { get; set; }
}