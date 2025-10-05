using System.Security.Claims;
using JobSite.Application.DTOs.Application;
using JobSite.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobSite.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ApplicationsController : ControllerBase
{
    private readonly IApplicationService _applicationService;

    public ApplicationsController(IApplicationService applicationService)
    {
        _applicationService = applicationService;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApplicationDto>> GetById(string id)
    {
        try
        {
            var application = await _applicationService.GetByIdAsync(id);
            return Ok(application);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while retrieving the application.", error = ex.Message });
        }
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<IEnumerable<ApplicationDto>>> GetByUserId(string userId)
    {
        try
        {
            var applications = await _applicationService.GetByUserIdAsync(userId);
            return Ok(applications);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while retrieving applications.", error = ex.Message });
        }
    }

    [HttpGet("job/{jobId}")]
    [Authorize(Roles = "Admin,Recruiter")]
    public async Task<ActionResult<IEnumerable<ApplicationDto>>> GetByJobId(string jobId)
    {
        try
        {
            var applications = await _applicationService.GetByJobIdAsync(jobId);
            return Ok(applications);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while retrieving applications.", error = ex.Message });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Candidate")]
    public async Task<ActionResult<ApplicationDto>> Create([FromBody] CreateApplicationDto createApplicationDto)
    {
        try
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new { message = "User ID not found in token." });

            var application = await _applicationService.CreateAsync(createApplicationDto, userId);
            return CreatedAtAction(nameof(GetById), new { id = application.Id }, application);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while creating the application.", error = ex.Message });
        }
    }

    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Admin,Recruiter")]
    public async Task<ActionResult<ApplicationDto>> UpdateStatus(string id, [FromBody] UpdateApplicationStatusDto updateStatusDto)
    {
        try
        {
            var application = await _applicationService.UpdateStatusAsync(id, updateStatusDto);
            return Ok(application);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while updating the application status.", error = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(string id)
    {
        try
        {
            var result = await _applicationService.DeleteAsync(id);
            if (result)
                return NoContent();
            return NotFound();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while deleting the application.", error = ex.Message });
        }
    }
}
