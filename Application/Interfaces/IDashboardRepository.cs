namespace Application.Interfaces;

public interface IDashboardRepository
{
    Task<int> CountActiveStudentsAsync();
    Task<int> CountActiveGroupsAsync();
    Task<decimal> SumIncomeAsync(DateTime fromUtc, DateTime toUtc);
    Task<int> CountLeadsAsync(DateTime fromUtc, DateTime toUtc);
}
