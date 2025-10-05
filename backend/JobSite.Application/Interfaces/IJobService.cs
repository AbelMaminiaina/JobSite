using JobSite.Application.DTOs.Common;
using JobSite.Application.DTOs.Job;

namespace JobSite.Application.Interfaces;

public interface IJobService
{
    Task<JobDto> GetByIdAsync(string id);
    Task<PagedResultDto<JobDto>> GetAllAsync(int page = 1, int pageSize = 10);
    Task<PagedResultDto<JobDto>> FilterAsync(JobFilterDto filterDto);
    Task<JobDto> CreateAsync(CreateJobDto createJobDto);
    Task<JobDto> UpdateAsync(string id, UpdateJobDto updateJobDto);
    Task<bool> DeleteAsync(string id);
}
