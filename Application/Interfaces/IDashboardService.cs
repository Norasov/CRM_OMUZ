using Application.Common;
using Application.DTOs.Dashboard;

namespace Application.Interfaces;

public interface IDashboardService
{
    Task<GenericResponse<DashboardDto>> GetAsync();
}
