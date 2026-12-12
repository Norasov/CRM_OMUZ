namespace Application.DTOs.Dashboard;

public class DashboardDto
{
    public int ActiveStudents { get; set; }
    public int ActiveGroups { get; set; }
    public decimal MonthIncome { get; set; }
    public int DebtorsCount { get; set; }
    public int NewLeadsThisMonth { get; set; }
    public string Month { get; set; } = string.Empty;
}
