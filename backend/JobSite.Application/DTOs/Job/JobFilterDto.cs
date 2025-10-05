using JobSite.Domain.Entities;

namespace JobSite.Application.DTOs.Job;

public class JobFilterDto
{
    public string? Title { get; set; }
    public string? Location { get; set; }
    public string? CompanyId { get; set; }
    public JobStatus? Status { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
