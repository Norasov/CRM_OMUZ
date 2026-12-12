using Application.DTOs.Lead;
using Domain.Entities;

namespace Application.Interfaces;

public interface ILeadRepository
{
    Task<bool> AddLeadAsync(Lead lead);
    Task<bool> UpdateLeadAsync(Lead lead);
    Task<bool> DeleteLeadAsync(int id);
    Task<Lead?> GetLeadAsync(int id);
    Task<(List<Lead> Leads, int TotalRecords)> GetLeadsAsync(LeadFilter filter);
    Task<bool> ConvertToStudentAsync(Lead lead, Student student);
    Task<bool> PhoneExistsAsync(string phone, int? exceptId = null);
    Task<bool> CourseExistsAsync(int courseId);
    Task<bool> StudentPhoneExistsAsync(string phone);

}