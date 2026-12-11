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
    private readonly IStudentGroupRepository repository = studentGroupRepository;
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
        var studentExists = await repository.StudentExistsAsync(dto.StudentId);
        if (!studentExists)
        {
            return GenericResponse<GetStudentGroupDto>.Fail("Student not found", 404);
        }

        var group = await repository.GetGroupByIdAsync(dto.GroupId);
        if (group is null)
        {
            return GenericResponse<GetStudentGroupDto>.Fail("Group not found", 404);
        }
        if(group.Status == GroupStatus.Finished)
        {
            return GenericResponse<GetStudentGroupDto>.Fail("Group is finish Student can't enter", 400);
        }

        var existing = await repository.GetByStudentAndGroupAsync(dto.StudentId, dto.GroupId);
        if(existing is not null && existing.IsActive)
        {
            return GenericResponse<GetStudentGroupDto>.Fail("Student in the Group.", 409);
        }
        
        var activeCount = await repository.GetActiveCountByGroupIdAsync(dto.GroupId);
        if(activeCount >= group.MaxStudents)
        {
            return GenericResponse<GetStudentGroupDto>.Fail("In the Group not have empty", 400);
        }
        if(existing is not null)
        {
            existing.IsActive = true;
            existing.JoinedAt = DateTime.UtcNow;
            await repository.SaveChangesAsync();

            var updatedItems = await repository.GetByGroupIdAsync(dto.GroupId);
            var updatedItem = updatedItems.First(x => x.Id == existing.Id);
            return GenericResponse<GetStudentGroupDto>.Ok(MapToDto(updatedItem), "Student added in the group", 201);
        }

        var entity = new StudentGroup
        {
            StudentId = dto.StudentId,
            GroupId = dto.GroupId,
            JoinedAt = DateTime.UtcNow,
            IsActive = true
        };

        await repository.AddAsync(entity);
        await repository.SaveChangesAsync();

        var item = await repository.GetByGroupIdAsync(dto.GroupId);
        var created = item.First(x => x.Id == entity.Id);
        return GenericResponse<GetStudentGroupDto>.Ok(MapToDto(created), "Student added in the Group.", 201);
    }

    public async Task<GenericResponse<bool>> DeleteAsync(int id)
    {
        var item = await repository.GetByIdAsync(id);
        if(item is null)
        {
            return GenericResponse<bool>.Fail("Not Found", 404);
        }

        item.IsActive = false;
        await repository.SaveChangesAsync();
        return GenericResponse<bool>.Ok(true, "Deleted succesfully !");
    }

    public async Task<GenericResponse<List<GetStudentGroupDto>>> GetByGroupIdAsync(int groupId)
    {
        var group = await repository.GetByGroupIdAsync(groupId);
        var dtos = group.Select(MapToDto).ToList();
        return GenericResponse<List<GetStudentGroupDto>>.Ok(dtos);
    }

    public async Task<GenericResponse<List<GetStudentGroupDto>>> GetByStudentIdAsync(int studentId)
    {
        var stu = await repository.GetByStudentIdAsync(studentId);
        var dtos = stu.Select(MapToDto).ToList();
        return GenericResponse<List<GetStudentGroupDto>>.Ok(dtos);
    }

}
