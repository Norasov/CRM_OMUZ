using Domain.Common;

namespace Domain.Entities;

public class Course : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public decimal Price { get; set; }
    public int DurationMonths { get; set; }
    public bool IsActive { get; set; } = true;

    public List<Groups> Groups { get; set; } = new();
}
