using JobSite.Application.DTOs.Review;

namespace JobSite.Application.Interfaces;

public interface IReviewService
{
    Task<ReviewDto> GetByIdAsync(string id);
    Task<IEnumerable<ReviewDto>> GetByCompanyIdAsync(string companyId);
    Task<ReviewDto> CreateAsync(CreateReviewDto createReviewDto, string userId);
    Task<bool> DeleteAsync(string id);
}
