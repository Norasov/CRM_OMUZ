using Domain.Entities;

namespace Application.Interfaces;

public interface IAttendanceRepository
{
    // Хондан (AsNoTracking)
    Task<Group?> GetGroupAsync(int groupId);
    Task<Student?> GetStudentAsync(int studentId);
    Task<List<int>> GetActiveStudentIdsAsync(int groupId);
    Task<List<Attendance>> GetByGroupAsync(int groupId, DateOnly? date);
    Task<List<Attendance>> GetByStudentAsync(int studentId);

    // Барои тағйир додан (бо tracking)
    Task<Attendance?> FindEntityByIdAsync(int id);
    Task<List<Attendance>> FindEntitiesAsync(int groupId, DateOnly date);

    void AddRange(List<Attendance> items);
    Task SaveChangesAsync();

    // Баъди сабт: бо ном барои ҷавоб
    Task<List<Attendance>> GetByGroupAndDateWithNamesAsync(int groupId, DateOnly date, List<int> studentIds);
}
