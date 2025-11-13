using CompanyPortal.Application.Common.Response;
using CompanyPortal.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace CompanyPortal.Application.Features.Auth.Commands;

public record RevokeTokenCommand(string Username) : IRequest<ApiResponse<bool>>;

public class RevokeTokenCommandValidator : AbstractValidator<RevokeTokenCommand>
{
    public RevokeTokenCommandValidator()
    {
        RuleFor(x => x.Username).NotEmpty().WithMessage("Username is required.");
    }
}

// Revokes the refresh token for the specified user
public class RevokeTokenCommandHandler(
    UserManager<ApplicationUser> userManager,
    ILogger<RevokeTokenCommandHandler> logger) 
    : IRequestHandler<RevokeTokenCommand, ApiResponse<bool>>
{
    public async Task<ApiResponse<bool>> Handle(RevokeTokenCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Attempting to revoke token for user {Username}", request.Username);

        try
        {
            // Find user by username
            var user = await userManager.FindByNameAsync(request.Username);
            if (user == null)
            {
                logger.LogWarning("Failed to revoke token. User not found: {UserName}", request.Username);
                return ApiResponse<bool>.Factory.BadRequest("Invalid username");
            }

            // Clear refresh token
            user.RefreshToken = null;
            await userManager.UpdateAsync(user);

            logger.LogInformation("Token revoked successfully for user {Username}", request.Username);
            return ApiResponse<bool>.Factory.Success(true, "Token revoked successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while revoking token for user {Username}", request.Username);
            throw;
        }
    }
}