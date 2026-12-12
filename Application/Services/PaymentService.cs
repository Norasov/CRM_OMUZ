using System.Globalization;
using Application.Common;
using Application.DTOs.Payment;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class PaymentService(IPaymentRepository repository) : IPaymentService
{
    private readonly IPaymentRepository _repository = repository;

    public async Task<PagedResponse<GetPaymentDto>> GetAllAsync(PaymentFilter filter)
    {
        var (items, total) = await _repository.GetPagedAsync(filter);
        return PagedResponse<GetPaymentDto>.Create(items, filter.PageNumber, filter.PageSize, total);
    }

    public async Task<GenericResponse<GetPaymentDto>> GetByIdAsync(int id)
    {
        var payment = await _repository.GetByIdAsync(id);
        return payment is null
            ? GenericResponse<GetPaymentDto>.Fail("Пардохт ёфт нашуд", 404)
            : GenericResponse<GetPaymentDto>.Ok(payment);
    }

    public async Task<GenericResponse<GetPaymentDto>> CreateAsync(CreatePaymentDto dto)
    {
        if (!await _repository.StudentExistsAsync(dto.StudentId))
            return GenericResponse<GetPaymentDto>.Fail("Донишҷӯ ёфт нашуд", 404);
        if (!await _repository.GroupExistsAsync(dto.GroupId))
            return GenericResponse<GetPaymentDto>.Fail("Гурӯҳ ёфт нашуд", 404);
        if (!await _repository.StudentIsActiveInGroupAsync(dto.StudentId, dto.GroupId))
            return GenericResponse<GetPaymentDto>.Fail("Донишҷӯ дар ин гурӯҳ фаъол нест", 400);
        if (dto.Amount <= 0)
            return GenericResponse<GetPaymentDto>.Fail("Маблағи пардохт бояд зиёдтар аз 0 бошад", 400);
        if (!IsValidMonth(dto.ForMonth))
            return GenericResponse<GetPaymentDto>.Fail("Формати моҳи пардохт бояд yyyy-MM бошад", 400);

        var payment = new Payment
        {
            StudentId = dto.StudentId,
            GroupId = dto.GroupId,
            Amount = dto.Amount,
            ForMonth = dto.ForMonth,
            Method = dto.Method,
            PaidAt = dto.PaidAt?.ToUniversalTime() ?? DateTime.UtcNow,
            Comment = dto.Comment?.Trim()
        };

        await _repository.AddAsync(payment);
        var created = await _repository.GetByIdAsync(payment.Id);
        return GenericResponse<GetPaymentDto>.Ok(created!, "Пардохт қабул шуд", 201);
    }

    public async Task<GenericResponse<bool>> DeleteAsync(int id)
    {
        var payment = await _repository.FindEntityByIdAsync(id);
        if (payment is null)
            return GenericResponse<bool>.Fail("Пардохт ёфт нашуд", 404);

        await _repository.DeleteAsync(payment);
        return GenericResponse<bool>.Ok(true, "Пардохт нест шуд");
    }

    public async Task<PagedResponse<GetPaymentDto>> GetByStudentAsync(int studentId, PagedFilter filter)
    {
        var paymentFilter = new PaymentFilter
        {
            StudentId = studentId,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
        var (items, total) = await _repository.GetPagedAsync(paymentFilter);
        return PagedResponse<GetPaymentDto>.Create(items, filter.PageNumber, filter.PageSize, total);
    }

    public async Task<GenericResponse<List<DebtorDto>>> GetDebtorsAsync(string? month)
    {
        if (!IsValidMonth(month))
            return GenericResponse<List<DebtorDto>>.Fail("Формати моҳ бояд yyyy-MM бошад", 400);
        var debtors = await _repository.GetDebtorsAsync(month!);
        return GenericResponse<List<DebtorDto>>.Ok(debtors);
    }

    public async Task<GenericResponse<List<MonthlyIncomeDto>>> GetIncomeAsync(int year)
    {
        if (year < 2000 || year > 2100)
            return GenericResponse<List<MonthlyIncomeDto>>.Fail("Соли нодуруст", 400);
        var income = await _repository.GetIncomeAsync(year);
        return GenericResponse<List<MonthlyIncomeDto>>.Ok(income);
    }

    private static bool IsValidMonth(string? month) =>
        DateTime.TryParseExact(month, "yyyy-MM", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out _);
}
