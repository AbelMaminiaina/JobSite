using JobSite.Application.DTOs.Review;
using JobSite.Application.Interfaces;
using JobSite.Domain.Entities;
using JobSite.Domain.Interfaces;

namespace JobSite.Application.Services;

public class ReviewService : IReviewService
{
    private readonly IRepository<Review> _reviewRepository;
    private readonly IRepository<Company> _companyRepository;
    private readonly IRepository<User> _userRepository;
    private readonly ICompanyService _companyService;

    public ReviewService(
        IRepository<Review> reviewRepository,
        IRepository<Company> companyRepository,
        IRepository<User> userRepository,
        ICompanyService companyService)
    {
        _reviewRepository = reviewRepository;
        _companyRepository = companyRepository;
        _userRepository = userRepository;
        _companyService = companyService;
    }

    public async Task<ReviewDto> GetByIdAsync(string id)
    {
        var review = await _reviewRepository.GetByIdAsync(id);
        if (review == null)
        {
            throw new KeyNotFoundException($"Review with ID {id} not found.");
        }

        return MapToDto(review);
    }

    public async Task<IEnumerable<ReviewDto>> GetByCompanyIdAsync(string companyId)
    {
        var reviews = await _reviewRepository.FindAsync(r => r.CompanyId == companyId);
        return reviews.Select(MapToDto);
    }

    public async Task<ReviewDto> CreateAsync(CreateReviewDto createReviewDto, string userId)
    {
        // Verify user exists
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {userId} not found.");
        }

        // Verify company exists
        var company = await _companyRepository.GetByIdAsync(createReviewDto.CompanyId);
        if (company == null)
        {
            throw new KeyNotFoundException($"Company with ID {createReviewDto.CompanyId} not found.");
        }

        // Check for duplicate review
        var existingReviews = await _reviewRepository.FindAsync(r =>
            r.UserId == userId && r.CompanyId == createReviewDto.CompanyId);

        if (existingReviews.Any())
        {
            throw new InvalidOperationException("You have already reviewed this company.");
        }

        var review = new Review
        {
            UserId = userId,
            CompanyId = createReviewDto.CompanyId,
            Rating = createReviewDto.Rating,
            Comment = createReviewDto.Comment,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _reviewRepository.CreateAsync(review);

        // Update company rating
        await _companyService.UpdateCompanyRatingAsync(createReviewDto.CompanyId);

        return MapToDto(review);
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var review = await _reviewRepository.GetByIdAsync(id);
        if (review == null)
        {
            throw new KeyNotFoundException($"Review with ID {id} not found.");
        }

        var companyId = review.CompanyId;
        var result = await _reviewRepository.DeleteAsync(id);

        if (result)
        {
            // Update company rating after deletion
            await _companyService.UpdateCompanyRatingAsync(companyId);
        }

        return result;
    }

    private static ReviewDto MapToDto(Review review)
    {
        return new ReviewDto
        {
            Id = review.Id,
            UserId = review.UserId,
            CompanyId = review.CompanyId,
            Rating = review.Rating,
            Comment = review.Comment,
            CreatedAt = review.CreatedAt,
            UpdatedAt = review.UpdatedAt
        };
    }
}
