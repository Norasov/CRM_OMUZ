using Application.Common;
using Application.DTOs.Payment;
using Application.Interfaces;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[Authorize]
public class PaymentsController(IPaymentService payments) : BaseController
{
    private readonly IPaymentService _payments = payments;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaymentFilter filter) =>
        Result(await _payments.GetAllAsync(filter));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) =>
        Result(await _payments.GetByIdAsync(id));

    [HttpPost]
    [Authorize(Roles = Roles.AdminOrManager)]
    public async Task<IActionResult> Create(CreatePaymentDto dto) =>
        Result(await _payments.CreateAsync(dto));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id) =>
        Result(await _payments.DeleteAsync(id));

    [HttpGet("student/{studentId:int}")]
    public async Task<IActionResult> GetByStudent(int studentId, [FromQuery] PagedFilter filter) =>
        Result(await _payments.GetByStudentAsync(studentId, filter));

    [HttpGet("debtors")]
    public async Task<IActionResult> GetDebtors([FromQuery] string month) =>
        Result(await _payments.GetDebtorsAsync(month));

    [HttpGet("income")]
    [Authorize(Roles = Roles.AdminOrManager)]
    public async Task<IActionResult> GetIncome([FromQuery] int year) =>
        Result(await _payments.GetIncomeAsync(year));
}
