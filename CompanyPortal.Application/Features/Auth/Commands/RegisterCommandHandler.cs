using CompanyPortal.Application.Common.Response;
using CompanyPortal.Domain.Entities;
using CompanyPortal.Domain.Options;
using CompanyPortal.Infrastructure.Context;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CompanyPortal.Application.Features.Auth.Commands;

public record RegisterCommand(
    string Username,
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string Role // "Admin" or "User"
) : IRequest<ApiResponse<bool>>;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Username).NotEmpty().WithMessage("Username is required.");
        RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("A valid email is required.");
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8)
            .WithMessage("Password must be at least 8 characters long.");
        RuleFor(x => x.FirstName).NotEmpty().WithMessage("First name is required.");
        RuleFor(x => x.LastName).NotEmpty().WithMessage("Last name is required.");
        RuleFor(x => x.Role).NotEmpty().Must(role => role == "Admin" || role == "User")
            .WithMessage("Role must be either 'Admin' or 'User'.");
    }
}

// Registers a new user (Admin or regular User) with role assignment and email confirmation
public class RegisterCommandHandler(
    UserManager<ApplicationUser> userManager,
    ApplicationDbContext context,
    IOptions<SecretOptions> secretOptions,
    ILogger<RegisterCommandHandler> logger)
    : IRequestHandler<RegisterCommand, ApiResponse<bool>>
{
    public async Task<ApiResponse<bool>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Attempting to register new {Role} with username {Username}", 
            request.Role, request.Username);

        try
        {
            // Check for existing email
            var existingEmail = await userManager.FindByEmailAsync(request.Email);
            if (existingEmail != null)
            {
                logger.LogWarning("Email {Email} is already registered", request.Email);
                return ApiResponse<bool>.Factory.BadRequest("This email is already registered");
            }

            // Check for existing username
            var existingUsername = await userManager.FindByNameAsync(request.Username);
            if (existingUsername != null)
            {
                logger.LogWarning("Username {Username} is already taken", request.Username);
                return ApiResponse<bool>.Factory.BadRequest("This username is already taken");
            }

            // Create ApplicationUser
            var user = new ApplicationUser
            {
                UserName = request.Username,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Role = request.Role,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                logger.LogWarning("User registration failed for username {Username}. Errors: {Errors}",
                    request.Username, string.Join(", ", result.Errors.Select(e => e.Description)));
                return ApiResponse<bool>.Factory.BadRequest(
                    $"Registration failed. Errors: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }

            // Assign role to Identity
            await userManager.AddToRoleAsync(user, request.Role);

            // No need to save to context as UserManager already saved to database
            
            logger.LogInformation("{Role} registered successfully with username {Username}", 
                request.Role, request.Username);
            
            return ApiResponse<bool>.Factory.Created(true, 
                $"{request.Role} registered successfully. Please check your email to confirm your account.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred during {Role} registration for username {Username}", 
                request.Role, request.Username);
            throw;
        }
    }
}