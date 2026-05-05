using E_Commerce.Application.Features.AuthDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Interface.IService
{
    public interface IAuthService
    {
        Task<AuthenticationResponse> RegisterAsync(RegisterDto dto);
        Task<AuthenticationResponse> LoginAsync(LoginDto dto);
        Task<bool> SignOut(string email);
        Task<AuthenticationResponse> GenerateNewAccessToken(TokenModel tokenModel);
    }
}
