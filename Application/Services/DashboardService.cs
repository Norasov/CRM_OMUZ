using Application.Common;
using Application.DTOs.Dashboard;
using Application.Interfaces;

namespace Application.Services;

public class DashboardService(
    IDashboardRepository dashboardRepository,
    IPaymentRepository paymentRepository) : IDashboardService
{
    private readonly IDashboardRepository _repository = dashboardRepository;
    private readonly IPaymentRepository _payments = paymentRepository;

    public async Task<GenericResponse<DashboardDto>> GetAsync()
    {
        var now = DateTime.UtcNow;
        var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var monthEnd = monthStart.AddMonths(1);
        var month = monthStart.ToString("yyyy-MM");

        var debtors = await _payments.GetDebtorsAsync(month);

        var dto = new DashboardDto
        {
            ActiveStudents = await _repository.CountActiveStudentsAsync(),
            ActiveGroups = await _repository.CountActiveGroupsAsync(),
            MonthIncome = await _repository.SumIncomeAsync(monthStart, monthEnd),
            DebtorsCount = debtors.Select(d => d.StudentId).Distinct().Count(),
            NewLeadsThisMonth = await _repository.CountLeadsAsync(monthStart, monthEnd),
            Month = month
        };

        return GenericResponse<DashboardDto>.Ok(dto);
    }
}
