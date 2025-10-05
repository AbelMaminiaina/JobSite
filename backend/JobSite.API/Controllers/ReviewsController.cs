using System.Security.Claims;
using JobSite.Application.DTOs.Review;
using JobSite.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobSite.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReviewsController : ControllerBase
{
    private readonly IReviewService _reviewService;

    public ReviewsController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<ReviewDto>> GetById(string id)
    {
        try
        {
            var review = await _reviewService.GetByIdAsync(id);
            return Ok(review);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while retrieving the review.", error = ex.Message });
        }
    }

    [HttpGet("company/{companyId}")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetByCompanyId(string companyId)
    {
        try
        {
            var reviews = await _reviewService.GetByCompanyIdAsync(companyId);
            return Ok(reviews);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while retrieving reviews.", error = ex.Message });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Candidate")]
    public async Task<ActionResult<ReviewDto>> Create([FromBody] CreateReviewDto createReviewDto)
    {
        try
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new { message = "User ID not found in token." });

            var review = await _reviewService.CreateAsync(createReviewDto, userId);
            return CreatedAtAction(nameof(GetById), new { id = review.Id }, review);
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
            return StatusCode(500, new { message = "An error occurred while creating the review.", error = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(string id)
    {
        try
        {
            var result = await _reviewService.DeleteAsync(id);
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
            return StatusCode(500, new { message = "An error occurred while deleting the review.", error = ex.Message });
        }
    }
}
