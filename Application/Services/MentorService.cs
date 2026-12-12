using Application.Common;
using Application.DTOs.Mentor;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services;

public class MentorService(IMentorRepository repository) : IMentorService
{
    private readonly IMentorRepository _repository = repository;

    public async Task<PagedResponse<GetMentorDto>> GetAllAsync(MentorFilter filter)
    {
        var (mentors, total) = await _repository.GetPagedAsync(filter);
        var items = mentors.Select(ToDto).ToList();
        return PagedResponse<GetMentorDto>.Create(items, filter.PageNumber, filter.PageSize, total);
    }

    public async Task<GenericResponse<GetMentorDto>> GetByIdAsync(int id)
    {
        var mentor = await _repository.GetByIdAsync(id);
        if (mentor is null)
            return GenericResponse<GetMentorDto>.Fail("Устод ёфт нашуд", 404);

        return GenericResponse<GetMentorDto>.Ok(ToDto(mentor));
    }

    public async Task<GenericResponse<List<GetMentorDto>>> GetByCourseAsync(int courseId)
    {
        var mentors = await _repository.GetByCourseAsync(courseId);
        return GenericResponse<List<GetMentorDto>>.Ok(mentors.Select(ToDto).ToList());
    }

    public async Task<GenericResponse<MentorStatisticsDto>> GetStatisticsAsync(int id)
    {
        var mentor = await _repository.GetByIdAsync(id);
        if (mentor is null)
            return GenericResponse<MentorStatisticsDto>.Fail("Устод ёфт нашуд", 404);

        var studentsCount = mentor.Groups
            .SelectMany(g => g.StudentGroups)
            .Where(sg => sg.IsActive)
            .Select(sg => sg.StudentId)
            .Distinct()
            .Count();

        var dto = new MentorStatisticsDto
        {
            MentorId = mentor.Id,
            FullName = mentor.FullName,
            GroupsCount = mentor.Groups.Count,
            ActiveGroupsCount = mentor.Groups.Count(g => g.Status == GroupStatus.Active),
            StudentsCount = studentsCount
        };
        return GenericResponse<MentorStatisticsDto>.Ok(dto);
    }

    public async Task<GenericResponse<GetMentorDto>> CreateAsync(CreateMentorDto dto)
    {
        var userError = await CheckUserAsync(dto.UserId, null);
        if (userError is not null)
            return GenericResponse<GetMentorDto>.Fail(userError, userError == UserTaken ? 409 : 400);

        var mentor = new Mentor
        {
            FullName = dto.FullName.Trim(),
            Phone = dto.Phone.Trim(),
            Specialization = dto.Specialization.Trim(),
            Salary = dto.Salary,
            UserId = dto.UserId
        };

        await _repository.AddAsync(mentor);
        return GenericResponse<GetMentorDto>.Ok(ToDto(mentor), "Устод сохта шуд", 201);
    }

    public async Task<GenericResponse<GetMentorDto>> UpdateAsync(int id, UpdateMentorDto dto)
    {
        var mentor = await _repository.FindEntityByIdAsync(id);
        if (mentor is null)
            return GenericResponse<GetMentorDto>.Fail("Устод ёфт нашуд", 404);

        var userError = await CheckUserAsync(dto.UserId, id);
        if (userError is not null)
            return GenericResponse<GetMentorDto>.Fail(userError, userError == UserTaken ? 409 : 400);

        mentor.FullName = dto.FullName.Trim();
        mentor.Phone = dto.Phone.Trim();
        mentor.Specialization = dto.Specialization.Trim();
        mentor.Salary = dto.Salary;
        mentor.UserId = dto.UserId;

        await _repository.UpdateAsync(mentor);
        return GenericResponse<GetMentorDto>.Ok(ToDto(mentor), "Маълумоти устод тағйир ёфт");
    }

    public async Task<GenericResponse<bool>> DeleteAsync(int id)
    {
        var mentor = await _repository.FindEntityByIdAsync(id);
        if (mentor is null)
            return GenericResponse<bool>.Fail("Устод ёфт нашуд", 404);

        if (await _repository.HasActiveGroupsAsync(id))
            return GenericResponse<bool>.Fail("Устод гурӯҳи фаъол дорад, аввал гурӯҳро ба устоди дигар диҳед", 409);

        if (mentor.Groups.Count > 0)
            return GenericResponse<bool>.Fail("Устод гурӯҳ дорад, аввал гурӯҳҳоро ба устоди дигар диҳед", 409);

        await _repository.DeleteAsync(mentor);
        return GenericResponse<bool>.Ok(true, "Устод нест карда шуд");
    }

    private const string UserTaken = "Ин корбар аллакай ба устоди дигар пайваст аст";

    private async Task<string?> CheckUserAsync(int? userId, int? mentorId)
    {
        if (!userId.HasValue)
            return null;
        if (!await _repository.IsMentorUserAsync(userId.Value))
            return "Корбар ёфт нашуд ё нақши Mentor надорад";
        if (await _repository.UserIdTakenAsync(userId.Value, mentorId))
            return UserTaken;
        return null;
    }

    private static GetMentorDto ToDto(Mentor mentor) => new()
    {
        Id = mentor.Id,
        FullName = mentor.FullName,
        Phone = mentor.Phone,
        Specialization = mentor.Specialization,
        Salary = mentor.Salary,
        UserId = mentor.UserId,
        GroupsCount = mentor.Groups.Count,
        CreatedAt = mentor.CreatedAt
    };
}
