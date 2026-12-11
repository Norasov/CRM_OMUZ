using Domain.Enums;

namespace Application.DTOs.Payment;

public class CreatePaymentDto
{
    public int StudentId { get; set; }
    public int GroupId { get; set; }
    public decimal Amount { get; set; }
    public string ForMonth { get; set; } = string.Empty;
    public PaymentMethod Method { get; set; }
    public DateTime? PaidAt { get; set; }
    public string? Comment { get; set; }
}
