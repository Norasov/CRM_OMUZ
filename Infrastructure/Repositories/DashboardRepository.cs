using Application.Interfaces;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class DashboardRepository(AppDbContext context) : IDashboardRepository
{
    private readonly AppDbContext _context = context;

    public Task<int> CountActiveStudentsAsync() =>
        _context.Students.CountAsync(s => s.IsActive);

    public Task<int> CountActiveGroupsAsync() =>
        _context.Groups.CountAsync(g => g.Status == GroupStatus.Active);

    public async Task<decimal> SumIncomeAsync(DateTime fromUtc, DateTime toUtc) =>
        await _context.Payments
            .Where(p => p.PaidAt >= fromUtc && p.PaidAt < toUtc)
            .SumAsync(p => (decimal?)p.Amount) ?? 0m;

    public Task<int> CountLeadsAsync(DateTime fromUtc, DateTime toUtc) =>
        _context.Leads.CountAsync(l => l.CreatedAt >= fromUtc && l.CreatedAt < toUtc);
}
