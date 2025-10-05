using System.ComponentModel.DataAnnotations;
using JobSite.Domain.Entities;

namespace JobSite.Application.DTOs.Job;

public class CreateJobDto
{
    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(5000, MinimumLength = 20)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Location { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string SalaryRange { get; set; } = string.Empty;

    [Required]
    public DateTime ExpirationDate { get; set; }

    [Required]
    public string CompanyId { get; set; } = string.Empty;

    public JobStatus Status { get; set; } = JobStatus.Open;
}
