using Application.Common;
using Application.DTOs.Group;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services;

public class GroupService(
    IGroupRepository groupRepository,
    ICourseRepository courseRepository,
    IMentorRepository mentorRepository) : IGroupService
{
    private readonly IGroupRepository _groupRepository = groupRepository;
    private readonly ICourseRepository _courseRepository = courseRepository;
    private readonly IMentorRepository _mentorRepository = mentorRepository;

    public async Task<GenericResponse<List<GetGroupDto>>> GetAllAsync(GroupStatus? status = null, int? mentorUserId = null)
    {
        var scope = await ResolveMentorScopeAsync(mentorUserId);
        var groups = (await _groupRepository.GetAllAsync())
            .Where(g => scope.CanSee(g))
            .ToList();
        if (status.HasValue)
        {
            groups = groups.Where(g => g.Status == status.Value).ToList();
        }

        var dtos = groups
            .OrderByDescending(g => g.Id)
            .Select(MapToDto)
            .ToList();

        return GenericResponse<List<GetGroupDto>>.Ok(dtos);
    }

    public async Task<GenericResponse<GetGroupDto>> GetByIdAsync(int id, int? mentorUserId = null)
    {
        var group = await _groupRepository.GetByIdAsync(id);
        if (group is null)
        {
            return GenericResponse<GetGroupDto>.Fail("Гурӯҳ ёфт нашуд.", 404);
        }

        var scope = await ResolveMentorScopeAsync(mentorUserId);
        if (!scope.CanSee(group))
        {
            return GenericResponse<GetGroupDto>.Fail("Ин гурӯҳи шумо нест.", 403);
        }

        return GenericResponse<GetGroupDto>.Ok(MapToDto(group));
    }

    public async Task<GenericResponse<List<GetGroupDto>>> GetByCourseIdAsync(int courseId, int? mentorUserId = null)
    {
        var course = await _courseRepository.GetByIdAsync(courseId);
        if (course is null)
        {
            return GenericResponse<List<GetGroupDto>>.Fail("Курс ёфт нашуд.", 404);
        }

        var scope = await ResolveMentorScopeAsync(mentorUserId);
        var groups = await _groupRepository.GetAllAsync();
        var dtos = groups
            .Where(g => g.CourseId == courseId && scope.CanSee(g))
            .Select(MapToDto)
            .ToList();

        return GenericResponse<List<GetGroupDto>>.Ok(dtos);
    }

    public async Task<GenericResponse<List<GetGroupDto>>> GetByMentorIdAsync(int mentorId, int? mentorUserId = null)
    {
        var scope = await ResolveMentorScopeAsync(mentorUserId);
        if (scope.Restricted && scope.MentorId != mentorId)
        {
            return GenericResponse<List<GetGroupDto>>.Fail("Шумо танҳо гурӯҳҳои худро дида метавонед.", 403);
        }

        var mentor = await _mentorRepository.GetByIdAsync(mentorId);
        if (mentor is null)
        {
            return GenericResponse<List<GetGroupDto>>.Fail("Устод (Mentor) ёфт нашуд.", 404);
        }

        var groups = await _groupRepository.GetAllAsync();
        var dtos = groups
            .Where(g => g.MentorId == mentorId)
            .Select(MapToDto)
            .ToList();

        return GenericResponse<List<GetGroupDto>>.Ok(dtos);
    }

    public async Task<GenericResponse<List<GetGroupDto>>> GetScheduleAsync(int? mentorUserId = null)
    {
        var scope = await ResolveMentorScopeAsync(mentorUserId);
        var groups = await _groupRepository.GetAllAsync();
        var schedule = groups
            .Where(g => g.Status != GroupStatus.Finished && scope.CanSee(g))
            .OrderBy(g => g.StartTime)
            .ThenBy(g => g.Name)
            .Select(MapToDto)
            .ToList();

        return GenericResponse<List<GetGroupDto>>.Ok(schedule);
    }

    public async Task<GenericResponse<GetGroupDto>> CreateAsync(CreateGroupDto dto)
    {
        var initialStatus = dto.Status;

        var validationError = await ValidateGroupAsync(
            dto.CourseId,
            dto.MentorId,
            dto.LessonDays,
            dto.StartTime,
            dto.EndTime,
            dto.Room,
            initialStatus,
            excludeGroupId: null);

        if (validationError is { } error)
        {
            return GenericResponse<GetGroupDto>.Fail(error.Message, error.Code);
        }

        var group = new Group
        {
            Name = dto.Name.Trim(),
            CourseId = dto.CourseId,
            MentorId = dto.MentorId,
            LessonDays = dto.LessonDays,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            Room = dto.Room.Trim(),
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            MaxStudents = dto.MaxStudents,
            Status = initialStatus
        };

        await _groupRepository.AddAsync(group);
        return GenericResponse<GetGroupDto>.Ok(MapToDto(group), "Гурӯҳ бомуваффақият сохта шуд.");
    }

    public async Task<GenericResponse<GetGroupDto>> UpdateAsync(int id, UpdateGroupDto dto)
    {
        var group = await _groupRepository.GetByIdAsync(id);
        if (group is null)
        {
            return GenericResponse<GetGroupDto>.Fail("Гурӯҳ ёфт нашуд.", 404);
        }

        var validationError = await ValidateGroupAsync(
            dto.CourseId,
            dto.MentorId,
            dto.LessonDays,
            dto.StartTime,
            dto.EndTime,
            dto.Room,
            group.Status,
            excludeGroupId: group.Id);

        if (validationError is { } error)
        {
            return GenericResponse<GetGroupDto>.Fail(error.Message, error.Code);
        }

        group.Name = dto.Name.Trim();
        group.CourseId = dto.CourseId;
        group.MentorId = dto.MentorId;
        group.LessonDays = dto.LessonDays;
        group.StartTime = dto.StartTime;
        group.EndTime = dto.EndTime;
        group.Room = dto.Room.Trim();
        group.StartDate = dto.StartDate;
        group.EndDate = dto.EndDate;
        group.MaxStudents = dto.MaxStudents;

        var updated = await _groupRepository.UpdateAsync(group);
        if (!updated)
        {
            return GenericResponse<GetGroupDto>.Fail("Гурӯҳ навсозӣ нашуд.", 400);
        }

        return GenericResponse<GetGroupDto>.Ok(MapToDto(group), "Гурӯҳ навсозӣ шуд.");
    }

    public async Task<GenericResponse<GetGroupDto>> ChangeStatusAsync(int id, GroupStatus newStatus)
    {
        var group = await _groupRepository.GetByIdAsync(id);
        if (group is null)
        {
            return GenericResponse<GetGroupDto>.Fail("Гурӯҳ ёфт нашуд.", 404);
        }

        if (group.Status == newStatus)
        {
            return GenericResponse<GetGroupDto>.Ok(MapToDto(group), "Статус аллакай ҳамин аст.");
        }

        if (!IsValidStatusTransition(group.Status, newStatus))
        {
            return GenericResponse<GetGroupDto>.Fail(
                $"Гузариш аз статус '{group.Status}' ба '{newStatus}' иҷозат дода намешавад.",
                400);
        }

        if (newStatus == GroupStatus.Active)
        {
            var conflictError = await CheckScheduleConflictsAsync(
                group.MentorId,
                group.LessonDays,
                group.StartTime,
                group.EndTime,
                group.Room,
                excludeGroupId: group.Id);

            if (conflictError is { } error)
            {
                return GenericResponse<GetGroupDto>.Fail(error.Message, error.Code);
            }
        }

        group.Status = newStatus;
        var updated = await _groupRepository.UpdateAsync(group);
        if (!updated)
        {
            return GenericResponse<GetGroupDto>.Fail("Статус тағйир дода нашуд.", 400);
        }

        return GenericResponse<GetGroupDto>.Ok(MapToDto(group), "Статуси гурӯҳ навсозӣ шуд.");
    }

    public async Task<GenericResponse<bool>> DeleteAsync(int id)
    {
        var group = await _groupRepository.GetByIdAsync(id);
        if (group is null)
        {
            return GenericResponse<bool>.Fail("Гурӯҳ ёфт нашуд.", 404);
        }

        var hasStudents = await _groupRepository.HasStudentsAsync(id);
        var hasPayments = await _groupRepository.HasPaymentsAsync(id);
        var hasAttendance = await _groupRepository.HasAttendanceAsync(id);

        if (hasStudents || hasPayments || hasAttendance)
        {
            return GenericResponse<bool>.Fail(
                "Гурӯҳ дорои донишҷӯ, пардохт ё давомот аст. Нест кардан мумкин нест — гурӯҳро тавассути PATCH status ба ҳолати Finished гузаронед.",
                409);
        }

        var deleted = await _groupRepository.DeleteAsync(group);
        if (!deleted)
        {
            return GenericResponse<bool>.Fail("Гурӯҳ нест карда нашуд.", 400);
        }

        return GenericResponse<bool>.Ok(true, "Гурӯҳ бомуваффақият нест карда шуд.");
    }

    private async Task<(int Code, string Message)?> ValidateGroupAsync(
        int courseId,
        int mentorId,
        WeekDays lessonDays,
        TimeOnly startTime,
        TimeOnly endTime,
        string room,
        GroupStatus status,
        int? excludeGroupId)
    {
        if (startTime >= endTime)
        {
            return (400, "Вақти оғоз бояд аз вақти анҷом пештар бошад.");
        }

        var course = await _courseRepository.GetByIdAsync(courseId);
        if (course is null)
        {
            return (404, "Курс ёфт нашуд.");
        }

        var mentor = await _mentorRepository.GetByIdAsync(mentorId);
        if (mentor is null)
        {
            return (404, "Устод (Mentor) ёфт нашуд.");
        }

        if (status == GroupStatus.Active)
        {
            var conflictError = await CheckScheduleConflictsAsync(
                mentorId,
                lessonDays,
                startTime,
                endTime,
                room,
                excludeGroupId);

            if (conflictError is { } error)
            {
                return error;
            }
        }

        return null;
    }

    private async Task<(int Code, string Message)?> CheckScheduleConflictsAsync(
        int mentorId,
        WeekDays lessonDays,
        TimeOnly startTime,
        TimeOnly endTime,
        string room,
        int? excludeGroupId)
    {
        var normalizedRoom = room.Trim();
        var activeGroups = (await _groupRepository.GetAllAsync())
            .Where(g => g.Status == GroupStatus.Active && (!excludeGroupId.HasValue || g.Id != excludeGroupId.Value));

        foreach (var other in activeGroups)
        {
            var sameDays = (other.LessonDays & lessonDays) != WeekDays.None;
            var overlapsTime = startTime < other.EndTime && endTime > other.StartTime;

            if (!sameDays || !overlapsTime)
            {
                continue;
            }

            if (other.MentorId == mentorId)
            {
                return (409, $"Ихтилофи ҷадвал: устод дар ин вақт дар гурӯҳи '{other.Name}' дарс дорад.");
            }

            if (string.Equals(other.Room.Trim(), normalizedRoom, StringComparison.OrdinalIgnoreCase))
            {
                return (409, $"Ихтилофи ҷадвал: утоқи '{other.Room}' дар ин вақт банд аст.");
            }
        }

        return null;
    }

    private async Task<MentorScope> ResolveMentorScopeAsync(int? mentorUserId)
    {
        if (mentorUserId is null)
        {
            return MentorScope.All;
        }

        var mentor = await _mentorRepository.GetByUserIdAsync(mentorUserId.Value);
        return new MentorScope(true, mentor?.Id);
    }

    private sealed record MentorScope(bool Restricted, int? MentorId)
    {
        public static readonly MentorScope All = new(false, null);

        public bool CanSee(Group group) => !Restricted || group.MentorId == MentorId;
    }

    private static bool IsValidStatusTransition(GroupStatus current, GroupStatus next) =>
        (current, next) switch
        {
            (GroupStatus.Waiting, GroupStatus.Active) => true,
            (GroupStatus.Waiting, GroupStatus.Finished) => true,
            (GroupStatus.Active, GroupStatus.Finished) => true,
            _ => false
        };

    private static GetGroupDto MapToDto(Group group) => new()
    {
        Id = group.Id,
        Name = group.Name,
        CourseId = group.CourseId,
        MentorId = group.MentorId,
        LessonDays = group.LessonDays,
        StartTime = group.StartTime,
        EndTime = group.EndTime,
        Room = group.Room,
        StartDate = group.StartDate,
        EndDate = group.EndDate,
        MaxStudents = group.MaxStudents,
        Status = group.Status
    };
}
