using JobSite.Application.DTOs.Common;
using JobSite.Application.DTOs.Job;
using JobSite.Application.Interfaces;
using JobSite.Domain.Entities;
using JobSite.Domain.Interfaces;

namespace JobSite.Application.Services;

public class JobService : IJobService
{
    private readonly IRepository<Job> _jobRepository;
    private readonly IRepository<Company> _companyRepository;

    public JobService(
        IRepository<Job> jobRepository,
        IRepository<Company> companyRepository)
    {
        _jobRepository = jobRepository;
        _companyRepository = companyRepository;
    }

    public async Task<JobDto> GetByIdAsync(string id)
    {
        var job = await _jobRepository.GetByIdAsync(id);
        if (job == null)
        {
            throw new KeyNotFoundException($"Job with ID {id} not found.");
        }

        return MapToDto(job);
    }

    public async Task<PagedResultDto<JobDto>> GetAllAsync(int page = 1, int pageSize = 10)
    {
        var allJobs = await _jobRepository.GetAllAsync();
        var jobsList = allJobs.ToList();

        var totalCount = jobsList.Count;
        var items = jobsList
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(MapToDto)
            .ToList();

        return new PagedResultDto<JobDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<PagedResultDto<JobDto>> FilterAsync(JobFilterDto filterDto)
    {
        var jobs = await _jobRepository.GetAllAsync();
        var filteredJobs = jobs.AsEnumerable();

        if (!string.IsNullOrEmpty(filterDto.Title))
        {
            filteredJobs = filteredJobs.Where(j =>
                j.Title.Contains(filterDto.Title, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrEmpty(filterDto.Location))
        {
            filteredJobs = filteredJobs.Where(j =>
                j.Location.Contains(filterDto.Location, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrEmpty(filterDto.CompanyId))
        {
            filteredJobs = filteredJobs.Where(j => j.CompanyId == filterDto.CompanyId);
        }

        if (filterDto.Status.HasValue)
        {
            filteredJobs = filteredJobs.Where(j => j.Status == filterDto.Status.Value);
        }

        var jobsList = filteredJobs.ToList();
        var totalCount = jobsList.Count;

        var items = jobsList
            .Skip((filterDto.Page - 1) * filterDto.PageSize)
            .Take(filterDto.PageSize)
            .Select(MapToDto)
            .ToList();

        return new PagedResultDto<JobDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = filterDto.Page,
            PageSize = filterDto.PageSize
        };
    }

    public async Task<JobDto> CreateAsync(CreateJobDto createJobDto)
    {
        // Verify company exists
        var company = await _companyRepository.GetByIdAsync(createJobDto.CompanyId);
        if (company == null)
        {
            throw new KeyNotFoundException($"Company with ID {createJobDto.CompanyId} not found.");
        }

        var job = new Job
        {
            Title = createJobDto.Title,
            Description = createJobDto.Description,
            Location = createJobDto.Location,
            SalaryRange = createJobDto.SalaryRange,
            PostedDate = DateTime.UtcNow,
            ExpirationDate = createJobDto.ExpirationDate,
            CompanyId = createJobDto.CompanyId,
            Status = createJobDto.Status,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _jobRepository.CreateAsync(job);
        return MapToDto(job);
    }

    public async Task<JobDto> UpdateAsync(string id, UpdateJobDto updateJobDto)
    {
        var job = await _jobRepository.GetByIdAsync(id);
        if (job == null)
        {
            throw new KeyNotFoundException($"Job with ID {id} not found.");
        }

        if (!string.IsNullOrEmpty(updateJobDto.Title))
            job.Title = updateJobDto.Title;

        if (!string.IsNullOrEmpty(updateJobDto.Description))
            job.Description = updateJobDto.Description;

        if (!string.IsNullOrEmpty(updateJobDto.Location))
            job.Location = updateJobDto.Location;

        if (!string.IsNullOrEmpty(updateJobDto.SalaryRange))
            job.SalaryRange = updateJobDto.SalaryRange;

        if (updateJobDto.ExpirationDate.HasValue)
            job.ExpirationDate = updateJobDto.ExpirationDate.Value;

        if (updateJobDto.Status.HasValue)
            job.Status = updateJobDto.Status.Value;

        job.UpdatedAt = DateTime.UtcNow;

        await _jobRepository.UpdateAsync(id, job);
        return MapToDto(job);
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var job = await _jobRepository.GetByIdAsync(id);
        if (job == null)
        {
            throw new KeyNotFoundException($"Job with ID {id} not found.");
        }

        return await _jobRepository.DeleteAsync(id);
    }

    private static JobDto MapToDto(Job job)
    {
        return new JobDto
        {
            Id = job.Id,
            Title = job.Title,
            Description = job.Description,
            Location = job.Location,
            SalaryRange = job.SalaryRange,
            PostedDate = job.PostedDate,
            ExpirationDate = job.ExpirationDate,
            CompanyId = job.CompanyId,
            Status = job.Status,
            CreatedAt = job.CreatedAt,
            UpdatedAt = job.UpdatedAt
        };
    }
}
