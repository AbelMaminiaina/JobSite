using JobSite.Application.DTOs.Auth;

namespace JobSite.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
    Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
    Task<AuthResponseDto> GoogleLoginAsync(GoogleLoginDto googleLoginDto);
}
