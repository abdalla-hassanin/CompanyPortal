using AutoMapper;
using CompanyPortal.Application.Common.Response;

namespace CompanyPortal.Application.Features.Auth;

public class AuthMappingProfile: Profile
{
    public AuthMappingProfile()
    {
        CreateMap<AuthResult, AuthDto>();
    }
}
