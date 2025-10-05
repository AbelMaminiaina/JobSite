using JobSite.Application.DTOs.Company;
using JobSite.Application.DTOs.Review;

namespace JobSite.Application.Interfaces;

public interface ICompanyService
{
    Task<CompanyDto> GetByIdAsync(string id);
    Task<IEnumerable<CompanyDto>> GetAllAsync();
    Task<CompanyDto> CreateAsync(CreateCompanyDto createCompanyDto);
    Task<CompanyDto> UpdateAsync(string id, UpdateCompanyDto updateCompanyDto);
    Task<bool> DeleteAsync(string id);
    Task<IEnumerable<ReviewDto>> GetReviewsAsync(string companyId);
    Task UpdateCompanyRatingAsync(string companyId);
}
