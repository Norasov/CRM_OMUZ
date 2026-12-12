using Application.Common;
using Application.DTOs.Lead;
using Application.DTOs.Student;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services;

public class LeadService(ILeadRepository leadRepository) : ILeadService
{
    private readonly ILeadRepository _repository = leadRepository;

    public async Task<GenericResponse<GetLeadDto>> AddLeadAsync(CreateLeadDto dto)
    {
        var phone = dto.Phone.Trim();

        if (await _repository.PhoneExistsAsync(phone))
            return GenericResponse<GetLeadDto>.Fail("Лид бо ҳамин телефон аллакай ҳаст", 409);

        if (dto.CourseId.HasValue && !await _repository.CourseExistsAsync(dto.CourseId.Value))
            return GenericResponse<GetLeadDto>.Fail("Курс ёфт нашуд", 404);

        var lead = new Lead()
        {
            FullName = dto.FullName.Trim(),
            Phone = phone,
            Source = dto.Source,
            Comment = dto.Comment,
            CourseId = dto.CourseId
        };

        var res = await _repository.AddLeadAsync(lead);
        if (!res)
            return GenericResponse<GetLeadDto>.Fail("Лид сохта нашуд", 500);

        return GenericResponse<GetLeadDto>.Ok(ToDto(lead), "Лид сохта шуд", 201);
    }

    public async Task<GenericResponse<GetLeadDto>> UpdateLeadAsync(int id, UpdateLeadDto dto)
    {
        var lead = await _repository.GetLeadAsync(id);
        if (lead is null)
            return GenericResponse<GetLeadDto>.Fail("Лид ёфт нашуд", 404);

        var phone = dto.Phone.Trim();

        if (await _repository.PhoneExistsAsync(phone, id))
            return GenericResponse<GetLeadDto>.Fail("Лид бо ҳамин телефон аллакай ҳаст", 409);

        if (dto.CourseId.HasValue && !await _repository.CourseExistsAsync(dto.CourseId.Value))
            return GenericResponse<GetLeadDto>.Fail("Курс ёфт нашуд", 404);

        lead.FullName = dto.FullName.Trim();
        lead.Phone = phone;
        lead.Source = dto.Source;
        lead.Comment = dto.Comment;
        lead.CourseId = dto.CourseId;

        var res = await _repository.UpdateLeadAsync(lead);
        if (!res)
            return GenericResponse<GetLeadDto>.Fail("Лид тағйир дода нашуд", 500);

        return GenericResponse<GetLeadDto>.Ok(ToDto(lead), "Лид тағйир дода шуд");
    }

    public async Task<GenericResponse<GetLeadDto>> UpdateLeadStatusAsync(int id, UpdateLeadStatusDto dto)
    {
        var lead = await _repository.GetLeadAsync(id);
        if (lead is null)
            return GenericResponse<GetLeadDto>.Fail("Лид ёфт нашуд", 404);

        lead.Status = dto.Status;

        var res = await _repository.UpdateLeadAsync(lead);
        if (!res)
            return GenericResponse<GetLeadDto>.Fail("Статус тағйир дода нашуд", 500);

        if (lead.StudentId.HasValue)
            return GenericResponse<GetLeadDto>.Fail("Лид аллакай донишҷӯ шудааст, статусро иваз кардан мумкин нест", 409);

        if (dto.Status == LeadStatus.Enrolled)
            return GenericResponse<GetLeadDto>.Fail("Барои Enrolled «табдил ба донишҷӯ»-ро истифода баред", 400);


        return GenericResponse<GetLeadDto>.Ok(ToDto(lead), "Статуси лид тағйир дода шуд");
    }

    public async Task<GenericResponse<bool>> DeleteLeadAsync(int id)
    {
        var lead = await _repository.GetLeadAsync(id);
        if (lead is null)
            return GenericResponse<bool>.Fail("Лид ёфт нашуд", 404);

        var res = await _repository.DeleteLeadAsync(id);
        return res
            ? GenericResponse<bool>.Ok(true, "Лид нест карда шуд")
            : GenericResponse<bool>.Fail("Лид нест карда нашуд", 500);
    }

    public async Task<GenericResponse<GetLeadDto>> GetLeadAsync(int id)
    {
        var lead = await _repository.GetLeadAsync(id);
        if (lead is null)
            return GenericResponse<GetLeadDto>.Fail("Лид ёфт нашуд", 404);

        return GenericResponse<GetLeadDto>.Ok(ToDto(lead));
    }

    public async Task<PagedResponse<GetLeadDto>> GetLeadsAsync(LeadFilter filter)
    {
        var (leads, totalRecords) = await _repository.GetLeadsAsync(filter);
        var res = leads.Select(ToDto).ToList();

        return PagedResponse<GetLeadDto>.Create(res, filter.PageNumber, filter.PageSize, totalRecords);
    }

    public async Task<GenericResponse<GetStudentDto>> ConvertToStudentAsync(int id)
    {
        var lead = await _repository.GetLeadAsync(id);
        if (lead is null)
            return GenericResponse<GetStudentDto>.Fail("Лид ёфт нашуд", 404);

        if (lead.StudentId.HasValue)
            return GenericResponse<GetStudentDto>.Fail("Ин лид аллакай донишҷӯ шудааст", 409);

        if (await _repository.StudentPhoneExistsAsync(lead.Phone))
            return GenericResponse<GetStudentDto>.Fail("Донишҷӯ бо ҳамин телефон аллакай ҳаст", 409);


        var student = new Student()
        {
            FullName = lead.FullName,
            Phone = lead.Phone
        };

        var res = await _repository.ConvertToStudentAsync(lead, student);
        if (!res)
            return GenericResponse<GetStudentDto>.Fail("Лид ба донишҷӯ табдил дода нашуд", 500);

        var dto = new GetStudentDto()
        {
            Id = student.Id,
            FullName = student.FullName,
            Phone = student.Phone,
            BirthDate = student.BirthDate,
            Address = student.Address,
            IsActive = student.IsActive,
            CreatedAt = student.CreatedAt
        };

        return GenericResponse<GetStudentDto>.Ok(dto, "Лид ба донишҷӯ табдил дода шуд", 201);
    }

    private static GetLeadDto ToDto(Lead lead) => new GetLeadDto()
    {
        Id = lead.Id,
        FullName = lead.FullName,
        Phone = lead.Phone,
        Source = lead.Source,
        Status = lead.Status,
        Comment = lead.Comment,
        CourseId = lead.CourseId,
        StudentId = lead.StudentId,
        CreatedAt = lead.CreatedAt
    };
}