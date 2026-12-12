using Application.DTOs.Student;
using Domain.Entities;

namespace Application.Interfaces;

public interface IStudentRepository
{
    Task<bool> AddStudentAsync(Student student);
    Task<bool> UpdateStudentAsync(Student student);
    Task<bool> DeleteStudentAsync(int id);
    Task<Student?> GetStudentAsync(int id);
    Task<Student?> GetStudentProfileAsync(int id);
    Task<(List<Student> Students, int TotalRecords)> GetStudentsAsync(StudentFilter filter);
    Task<bool> PhoneExistsAsync(string phone, int? exceptId = null);
    Task<bool> HasActiveGroupsAsync(int studentId);

}