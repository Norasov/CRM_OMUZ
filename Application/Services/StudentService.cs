using Application.Common;
using Application.DTOs.Student;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class StudentService(IStudentRepository studentRepository) : IStudentService
{
    private readonly IStudentRepository _repository = studentRepository;

        public async Task<GenericResponse<GetStudentDto>> AddStudentAsync(CreateStudentDto dto)
    {
        var phone = dto.Phone.Trim();

        if (await _repository.PhoneExistsAsync(phone))
            return GenericResponse<GetStudentDto>.Fail("Донишҷӯ бо ҳамин телефон аллакай ҳаст", 409);

        var student = new Student()
        {
            FullName = dto.FullName.Trim(),
            Phone = phone,
            BirthDate = dto.BirthDate,
            Address = dto.Address
        };

        var res = await _repository.AddStudentAsync(student);
        if (!res)
            return GenericResponse<GetStudentDto>.Fail("Донишҷӯ сохта нашуд", 500);
        return GenericResponse<GetStudentDto>.Ok(ToDto(student), "Донишҷӯ сохта шуд", 201);
    }

    public async Task<GenericResponse<GetStudentDto>> UpdateStudentAsync(int id, UpdateStudentDto dto)
    {
        var student = await _repository.GetStudentAsync(id);
        if (student is null)
            return GenericResponse<GetStudentDto>.Fail("Донишҷӯ ёфт нашуд", 404);

        var phone = dto.Phone.Trim();

        if (await _repository.PhoneExistsAsync(phone, id))
            return GenericResponse<GetStudentDto>.Fail("Донишҷӯ бо ҳамин телефон аллакай ҳаст", 409);

        student.FullName = dto.FullName.Trim();
        student.Phone = phone;
        student.BirthDate = dto.BirthDate;
        student.Address = dto.Address;

        var res = await _repository.UpdateStudentAsync(student);
        if (!res)
            return GenericResponse<GetStudentDto>.Fail("Донишҷӯ тағйир дода нашуд", 500);
        return GenericResponse<GetStudentDto>.Ok(ToDto(student), "Донишҷӯ тағйир дода шуд");
    }

    public async Task<GenericResponse<bool>> DeleteStudentAsync(int id)
    {
        var student = await _repository.GetStudentAsync(id);
        if (student is null)
            return GenericResponse<bool>.Fail("Донишҷӯ ёфт нашуд", 404);
        if (!student.IsActive)
            return GenericResponse<bool>.Fail("Донишҷӯ аллакай ғайрифаъол аст", 400);

        if (await _repository.HasActiveGroupsAsync(id))
            return GenericResponse<bool>.Fail("Донишҷӯ дар гурӯҳ таҳсил мекунад, аввал ӯро аз гурӯҳ хориҷ кунед", 409);
            
        var res = await _repository.DeleteStudentAsync(id);
        return res
        ? GenericResponse<bool>.Ok(true, "Донишҷӯ ғайрифаъол шуд")
        : GenericResponse<bool>.Fail("Донишҷӯ ғайрифаъол нашуд", 500);
    }

    public async Task<GenericResponse<GetStudentDto>> ActivateStudentAsync(int id)
    {
        var student = await _repository.GetStudentAsync(id);
        if (student is null)
            return GenericResponse<GetStudentDto>.Fail("Донишҷӯ ёфт нашуд", 404);
        if (student.IsActive)
            return GenericResponse<GetStudentDto>.Fail("Донишҷӯ аллакай фаъол аст", 400);

        student.IsActive = true;
        var res = await _repository.UpdateStudentAsync(student);
        return res
            ? GenericResponse<GetStudentDto>.Ok(ToDto(student), "Донишҷӯ фаъол шуд")
            : GenericResponse<GetStudentDto>.Fail("Донишҷӯ фаъол нашуд", 500);
    }

    public async Task<GenericResponse<GetStudentDto>> GetStudentAsync(int id)
    {
        var student = await _repository.GetStudentAsync(id);
        if (student is null)
            return GenericResponse<GetStudentDto>.Fail("Донишҷӯ ёфт нашуд", 404);
        return GenericResponse<GetStudentDto>.Ok(ToDto(student));
    }

    public async Task<GenericResponse<StudentProfileDto>> GetStudentProfileAsync(int id)
    {
        var student = await _repository.GetStudentProfileAsync(id);
        if (student is null)
            return GenericResponse<StudentProfileDto>.Fail("Донишҷӯ ёфт нашуд", 404);

        var profile = new StudentProfileDto()
        {
            Id = student.Id,
            FullName = student.FullName,
            Phone = student.Phone,
            BirthDate = student.BirthDate,
            Address = student.Address,
            IsActive = student.IsActive,
            CreatedAt = student.CreatedAt,
            Groups = student.StudentGroups.Select(sg => new StudentProfileGroupDto()
            {
                GroupId = sg.GroupId,
                GroupName = sg.Group.Name,
                CourseName = sg.Group.Course.Name,
                JoinedAt = sg.JoinedAt,
                IsActive = sg.IsActive
            }).ToList(),
            Payments = student.Payments.OrderByDescending(p => p.PaidAt).Select(p => new StudentProfilePaymentDto()
            {
                Id = p.Id,
                GroupId = p.GroupId,
                Amount = p.Amount,
                ForMonth = p.ForMonth,
                Method = p.Method,
                PaidAt = p.PaidAt
            }).ToList(),
            Attendances = student.Attendances.OrderByDescending(a => a.LessonDate).Select(a => new StudentProfileAttendanceDto()
            {
                GroupId = a.GroupId,
                LessonDate = a.LessonDate,
                Status = a.Status
            }).ToList()
        };

        return GenericResponse<StudentProfileDto>.Ok(profile);
    }

    public async Task<PagedResponse<GetStudentDto>> GetStudentsAsync(StudentFilter filter)
    {
        var (students, totalRecords) = await _repository.GetStudentsAsync(filter);
        var res = students.Select(ToDto).ToList();

        return PagedResponse<GetStudentDto>.Create(res, filter.PageNumber, filter.PageSize, totalRecords);
    }

    private static GetStudentDto ToDto(Student student) => new GetStudentDto()
    {
        Id = student.Id,
        FullName = student.FullName,
        Phone = student.Phone,
        BirthDate = student.BirthDate,
        Address = student.Address,
        IsActive = student.IsActive,
        CreatedAt = student.CreatedAt
    };
}