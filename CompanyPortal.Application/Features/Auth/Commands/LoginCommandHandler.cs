using System.Security.Claims;
using AutoMapper;
using CompanyPortal.Application.Common.Response;
using CompanyPortal.Domain.Entities;
using CompanyPortal.Domain.Interfaces.Services;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.JsonWebTokens;

namespace CompanyPortal.Application.Features.Auth.Commands;

public record LoginCommand(string Email, string Password) : IRequest<ApiResponse<AuthDto>>;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("A valid email is required.");
        RuleFor(x => x.Password).NotEmpty().WithMessage("Password is required.");
    }
}

public class LoginCommandHandler(
    UserManager<ApplicationUser> userManager,
    ITokenService tokenService,
    IMapper mapper,
    ILogger<LoginCommandHandler> logger)
    : IRequestHandler<LoginCommand, ApiResponse<AuthDto>>
{
    private const int RefreshTokenExpiryDays = 7;

    public async Task<ApiResponse<AuthDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Attempting login for user with email {Email}", request.Email);

        try
        {
            var user = await userManager.FindByEmailAsync(request.Email);
            if (user is null || !await userManager.CheckPasswordAsync(user, request.Password))
            {
                logger.LogWarning("Failed login attempt for user: {Email}", request.Email);
                return ApiResponse<AuthDto>.Factory.Unauthorized("Invalid email or password");
            }

            var userRole = (await userManager.GetRolesAsync(user)).FirstOrDefault();

            var authClaims = GenerateAuthClaims(user, userRole);
            var token = tokenService.GenerateAccessToken(authClaims);
            var refreshToken = tokenService.GenerateRefreshToken();
            var tokenExpiration = DateTime.UtcNow.AddMinutes(tokenService.GetAccessTokenExpirationMinutes());

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(RefreshTokenExpiryDays);
            await userManager.UpdateAsync(user);

            var authResult = new AuthResult
            {
                Succeeded = true,
                Role = userRole,
                UserId = user.Id,
                Token = token,
                RefreshToken = refreshToken,
                TokenExpiration = tokenExpiration,
                Message = "Login successful"
            };


            return ApiResponse<AuthDto>.Factory.Success(
                mapper.Map<AuthDto>(authResult),
                "Login successful"
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred during login attempt for user with email {Email}", request.Email);
            throw;
        }
    }

    private List<Claim> GenerateAuthClaims(ApplicationUser user, string? userRole)
    {
        var authClaims = new List<Claim>
        {
            new(ClaimTypes.Name, user.UserName!),
            new(ClaimTypes.NameIdentifier, user.Id),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
                ClaimValueTypes.Integer64),
            new(ClaimTypes.Role, userRole ?? string.Empty)
        };

        return authClaims;
    }
}