using Application.Common;
using Application.DTOs.Payment;

namespace Application.Interfaces;

public interface IPaymentService
{
    Task<PagedResponse<GetPaymentDto>> GetAllAsync(PaymentFilter filter);
    Task<GenericResponse<GetPaymentDto>> GetByIdAsync(int id);
    Task<GenericResponse<GetPaymentDto>> CreateAsync(CreatePaymentDto dto);
    Task<GenericResponse<bool>> DeleteAsync(int id);
    Task<PagedResponse<GetPaymentDto>> GetByStudentAsync(int studentId, PagedFilter filter);
    Task<GenericResponse<List<DebtorDto>>> GetDebtorsAsync(string? month);
    Task<GenericResponse<List<MonthlyIncomeDto>>> GetIncomeAsync(int year);
}
