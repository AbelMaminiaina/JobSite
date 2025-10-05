using JobSite.Application.DTOs.Application;

namespace JobSite.Application.Interfaces;

public interface IApplicationService
{
    Task<ApplicationDto> GetByIdAsync(string id);
    Task<IEnumerable<ApplicationDto>> GetByUserIdAsync(string userId);
    Task<IEnumerable<ApplicationDto>> GetByJobIdAsync(string jobId);
    Task<ApplicationDto> CreateAsync(CreateApplicationDto createApplicationDto, string userId);
    Task<ApplicationDto> UpdateStatusAsync(string id, UpdateApplicationStatusDto updateStatusDto);
    Task<bool> DeleteAsync(string id);
}
