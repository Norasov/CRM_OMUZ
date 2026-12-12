using Domain.Entities;
using Domain.Enums;

namespace Application.Interfaces;

public interface IGroupRepository
{
    Task<List<Group>> GetAllAsync(GroupStatus? status = null);
    Task<Group?> GetByIdAsync(int id);
    Task<List<Group>> GetByCourseIdAsync(int courseId);
    Task<List<Group>> GetByMentorIdAsync(int mentorId);
    Task<bool> ExistsAsync(int id);
    Task<bool> CourseExistsAsync(int courseId);
    Task<bool> MentorExistsAsync(int mentorId);

    Task<bool> HasConflictAsync(string room, 
    int mentorId, WeekDays lessonDays, 
    TimeOnly startTime, TimeOnly endTime, 
    int? excludeGroupId = null);

    Task<bool> DeleteAsync(Group group);
    Task<bool> AddAsync(Group group);
    Task<bool> UpdateAsync(Group group);
    Task SaveChangesAsync();
}
