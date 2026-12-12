using Application.Common;
using Application.DTOs.Lead;
using Application.DTOs.Student;

namespace Application.Interfaces;

public interface ILeadService
{
    Task<GenericResponse<GetLeadDto>> AddLeadAsync(CreateLeadDto dto);
    Task<GenericResponse<GetLeadDto>> UpdateLeadAsync(int id, UpdateLeadDto dto);
    Task<GenericResponse<GetLeadDto>> UpdateLeadStatusAsync(int id, UpdateLeadStatusDto dto);
    Task<GenericResponse<bool>> DeleteLeadAsync(int id);
    Task<GenericResponse<GetLeadDto>> GetLeadAsync(int id);
    Task<PagedResponse<GetLeadDto>> GetLeadsAsync(LeadFilter filter);
    Task<GenericResponse<GetStudentDto>> ConvertToStudentAsync(int id);
}