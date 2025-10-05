using System.ComponentModel.DataAnnotations;

namespace JobSite.Application.DTOs.Company;

public class UpdateCompanyDto
{
    [StringLength(200, MinimumLength = 2)]
    public string? Name { get; set; }

    [StringLength(100, MinimumLength = 2)]
    public string? Industry { get; set; }

    [StringLength(200, MinimumLength = 2)]
    public string? Location { get; set; }

    [StringLength(2000, MinimumLength = 10)]
    public string? Description { get; set; }

    [Url]
    public string? Website { get; set; }
}
