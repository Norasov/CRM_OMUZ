using Application.Common;
using Application.DTOs.Group;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services;

public class GroupService(IGroupRepository groupRepository) : IGroupService
{
    private readonly IGroupRepository _groupRepository = groupRepository;

    public async Task<GenericResponse<List<GetGroupDto>>> GetAllAsync(GroupStatus? status = null)
    {
        var groups = await _groupRepository.GetAllAsync(status);
        var dtos = groups.Select(MapToDto).ToList();

        return GenericResponse<List<GetGroupDto>>.Ok(dtos);
    }

    public async Task<GenericResponse<GetGroupDto>> GetByIdAsync(int id)
    {
        var group = await _groupRepository.GetByIdAsync(id);
        if (group is null)
        {
            return GenericResponse<GetGroupDto>.Fail("Гурӯҳ ёфт нашуд.", 404);
        }

        return GenericResponse<GetGroupDto>.Ok(MapToDto(group));
    }

    public async Task<GenericResponse<List<GetGroupDto>>> GetByCourseIdAsync(int courseId)
    {
        var groups = await _groupRepository.GetByCourseIdAsync(courseId);
        var dtos = groups.Select(MapToDto).ToList();

        return GenericResponse<List<GetGroupDto>>.Ok(dtos);
    }

    public async Task<GenericResponse<List<GetGroupDto>>> GetByMentorIdAsync(int mentorId)
    {
        var groups = await _groupRepository.GetByMentorIdAsync(mentorId);
        var dtos = groups.Select(MapToDto).ToList();

        return GenericResponse<List<GetGroupDto>>.Ok(dtos);
    }

    public async Task<GenericResponse<List<GetGroupDto>>> GetScheduleAsync()
    {
        var groups = await _groupRepository.GetAllAsync();
        var schedule = groups
            .OrderBy(g => g.StartTime)
            .ThenBy(g => g.Name)
            .Select(MapToDto)
            .ToList();

        return GenericResponse<List<GetGroupDto>>.Ok(schedule);
    }

    public async Task<GenericResponse<GetGroupDto>> CreateAsync(CreateGroupDto dto)
    {
        var validationError = await ValidateGroupAsync(
            dto.CourseId,
            dto.MentorId,
            dto.LessonDays,
            dto.StartTime,
            dto.EndTime,
            dto.Room,
            dto.Status,
            excludeGroupId: null);

        if (validationError is not null)
        {
            return GenericResponse<GetGroupDto>.Fail(validationError.Message, validationError.Code);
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
            Status = dto.Status,
            MaxStudents = dto.MaxStudents
        };

        var created = await _groupRepository.AddAsync(group);
        if (!created)
        {
            return GenericResponse<GetGroupDto>.Fail("Гурӯҳ сохта нашуд.", 400);
        }

        return GenericResponse<GetGroupDto>.Ok(MapToDto(group), "Гурӯҳ бомуваффақият сохта шуд.", 201);
    }

