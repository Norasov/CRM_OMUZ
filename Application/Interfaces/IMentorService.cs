using Application.Common;
using Application.DTOs.Mentor;

namespace Application.Interfaces;

public interface IMentorService
{
    Task<PagedResponse<GetMentorDto>> GetAllAsync(MentorFilter filter);
    Task<GenericResponse<GetMentorDto>> GetByIdAsync(int id);
    Task<GenericResponse<List<GetMentorDto>>> GetByCourseAsync(int courseId);
    Task<GenericResponse<MentorStatisticsDto>> GetStatisticsAsync(int id);
    Task<GenericResponse<GetMentorDto>> CreateAsync(CreateMentorDto dto);
    Task<GenericResponse<GetMentorDto>> UpdateAsync(int id, UpdateMentorDto dto);
    Task<GenericResponse<bool>> DeleteAsync(int id);
}
