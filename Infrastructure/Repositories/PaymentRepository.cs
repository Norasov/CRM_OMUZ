using Application.DTOs.Payment;
using Application.Interfaces;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class PaymentRepository(AppDbContext context) : IPaymentRepository
{
    private readonly AppDbContext _context = context;

    public async Task<(List<GetPaymentDto> Items, int TotalRecords)> GetPagedAsync(PaymentFilter filter)
    {
        IQueryable<Domain.Entities.Payment> query = _context.Payments.AsNoTracking();

        if (filter.StudentId.HasValue)
            query = query.Where(x => x.StudentId == filter.StudentId.Value);
        if (filter.GroupId.HasValue)
            query = query.Where(x => x.GroupId == filter.GroupId.Value);
        if (filter.From.HasValue)
        {
            var from = DateTime.SpecifyKind(filter.From.Value.Date, DateTimeKind.Utc);
            query = query.Where(x => x.PaidAt >= from);
        }
        if (filter.To.HasValue)
        {
            var to = DateTime.SpecifyKind(filter.To.Value.Date.AddDays(1), DateTimeKind.Utc);
            query = query.Where(x => x.PaidAt < to);
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(x => x.PaidAt)
            .ThenByDescending(x => x.Id)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(x => new GetPaymentDto
            {
                Id = x.Id,
                StudentId = x.StudentId,
                StudentName = x.Student.FullName,
                GroupId = x.GroupId,
                GroupName = x.Group.Name,
                Amount = x.Amount,
                ForMonth = x.ForMonth,
                Method = x.Method,
                PaidAt = x.PaidAt,
                Comment = x.Comment,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();

        return (items, total);
    }

    public Task<GetPaymentDto?> GetByIdAsync(int id) =>
        _context.Payments.AsNoTracking()
            .Include(x => x.Student)
            .Include(x => x.Group)
            .Where(x => x.Id == id)
            .Select(x => new GetPaymentDto
            {
                Id = x.Id,
                StudentId = x.StudentId,
                StudentName = x.Student.FullName,
                GroupId = x.GroupId,
                GroupName = x.Group.Name,
                Amount = x.Amount,
                ForMonth = x.ForMonth,
                Method = x.Method,
                PaidAt = x.PaidAt,
                Comment = x.Comment,
                CreatedAt = x.CreatedAt
            })
            .FirstOrDefaultAsync();

    public Task<Domain.Entities.Payment?> FindEntityByIdAsync(int id) =>
        _context.Payments.FirstOrDefaultAsync(x => x.Id == id);

    public Task<bool> StudentIsActiveInGroupAsync(int studentId, int groupId) =>
        _context.StudentGroups.AsNoTracking()
            .AnyAsync(x => x.StudentId == studentId && x.GroupId == groupId && x.IsActive);

    public Task<bool> StudentExistsAsync(int studentId) =>
        _context.Students.AsNoTracking().AnyAsync(x => x.Id == studentId);

    public Task<bool> GroupExistsAsync(int groupId) =>
        _context.Groups.AsNoTracking().AnyAsync(x => x.Id == groupId);

    public async Task<Domain.Entities.Payment> AddAsync(Domain.Entities.Payment payment)
    {
        _context.Payments.Add(payment);
        await _context.SaveChangesAsync();
        return payment;
    }

    public async Task DeleteAsync(Domain.Entities.Payment payment)
    {
        _context.Payments.Remove(payment);
        await _context.SaveChangesAsync();
    }

    public async Task<List<DebtorDto>> GetDebtorsAsync(string month)
    {
        var memberships = await _context.StudentGroups.AsNoTracking()
            .Include(x => x.Student)
            .Include(x => x.Group)
            .ThenInclude(x => x.Course)
            .Where(x => x.IsActive && x.Student.IsActive && x.Group.Status == GroupStatus.Active)
            .ToListAsync();

        var studentIds = memberships.Select(x => x.StudentId).Distinct().ToList();
        var groupIds = memberships.Select(x => x.GroupId).Distinct().ToList();

        var payments = await _context.Payments.AsNoTracking()
            .Where(x => x.ForMonth == month && studentIds.Contains(x.StudentId) && groupIds.Contains(x.GroupId))
            .GroupBy(x => new { x.StudentId, x.GroupId })
            .Select(x => new
            {
                x.Key.StudentId,
                x.Key.GroupId,
                Amount = x.Sum(p => p.Amount)
            })
            .ToListAsync();

        var amounts = payments.ToDictionary(x => (x.StudentId, x.GroupId), x => x.Amount);
        var result = new List<DebtorDto>();

        foreach (var membership in memberships)
        {
            var paid = amounts.TryGetValue((membership.StudentId, membership.GroupId), out var amount)
                ? amount
                : 0m;
            var debt = membership.Group.Course.Price - paid;
            if (debt > 0)
            {
                result.Add(new DebtorDto
                {
                    StudentId = membership.StudentId,
                    StudentName = membership.Student.FullName,
                    GroupId = membership.GroupId,
                    GroupName = membership.Group.Name,
                    Month = month,
                    CoursePrice = membership.Group.Course.Price,
                    AmountPaid = paid,
                    Debt = debt
                });
            }
        }

        return result;
    }

    public async Task<List<MonthlyIncomeDto>> GetIncomeAsync(int year)
    {
        var start = new DateTime(year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = start.AddYears(1);

        var rows = await _context.Payments.AsNoTracking()
            .Where(x => x.PaidAt >= start && x.PaidAt < end)
            .GroupBy(x => x.PaidAt.Month)
            .Select(x => new { Month = x.Key, Amount = x.Sum(p => p.Amount) })
            .ToListAsync();

        return rows.Select(x => new MonthlyIncomeDto { Month = x.Month, Amount = x.Amount })
            .OrderBy(x => x.Month)
            .ToList();
    }
}
