using AutoMapper;
using CompanyPortal.Application.Common.Response;
using CompanyPortal.Domain.Entities;
using CompanyPortal.Domain.Interfaces.Services;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace CompanyPortal.Application.Features.Auth.Commands;

public record RefreshTokenCommand(string AccessToken, string RefreshToken) : IRequest<ApiResponse<AuthDto>>;

public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(x => x.AccessToken).NotEmpty().WithMessage("Access token is required.");
        RuleFor(x => x.RefreshToken).NotEmpty().WithMessage("Refresh token is required.");
    }
}

public class RefreshTokenCommandHandler(
    UserManager<ApplicationUser> userManager,
    ITokenService tokenService,
    IMapper mapper,
    ILogger<RefreshTokenCommandHandler> logger) 
    : IRequestHandler<RefreshTokenCommand, ApiResponse<AuthDto>>
{
    private const int RefreshTokenExpiryDays = 7;

    public async Task<ApiResponse<AuthDto>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Attempting to refresh token");

        try
        {
            var principal = tokenService.GetPrincipalFromExpiredToken(request.AccessToken);
            if (principal.Identity?.Name is null)
            {
                logger.LogWarning("Invalid access token or refresh token");
                return ApiResponse<AuthDto>.Factory.BadRequest("Invalid access token or refresh token");
            }

            var user = await userManager.FindByNameAsync(principal.Identity.Name);
            if (!IsRefreshTokenValid(user, request.RefreshToken))
            {
                logger.LogWarning("Invalid refresh token for user: {UserName}", principal.Identity.Name);
                return ApiResponse<AuthDto>.Factory.BadRequest("Invalid access token or refresh token");
            }

            var newAccessToken = tokenService.GenerateAccessToken(principal.Claims);
            var newRefreshToken = tokenService.GenerateRefreshToken();
            var tokenExpiration = DateTime.UtcNow.AddMinutes(tokenService.GetAccessTokenExpirationMinutes());

            user!.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(RefreshTokenExpiryDays);
            await userManager.UpdateAsync(user);

            var result = new AuthResult
            {
                Succeeded = true,
                Token = newAccessToken,
                RefreshToken = newRefreshToken,
                TokenExpiration = tokenExpiration,
                Message = "Token refreshed successfully"
            };

            var authDto = mapper.Map<AuthDto>(result);
            logger.LogInformation("Token refreshed successfully for user {UserId}", user.Id);
            return ApiResponse<AuthDto>.Factory.Success(authDto, result.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred during token refresh");
            throw;
        }
    }

    private static bool IsRefreshTokenValid(ApplicationUser? user, string refreshToken) =>
        user?.RefreshToken == refreshToken && user.RefreshTokenExpiryTime > DateTime.UtcNow;
}