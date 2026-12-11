using Domain.Common;

namespace Domain.Entities;

public class Mentor : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public decimal Salary { get; set; }

    public int? UserId { get; set; }
    public AppUser? User { get; set; }

    public List<Groups> Groups { get; set; } = new();
}
