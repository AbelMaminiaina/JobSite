using JobSite.Application.DTOs.Company;
using JobSite.Application.DTOs.Review;
using JobSite.Application.Interfaces;
using JobSite.Domain.Entities;
using JobSite.Domain.Interfaces;

namespace JobSite.Application.Services;

public class CompanyService : ICompanyService
{
    private readonly IRepository<Company> _companyRepository;
    private readonly IRepository<Review> _reviewRepository;

    public CompanyService(
        IRepository<Company> companyRepository,
        IRepository<Review> reviewRepository)
    {
        _companyRepository = companyRepository;
        _reviewRepository = reviewRepository;
    }

    public async Task<CompanyDto> GetByIdAsync(string id)
    {
        var company = await _companyRepository.GetByIdAsync(id);
        if (company == null)
        {
            throw new KeyNotFoundException($"Company with ID {id} not found.");
        }

        return MapToDto(company);
    }

    public async Task<IEnumerable<CompanyDto>> GetAllAsync()
    {
        var companies = await _companyRepository.GetAllAsync();
        return companies.Select(MapToDto);
    }

    public async Task<CompanyDto> CreateAsync(CreateCompanyDto createCompanyDto)
    {
        var company = new Company
        {
            Name = createCompanyDto.Name,
            Industry = createCompanyDto.Industry,
            Location = createCompanyDto.Location,
            Description = createCompanyDto.Description,
            Website = createCompanyDto.Website,
            Rating = 0.0,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _companyRepository.CreateAsync(company);
        return MapToDto(company);
    }

    public async Task<CompanyDto> UpdateAsync(string id, UpdateCompanyDto updateCompanyDto)
    {
        var company = await _companyRepository.GetByIdAsync(id);
        if (company == null)
        {
            throw new KeyNotFoundException($"Company with ID {id} not found.");
        }

        if (!string.IsNullOrEmpty(updateCompanyDto.Name))
            company.Name = updateCompanyDto.Name;

        if (!string.IsNullOrEmpty(updateCompanyDto.Industry))
            company.Industry = updateCompanyDto.Industry;

        if (!string.IsNullOrEmpty(updateCompanyDto.Location))
            company.Location = updateCompanyDto.Location;

        if (!string.IsNullOrEmpty(updateCompanyDto.Description))
            company.Description = updateCompanyDto.Description;

        if (!string.IsNullOrEmpty(updateCompanyDto.Website))
            company.Website = updateCompanyDto.Website;

        company.UpdatedAt = DateTime.UtcNow;

        await _companyRepository.UpdateAsync(id, company);
        return MapToDto(company);
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var company = await _companyRepository.GetByIdAsync(id);
        if (company == null)
        {
            throw new KeyNotFoundException($"Company with ID {id} not found.");
        }

        return await _companyRepository.DeleteAsync(id);
    }

    public async Task<IEnumerable<ReviewDto>> GetReviewsAsync(string companyId)
    {
        var company = await _companyRepository.GetByIdAsync(companyId);
        if (company == null)
        {
            throw new KeyNotFoundException($"Company with ID {companyId} not found.");
        }

        var reviews = await _reviewRepository.FindAsync(r => r.CompanyId == companyId);
        return reviews.Select(r => new ReviewDto
        {
            Id = r.Id,
            UserId = r.UserId,
            CompanyId = r.CompanyId,
            Rating = r.Rating,
            Comment = r.Comment,
            CreatedAt = r.CreatedAt,
            UpdatedAt = r.UpdatedAt
        });
    }

    public async Task UpdateCompanyRatingAsync(string companyId)
    {
        var reviews = await _reviewRepository.FindAsync(r => r.CompanyId == companyId);
        var reviewList = reviews.ToList();

        var company = await _companyRepository.GetByIdAsync(companyId);
        if (company == null)
        {
            throw new KeyNotFoundException($"Company with ID {companyId} not found.");
        }

        if (reviewList.Any())
        {
            company.Rating = reviewList.Average(r => r.Rating);
        }
        else
        {
            company.Rating = 0.0;
        }

        company.UpdatedAt = DateTime.UtcNow;
        await _companyRepository.UpdateAsync(companyId, company);
    }

    private static CompanyDto MapToDto(Company company)
    {
        return new CompanyDto
        {
            Id = company.Id,
            Name = company.Name,
            Industry = company.Industry,
            Location = company.Location,
            Description = company.Description,
            Website = company.Website,
            Rating = company.Rating,
            CreatedAt = company.CreatedAt,
            UpdatedAt = company.UpdatedAt
        };
    }
}
