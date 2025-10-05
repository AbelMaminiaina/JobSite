using System.ComponentModel.DataAnnotations;
using JobSite.Domain.Entities;

namespace JobSite.Application.DTOs.Application;

public class UpdateApplicationStatusDto
{
    [Required]
    public ApplicationStatus Status { get; set; }
}
