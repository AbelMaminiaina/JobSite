using JobSite.Application.DTOs.Common;
using JobSite.Application.DTOs.Job;
using JobSite.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobSite.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobsController : ControllerBase
{
    private readonly IJobService _jobService;

    public JobsController(IJobService jobService)
    {
        _jobService = jobService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResultDto<JobDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            var jobs = await _jobService.GetAllAsync(page, pageSize);
            return Ok(jobs);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while retrieving jobs.", error = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<JobDto>> GetById(string id)
    {
        try
        {
            var job = await _jobService.GetByIdAsync(id);
            return Ok(job);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while retrieving the job.", error = ex.Message });
        }
    }

    [HttpGet("search")]
    public async Task<ActionResult<PagedResultDto<JobDto>>> Search([FromQuery] JobFilterDto filterDto)
    {
        try
        {
            var jobs = await _jobService.FilterAsync(filterDto);
            return Ok(jobs);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while searching jobs.", error = ex.Message });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Recruiter")]
    public async Task<ActionResult<JobDto>> Create([FromBody] CreateJobDto createJobDto)
    {
        try
        {
            var job = await _jobService.CreateAsync(createJobDto);
            return CreatedAtAction(nameof(GetById), new { id = job.Id }, job);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while creating the job.", error = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Recruiter")]
    public async Task<ActionResult<JobDto>> Update(string id, [FromBody] UpdateJobDto updateJobDto)
    {
        try
        {
            var job = await _jobService.UpdateAsync(id, updateJobDto);
            return Ok(job);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while updating the job.", error = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Recruiter")]
    public async Task<ActionResult> Delete(string id)
    {
        try
        {
            var result = await _jobService.DeleteAsync(id);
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
            return StatusCode(500, new { message = "An error occurred while deleting the job.", error = ex.Message });
        }
    }
}
