using Google.Apis.Auth;
using JobSite.Application.Configuration;
using JobSite.Application.DTOs.Auth;
using JobSite.Application.Interfaces;
using JobSite.Domain.Entities;
using JobSite.Domain.Interfaces;
using Microsoft.Extensions.Options;

namespace JobSite.Application.Services;

public class AuthService : IAuthService
{
    private readonly IRepository<User> _userRepository;
    private readonly IPasswordHashService _passwordHashService;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly JwtSettings _jwtSettings;
    private readonly GoogleAuthSettings _googleAuthSettings;

    public AuthService(
        IRepository<User> userRepository,
        IPasswordHashService passwordHashService,
        IJwtTokenService jwtTokenService,
        IOptions<JwtSettings> jwtSettings,
        IOptions<GoogleAuthSettings> googleAuthSettings)
    {
        _userRepository = userRepository;
        _passwordHashService = passwordHashService;
        _jwtTokenService = jwtTokenService;
        _jwtSettings = jwtSettings.Value;
        _googleAuthSettings = googleAuthSettings.Value;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto)
    {
        // Check if user already exists
        var existingUsers = await _userRepository.FindAsync(u => u.Email == registerDto.Email);
        if (existingUsers.Any())
        {
            throw new InvalidOperationException("User with this email already exists.");
        }

        // Create new user
        var user = new User
        {
            FirstName = registerDto.FirstName,
            LastName = registerDto.LastName,
            Email = registerDto.Email,
            PasswordHash = _passwordHashService.HashPassword(registerDto.Password),
            Role = registerDto.Role,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _userRepository.CreateAsync(user);

        // Generate JWT token
        var token = _jwtTokenService.GenerateToken(user);

        return new AuthResponseDto
        {
            Token = token,
            UserId = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = user.Role.ToString(),
            ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes)
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
    {
        // Find user by email
        var users = await _userRepository.FindAsync(u => u.Email == loginDto.Email);
        var user = users.FirstOrDefault();

        if (user == null)
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        // Verify password
        if (!_passwordHashService.VerifyPassword(loginDto.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        // Update last login time
        user.LastLoginAt = DateTime.UtcNow;
        await _userRepository.UpdateAsync(user.Id, user);

        // Generate JWT token
        var token = _jwtTokenService.GenerateToken(user);

        return new AuthResponseDto
        {
            Token = token,
            UserId = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = user.Role.ToString(),
            ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes)
        };
    }

    public async Task<AuthResponseDto> GoogleLoginAsync(GoogleLoginDto googleLoginDto)
    {
        try
        {
            // Validate the Google ID token
            var validationSettings = new GoogleJsonWebSignature.ValidationSettings
            {
                Audience = new[] { _googleAuthSettings.ClientId }
            };

            var payload = await GoogleJsonWebSignature.ValidateAsync(googleLoginDto.IdToken, validationSettings);

            if (payload == null)
            {
                throw new UnauthorizedAccessException("Invalid Google token.");
            }

            // Check if user exists
            var users = await _userRepository.FindAsync(u => u.Email == payload.Email);
            var user = users.FirstOrDefault();

            if (user == null)
            {
                // Create new user from Google account
                user = new User
                {
                    FirstName = payload.GivenName ?? "",
                    LastName = payload.FamilyName ?? "",
                    Email = payload.Email,
                    GoogleId = payload.Subject,
                    AuthProvider = "Google",
                    ProfilePictureUrl = payload.Picture,
                    Role = UserRole.Candidate, // Default role
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                await _userRepository.CreateAsync(user);
            }
            else
            {
                // Update existing user with Google info if not already set
                if (string.IsNullOrEmpty(user.GoogleId))
                {
                    user.GoogleId = payload.Subject;
                    user.AuthProvider = "Google";
                    user.ProfilePictureUrl = payload.Picture;
                    user.UpdatedAt = DateTime.UtcNow;
                }

                // Update last login time
                user.LastLoginAt = DateTime.UtcNow;
                await _userRepository.UpdateAsync(user.Id, user);
            }

            // Generate JWT token
            var token = _jwtTokenService.GenerateToken(user);

            return new AuthResponseDto
            {
                Token = token,
                UserId = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Role = user.Role.ToString(),
                ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes)
            };
        }
        catch (Exception ex)
        {
            throw new UnauthorizedAccessException($"Google authentication failed: {ex.Message}");
        }
    }
}
