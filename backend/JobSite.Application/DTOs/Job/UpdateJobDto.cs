using System.ComponentModel.DataAnnotations;
using JobSite.Domain.Entities;

namespace JobSite.Application.DTOs.Job;

public class UpdateJobDto
{
    [StringLength(200, MinimumLength = 3)]
    public string? Title { get; set; }

    [StringLength(5000, MinimumLength = 20)]
    public string? Description { get; set; }

    [StringLength(200, MinimumLength = 2)]
    public string? Location { get; set; }

    [StringLength(100)]
    public string? SalaryRange { get; set; }

    public DateTime? ExpirationDate { get; set; }

    public JobStatus? Status { get; set; }
}
