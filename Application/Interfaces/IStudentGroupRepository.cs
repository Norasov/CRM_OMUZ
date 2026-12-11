using Domain.Entities;

namespace Application.Interfaces;

public interface IStudentGroupRepository
{
    Task<List<StudentGroup>> GetByGroupIdAsync(int groupId);
    Task<List<StudentGroup>> GetByStudentIdAsync(int studentId);
    Task<StudentGroup?> GetByIdAsync(int id);
    Task<StudentGroup?> GetByStudentAndGroupAsync(int studentId, int groupId);
    Task<int> GetActiveCountByGroupIdAsync(int groupId);
    Task<bool> StudentExistsAsync(int studentId);
    Task<Groups?> GetGroupByIdAsync(int groupId);
    Task<bool> AddAsync(StudentGroup studentGroup);
    Task<bool> UpdateAsync(StudentGroup studentGroup);
    Task SaveChangesAsync();
}
