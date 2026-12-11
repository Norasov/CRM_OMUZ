using Domain.Enums;

namespace Application.DTOs.Payment;

public class GetPaymentDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string ForMonth { get; set; } = string.Empty;
    public PaymentMethod Method { get; set; }
    public DateTime PaidAt { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}