    public async Task<GenericResponse<GetGroupDto>> UpdateAsync(int id, UpdateGroupDto dto)
    {
        var group = await _groupRepository.GetByIdAsync(id);
        if (group is null)
        {
            return GenericResponse<GetGroupDto>.Fail("Гурӯҳ ёфт нашуд.", 404);
        }

        if (!IsValidStatusTransition(group.Status, dto.Status))
        {
            return GenericResponse<GetGroupDto>.Fail(
                $"Гузариш аз статуси {group.Status} ба {dto.Status} мумкин нест.",
                400);
        }

        var validationError = await ValidateGroupAsync(
            dto.CourseId,
            dto.MentorId,
            dto.LessonDays,
            dto.StartTime,
            dto.EndTime,
            dto.Room,
            dto.Status,
            excludeGroupId: group.Id);

        if (validationError is not null)
        {
            return GenericResponse<GetGroupDto>.Fail(validationError.Message, validationError.Code);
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
        group.Status = dto.Status;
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

        if (!IsValidStatusTransition(group.Status, newStatus))
        {
            return GenericResponse<GetGroupDto>.Fail(
                $"Тағйири статус аз {group.Status} ба {newStatus} манъ аст.",
                400);
        }

        if (newStatus == GroupStatus.Active)
        {
            var hasConflict = await _groupRepository.HasConflictAsync(
                group.Room,
                group.MentorId,
                group.LessonDays,
                group.StartTime,
                group.EndTime,
                group.Id);

            if (hasConflict)
            {
                return GenericResponse<GetGroupDto>.Fail(
                    "Дар ин рӯз ва вақт утоқ ё устод дар гурӯҳи дигари фаъол банд аст.",
                    409);
            }
        }

        group.Status = newStatus;
        var updated = await _groupRepository.UpdateAsync(group);
        if (!updated)
        {
            return GenericResponse<GetGroupDto>.Fail("Статуси гурӯҳ тағйир наёфт.", 400);
        }

        return GenericResponse<GetGroupDto>.Ok(MapToDto(group), "Статуси гурӯҳ тағйир ёфт.");
    }

    public async Task<GenericResponse<bool>> DeleteAsync(int id)
    {
        var group = await _groupRepository.GetByIdAsync(id);
        if (group is null)
        {
            return GenericResponse<bool>.Fail("Гурӯҳ ёфт нашуд.", 404);
        }

        group.Status = GroupStatus.Finished;
        var updated = await _groupRepository.UpdateAsync(group);
        if (!updated)
        {
            return GenericResponse<bool>.Fail("Гурӯҳ нест карда нашуд.", 400);
        }

        return GenericResponse<bool>.Ok(true, "Гурӯҳ ба ҳолати Finished гузаронида шуд.");
    }

    private record ValidationError(string Message, int Code);

    private async Task<ValidationError?> ValidateGroupAsync(
        int courseId,
        int mentorId,
        WeekDays lessonDays,
        TimeOnly startTime,
        TimeOnly endTime,
        string room,
        GroupStatus status,
        int? excludeGroupId)
    {
        if (!await _groupRepository.CourseExistsAsync(courseId))
        {
            return new ValidationError("Курси интихобшуда ёфт нашуд.", 404);
        }

        if (!await _groupRepository.MentorExistsAsync(mentorId))
        {
            return new ValidationError("Устоди интихобшуда ёфт нашуд.", 404);
        }

        if (lessonDays == WeekDays.None)
        {
            return new ValidationError("Ҳадди ақал як рӯзи дарс (LessonDays) бояд интихоб шавад.", 400);
        }

        if (startTime >= endTime)
        {
            return new ValidationError("Вақти оғоз (StartTime) бояд аз вақти анҷом (EndTime) пештар бошад.", 400);
        }

        if (status == GroupStatus.Active)
        {
            var hasConflict = await _groupRepository.HasConflictAsync(
                room,
                mentorId,
                lessonDays,
                startTime,
                endTime,
                excludeGroupId);

            if (hasConflict)
            {
                return new ValidationError("Дар ин рӯз ва вақт утоқ ё устод дар гурӯҳи дигари фаъол банд аст.", 409);
            }
        }

        return null;
    }

    private static bool IsValidStatusTransition(GroupStatus currentStatus, GroupStatus nextStatus)
    {
        if (currentStatus == nextStatus)
        {
            return true;
        }

        return (currentStatus, nextStatus) switch
        {
            (GroupStatus.Waiting, GroupStatus.Active) => true,
            (GroupStatus.Waiting, GroupStatus.Finished) => true,
            (GroupStatus.Active, GroupStatus.Finished) => true,
            _ => false
        };
    }

    private static GetGroupDto MapToDto(Group group)
    {
        return new GetGroupDto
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
            Status = group.Status,
            MaxStudents = group.MaxStudents
        };
    }
}