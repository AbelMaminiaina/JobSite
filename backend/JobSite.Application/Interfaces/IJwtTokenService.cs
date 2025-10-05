using JobSite.Domain.Entities;

namespace JobSite.Application.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}
