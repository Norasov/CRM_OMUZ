using Application.DTOs.Mentor;
using Domain.Entities;

namespace Application.Interfaces;

public interface IMentorRepository
{
    Task<(List<Mentor> Items, int TotalRecords)> GetPagedAsync(MentorFilter filter);
    Task<Mentor?> GetByIdAsync(int id);
    Task<List<Mentor>> GetByCourseAsync(int courseId);
    Task<Mentor> AddAsync(Mentor mentor);
    Task UpdateAsync(Mentor mentor);
    Task DeleteAsync(Mentor mentor);
    Task<bool> HasActiveGroupsAsync(int mentorId);
    Task<Mentor?> FindEntityByIdAsync(int id);
    Task<Mentor?> GetByUserIdAsync(int userId);
    Task<bool> IsMentorUserAsync(int userId);
    Task<bool> UserIdTakenAsync(int userId, int? excludeMentorId = null);
}
