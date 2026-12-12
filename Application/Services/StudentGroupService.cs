using System.Net;
using Application.Common;
using Application.DTOs.StudentGroup;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services;

public class StudentGroupService(
    IStudentGroupRepository studentGroupRepository) : IStudentGroupService
{
    private readonly IStudentGroupRepository _repository = studentGroupRepository;

    private static GetStudentGroupDto MapToDto(StudentGroup s) => new()
    {
        Id = s.Id,
        StudentId = s.StudentId,
        StudentFullName = s.Student?.FullName ?? string.Empty,
        GroupId = s.GroupId,
        GroupName = s.Group?.Name ?? string.Empty,
        JoinedAt = s.JoinedAt,
        IsActive = s.IsActive
    };

    public async Task<GenericResponse<GetStudentGroupDto>> AddAsync(AddStudentGroupDto dto)
    {
        if (!await _repository.StudentExistsAsync(dto.StudentId))
            return GenericResponse<GetStudentGroupDto>.Fail("Донишҷӯ ёфт нашуд", 404);

        var group = await _repository.GetGroupByIdAsync(dto.GroupId);
        if (group is null)
            return GenericResponse<GetStudentGroupDto>.Fail("Гурӯҳ ёфт нашуд", 404);
        if (group.Status == GroupStatus.Finished)
            return GenericResponse<GetStudentGroupDto>.Fail("Гурӯҳ ба охир расидааст, донишҷӯ илова карда намешавад", 400);

        var existing = await _repository.GetByStudentAndGroupAsync(dto.StudentId, dto.GroupId);
        if (existing is not null && existing.IsActive)
            return GenericResponse<GetStudentGroupDto>.Fail("Донишҷӯ аллакай дар ин гурӯҳ аст", 409);

        var activeCount = await _repository.GetActiveCountByGroupIdAsync(dto.GroupId);
        if (activeCount >= group.MaxStudents)
            return GenericResponse<GetStudentGroupDto>.Fail("Дар гурӯҳ ҷои холӣ нест", 400);

        int id;
        if (existing is not null)
        {
            existing.IsActive = true;
            existing.JoinedAt = DateTime.UtcNow;
            await _repository.SaveChangesAsync();
            id = existing.Id;
        }
        else
        {
            var entity = new StudentGroup
            {
                StudentId = dto.StudentId,
                GroupId = dto.GroupId,
                JoinedAt = DateTime.UtcNow,
                IsActive = true
            };
            await _repository.AddAsync(entity);
            id = entity.Id;
        }

        var items = await _repository.GetByGroupIdAsync(dto.GroupId);
        var created = items.First(x => x.Id == id);
        return GenericResponse<GetStudentGroupDto>.Ok(MapToDto(created), "Донишҷӯ ба гурӯҳ илова шуд", 201);
    }

    public async Task<GenericResponse<bool>> DeleteAsync(int id)
    {
        var item = await _repository.GetByIdAsync(id);
        if (item is null || !item.IsActive)
            return GenericResponse<bool>.Fail("Донишҷӯ дар ин гурӯҳ ёфт нашуд", 404);

        item.IsActive = false;
        await _repository.SaveChangesAsync();
        return GenericResponse<bool>.Ok(true, "Донишҷӯ аз гурӯҳ хориҷ шуд");
    }

    public async Task<GenericResponse<List<GetStudentGroupDto>>> GetByGroupIdAsync(int groupId)
    {
        var items = await _repository.GetByGroupIdAsync(groupId);
        return GenericResponse<List<GetStudentGroupDto>>.Ok(items.Select(MapToDto).ToList());
    }

    public async Task<GenericResponse<List<GetStudentGroupDto>>> GetByStudentIdAsync(int studentId)
    {
        var items = await _repository.GetByStudentIdAsync(studentId);
        return GenericResponse<List<GetStudentGroupDto>>.Ok(items.Select(MapToDto).ToList());
    }
}
