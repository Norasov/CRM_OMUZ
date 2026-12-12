using Domain.Entities;

namespace Application.Interfaces;

public interface IGroupRepository
{
    Task<List<Group>> GetAllAsync();
    Task<Group?> GetByIdAsync(int id);
    Task AddAsync(Group group);
    Task<bool> UpdateAsync(Group group);
    Task<bool> DeleteAsync(Group group);
    Task<bool> HasStudentsAsync(int groupId);
    Task<bool> HasPaymentsAsync(int groupId);
    Task<bool> HasAttendanceAsync(int groupId);
}