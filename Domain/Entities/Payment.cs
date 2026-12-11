using Domain.Common;
using Domain.Enums;

namespace Domain.Entities;

public class Payment : BaseEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public int GroupId { get; set; }
    public Groups Group { get; set; } = null!;

    public decimal Amount { get; set; }

    public string ForMonth { get; set; } = string.Empty;

    public PaymentMethod Method { get; set; }

    public DateTime PaidAt { get; set; }
    public string? Comment { get; set; }
}
