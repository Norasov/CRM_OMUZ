using Application.Common;
using Application.DTOs.Attendance;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services;

public class AttendanceService(IAttendanceRepository repository, IMentorRepository mentorRepository) : IAttendanceService
{
    private readonly IAttendanceRepository _repository = repository;
    private readonly IMentorRepository _mentorRepository = mentorRepository;

    private const string NotMyGroup = "Ин гурӯҳи шумо нест";

    public async Task<GenericResponse<List<GetAttendanceDto>>> CreateAsync(CreateGroupAttendanceDto dto, int userId, bool isMentor)
    {
        // a) гурӯҳ ҳаст?
        var group = await _repository.GetGroupAsync(dto.GroupId);
        if (group is null)
            return GenericResponse<List<GetAttendanceDto>>.Fail("Гурӯҳ ёфт нашуд", 404);

        // b) гурӯҳ фаъол аст?
        if (group.Status != GroupStatus.Active)
            return GenericResponse<List<GetAttendanceDto>>.Fail("Гурӯҳ фаъол нест", 400);

        // c) санаи оянда не
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (dto.LessonDate > today)
            return GenericResponse<List<GetAttendanceDto>>.Fail("Давомоти рӯзи ояндаро гирифтан мумкин нест", 400);

        // d) рӯзи ҳафта ба рӯзҳои дарси гурӯҳ рост меояд?
        var weekDay = ToWeekDay(dto.LessonDate);
        if (!group.LessonDays.HasFlag(weekDay))
            return GenericResponse<List<GetAttendanceDto>>.Fail("Дар ин рӯз гурӯҳ дарс надорад", 400);

        // e) устод фақат гурӯҳи худро
        if (await IsNotMyGroupAsync(group.MentorId, userId, isMentor))
            return GenericResponse<List<GetAttendanceDto>>.Fail(NotMyGroup, 403);

        // f) ҳар донишҷӯ бояд дар гурӯҳ фаъол бошад
        var activeIds = await _repository.GetActiveStudentIdsAsync(dto.GroupId);
        foreach (var item in dto.Students)
        {
            if (!activeIds.Contains(item.StudentId))
                return GenericResponse<List<GetAttendanceDto>>.Fail($"Донишҷӯ (Id: {item.StudentId}) дар ин гурӯҳ нест", 400);
        }

        // g) upsert: ҳаст -> Status иваз, нест -> нав
        var existing = await _repository.FindEntitiesAsync(dto.GroupId, dto.LessonDate);
        var newItems = new List<Attendance>();

        foreach (var item in dto.Students)
        {
            var found = existing.FirstOrDefault(a => a.StudentId == item.StudentId);
            if (found is not null)
            {
                found.Status = item.Status;
            }
            else
            {
                newItems.Add(new Attendance
                {
                    StudentId = item.StudentId,
                    GroupId = dto.GroupId,
                    LessonDate = dto.LessonDate,
                    Status = item.Status
                });
            }
        }

        _repository.AddRange(newItems);
        await _repository.SaveChangesAsync();

        // Аз нав мехонем, то номи донишҷӯ ва гурӯҳ дар ҷавоб бошад
        var studentIds = dto.Students.Select(s => s.StudentId).ToList();
        var saved = await _repository.GetByGroupAndDateWithNamesAsync(dto.GroupId, dto.LessonDate, studentIds);
        return GenericResponse<List<GetAttendanceDto>>.Ok(saved.Select(ToDto).ToList(), "Давомот сабт шуд");
    }

    public async Task<GenericResponse<List<GetAttendanceDto>>> GetByGroupAsync(int groupId, DateOnly? date, int userId, bool isMentor)
    {
        var group = await _repository.GetGroupAsync(groupId);
        if (group is null)
            return GenericResponse<List<GetAttendanceDto>>.Fail("Гурӯҳ ёфт нашуд", 404);

        if (await IsNotMyGroupAsync(group.MentorId, userId, isMentor))
            return GenericResponse<List<GetAttendanceDto>>.Fail(NotMyGroup, 403);

        var items = await _repository.GetByGroupAsync(groupId, date);
        return GenericResponse<List<GetAttendanceDto>>.Ok(items.Select(ToDto).ToList());
    }

