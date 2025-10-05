using System.ComponentModel.DataAnnotations;

namespace JobSite.Application.DTOs.Application;

public class CreateApplicationDto
{
    [Required]
    public string JobId { get; set; } = string.Empty;

    [Required]
    [StringLength(2000, MinimumLength = 10)]
    public string CoverLetter { get; set; } = string.Empty;

    [Url]
    public string? ResumeUrl { get; set; }
}
