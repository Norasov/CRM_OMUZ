using Application.Common;

namespace Application.DTOs.Payment;

public class PaymentFilter : PagedFilter
{
    public int? StudentId { get; set; }
    public int? GroupId { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
}
