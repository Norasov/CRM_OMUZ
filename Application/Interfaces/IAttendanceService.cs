using Application.Common;
using Application.DTOs.Attendance;

namespace Application.Interfaces;

public interface IAttendanceService
{
    Task<GenericResponse<List<GetAttendanceDto>>> CreateAsync(CreateGroupAttendanceDto dto, int userId, bool isMentor);
    Task<GenericResponse<List<GetAttendanceDto>>> GetByGroupAsync(int groupId, DateOnly? date, int userId, bool isMentor);
    Task<GenericResponse<List<GetAttendanceDto>>> GetByStudentAsync(int studentId);
    Task<GenericResponse<AttendancePercentDto>> GetPercentAsync(int studentId);
    Task<GenericResponse<GetAttendanceDto>> UpdateAsync(int id, UpdateAttendanceDto dto, int userId, bool isMentor);
}
