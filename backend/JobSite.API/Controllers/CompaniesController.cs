using JobSite.Application.DTOs.Company;
using JobSite.Application.DTOs.Review;
using JobSite.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobSite.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CompaniesController : ControllerBase
{
    private readonly ICompanyService _companyService;

    public CompaniesController(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CompanyDto>>> GetAll()
    {
        try
        {
            var companies = await _companyService.GetAllAsync();
            return Ok(companies);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while retrieving companies.", error = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CompanyDto>> GetById(string id)
    {
        try
        {
            var company = await _companyService.GetByIdAsync(id);
            return Ok(company);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while retrieving the company.", error = ex.Message });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Recruiter")]
    public async Task<ActionResult<CompanyDto>> Create([FromBody] CreateCompanyDto createCompanyDto)
    {
        try
        {
            var company = await _companyService.CreateAsync(createCompanyDto);
            return CreatedAtAction(nameof(GetById), new { id = company.Id }, company);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while creating the company.", error = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Recruiter")]
    public async Task<ActionResult<CompanyDto>> Update(string id, [FromBody] UpdateCompanyDto updateCompanyDto)
    {
        try
        {
            var company = await _companyService.UpdateAsync(id, updateCompanyDto);
            return Ok(company);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while updating the company.", error = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(string id)
    {
        try
        {
            var result = await _companyService.DeleteAsync(id);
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
            return StatusCode(500, new { message = "An error occurred while deleting the company.", error = ex.Message });
        }
    }

    [HttpGet("{id}/reviews")]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetReviews(string id)
    {
        try
        {
            var reviews = await _companyService.GetReviewsAsync(id);
            return Ok(reviews);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while retrieving reviews.", error = ex.Message });
        }
    }
}
