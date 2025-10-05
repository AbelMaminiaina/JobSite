using JobSite.Application.DTOs.Application;
using JobSite.Application.Interfaces;
using JobSite.Domain.Entities;
using JobSite.Domain.Interfaces;

namespace JobSite.Application.Services;

public class ApplicationService : IApplicationService
{
    private readonly IRepository<Domain.Entities.Application> _applicationRepository;
    private readonly IRepository<Job> _jobRepository;
    private readonly IRepository<User> _userRepository;

    public ApplicationService(
        IRepository<Domain.Entities.Application> applicationRepository,
        IRepository<Job> jobRepository,
        IRepository<User> userRepository)
    {
        _applicationRepository = applicationRepository;
        _jobRepository = jobRepository;
        _userRepository = userRepository;
    }

    public async Task<ApplicationDto> GetByIdAsync(string id)
    {
        var application = await _applicationRepository.GetByIdAsync(id);
        if (application == null)
        {
            throw new KeyNotFoundException($"Application with ID {id} not found.");
        }

        return MapToDto(application);
    }

    public async Task<IEnumerable<ApplicationDto>> GetByUserIdAsync(string userId)
    {
        var applications = await _applicationRepository.FindAsync(a => a.UserId == userId);
        return applications.Select(MapToDto);
    }

    public async Task<IEnumerable<ApplicationDto>> GetByJobIdAsync(string jobId)
    {
        var applications = await _applicationRepository.FindAsync(a => a.JobId == jobId);
        return applications.Select(MapToDto);
    }

    public async Task<ApplicationDto> CreateAsync(CreateApplicationDto createApplicationDto, string userId)
    {
        // Verify user exists
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {userId} not found.");
        }

        // Verify job exists
        var job = await _jobRepository.GetByIdAsync(createApplicationDto.JobId);
        if (job == null)
        {
            throw new KeyNotFoundException($"Job with ID {createApplicationDto.JobId} not found.");
        }

        // Check for duplicate application
        var existingApplications = await _applicationRepository.FindAsync(a =>
            a.UserId == userId && a.JobId == createApplicationDto.JobId);

        if (existingApplications.Any())
        {
            throw new InvalidOperationException("You have already applied for this job.");
        }

        var application = new Domain.Entities.Application
        {
            UserId = userId,
            JobId = createApplicationDto.JobId,
            ApplicationDate = DateTime.UtcNow,
            Status = ApplicationStatus.Pending,
            CoverLetter = createApplicationDto.CoverLetter,
            ResumeUrl = createApplicationDto.ResumeUrl,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _applicationRepository.CreateAsync(application);
        return MapToDto(application);
    }

    public async Task<ApplicationDto> UpdateStatusAsync(string id, UpdateApplicationStatusDto updateStatusDto)
    {
        var application = await _applicationRepository.GetByIdAsync(id);
        if (application == null)
        {
            throw new KeyNotFoundException($"Application with ID {id} not found.");
        }

        application.Status = updateStatusDto.Status;
        application.UpdatedAt = DateTime.UtcNow;

        await _applicationRepository.UpdateAsync(id, application);
        return MapToDto(application);
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var application = await _applicationRepository.GetByIdAsync(id);
        if (application == null)
        {
            throw new KeyNotFoundException($"Application with ID {id} not found.");
        }

        return await _applicationRepository.DeleteAsync(id);
    }

    private static ApplicationDto MapToDto(Domain.Entities.Application application)
    {
        return new ApplicationDto
        {
            Id = application.Id,
            UserId = application.UserId,
            JobId = application.JobId,
            ApplicationDate = application.ApplicationDate,
            Status = application.Status,
            CoverLetter = application.CoverLetter,
            ResumeUrl = application.ResumeUrl,
            CreatedAt = application.CreatedAt,
            UpdatedAt = application.UpdatedAt
        };
    }
}
