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
}
