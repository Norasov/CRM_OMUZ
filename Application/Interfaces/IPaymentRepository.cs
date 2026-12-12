using Application.DTOs.Payment;
using Domain.Entities;

namespace Application.Interfaces;

public interface IPaymentRepository
{
    Task<(List<GetPaymentDto> Items, int TotalRecords)> GetPagedAsync(PaymentFilter filter);
    Task<GetPaymentDto?> GetByIdAsync(int id);
    Task<Payment?> FindEntityByIdAsync(int id);
    Task<bool> StudentIsActiveInGroupAsync(int studentId, int groupId);
    Task<bool> StudentExistsAsync(int studentId);
    Task<bool> GroupExistsAsync(int groupId);
    Task<Payment> AddAsync(Payment payment);
    Task DeleteAsync(Payment payment);
    Task<List<DebtorDto>> GetDebtorsAsync(string month);
    Task<List<MonthlyIncomeDto>> GetIncomeAsync(int year);
}
