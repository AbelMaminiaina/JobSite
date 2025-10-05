using System.ComponentModel.DataAnnotations;

namespace JobSite.Application.DTOs.Review;

public class CreateReviewDto
{
    [Required]
    public string CompanyId { get; set; } = string.Empty;

    [Required]
    [Range(1, 5)]
    public int Rating { get; set; }

    [Required]
    [StringLength(1000, MinimumLength = 10)]
    public string Comment { get; set; } = string.Empty;
}