    public async Task<GenericResponse<List<GetAttendanceDto>>> GetByStudentAsync(int studentId)
    {
        var student = await _repository.GetStudentAsync(studentId);
        if (student is null)
            return GenericResponse<List<GetAttendanceDto>>.Fail("Донишҷӯ ёфт нашуд", 404);

        var items = await _repository.GetByStudentAsync(studentId);
        return GenericResponse<List<GetAttendanceDto>>.Ok(items.Select(ToDto).ToList());
    }

    public async Task<GenericResponse<AttendancePercentDto>> GetPercentAsync(int studentId)
    {
        var student = await _repository.GetStudentAsync(studentId);
        if (student is null)
            return GenericResponse<AttendancePercentDto>.Fail("Донишҷӯ ёфт нашуд", 404);

        var items = await _repository.GetByStudentAsync(studentId);

        var total = items.Count;
        var present = items.Count(a => a.Status == AttendanceStatus.Present);
        var absent = items.Count(a => a.Status == AttendanceStatus.Absent);
        var late = items.Count(a => a.Status == AttendanceStatus.Late);

        // Late ҳам ҳамчун омада ҳисоб мешавад; 0 дарс бошад, фоиз 0
        var percent = total == 0 ? 0 : Math.Round((present + late) * 100.0 / total, 1);

        var dto = new AttendancePercentDto
        {
            StudentId = student.Id,
            StudentName = student.FullName,
            TotalLessons = total,
            Present = present,
            Absent = absent,
            Late = late,
            Percent = percent
        };
        return GenericResponse<AttendancePercentDto>.Ok(dto);
    }

    public async Task<GenericResponse<GetAttendanceDto>> UpdateAsync(int id, UpdateAttendanceDto dto, int userId, bool isMentor)
    {
        var attendance = await _repository.FindEntityByIdAsync(id);
        if (attendance is null)
            return GenericResponse<GetAttendanceDto>.Fail("Давомот ёфт нашуд", 404);

        if (await IsNotMyGroupAsync(attendance.Group.MentorId, userId, isMentor))
            return GenericResponse<GetAttendanceDto>.Fail(NotMyGroup, 403);

        attendance.Status = dto.Status;
        await _repository.SaveChangesAsync();

        return GenericResponse<GetAttendanceDto>.Ok(ToDto(attendance), "Давомот тағйир ёфт");
    }

    // true = корбар устод аст, вале гурӯҳ аз они ӯ нест
    private async Task<bool> IsNotMyGroupAsync(int groupMentorId, int userId, bool isMentor)
    {
        if (!isMentor)
            return false;

        var mentor = await _mentorRepository.GetByUserIdAsync(userId);
        return mentor is null || groupMentorId != mentor.Id;
    }

    // DayOfWeek-и C#: Sunday = 0, Monday = 1 ... ; WeekDays-и мо: Mon = 1, Tue = 2, Wed = 4 ... Sun = 64
    // Барои ҳамин рӯзро ба рӯзи WeekDays худамон табдил медиҳем
    private static WeekDays ToWeekDay(DateOnly date) => date.DayOfWeek switch
    {
        DayOfWeek.Monday => WeekDays.Mon,
        DayOfWeek.Tuesday => WeekDays.Tue,
        DayOfWeek.Wednesday => WeekDays.Wed,
        DayOfWeek.Thursday => WeekDays.Thu,
        DayOfWeek.Friday => WeekDays.Fri,
        DayOfWeek.Saturday => WeekDays.Sat,
        _ => WeekDays.Sun
    };

    private static GetAttendanceDto ToDto(Attendance a) => new()
    {
        Id = a.Id,
        StudentId = a.StudentId,
        StudentName = a.Student.FullName,
        GroupId = a.GroupId,
        GroupName = a.Group.Name,
        LessonDate = a.LessonDate,
        Status = a.Status
    };
}
