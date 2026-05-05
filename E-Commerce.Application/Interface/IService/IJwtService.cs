using E_Commerce.Application.Features.AuthDTO;
using E_Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Interface.IService
{
    public interface IJwtService
    {
        AuthenticationResponse GenerateJwtToken(ApplicationUser user , IList<string> roles);
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    }
}
