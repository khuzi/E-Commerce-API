using E_Commerce.Application.Features.AuthDTO;
using E_Commerce.Application.Interface.IService;
using E_Commerce.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IJwtService _jwtService;

        public AuthService(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IJwtService jwtService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtService = jwtService;
        }

        public async Task<AuthenticationResponse> RegisterAsync(RegisterDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user != null)
            {
                throw new Exception("This email is already registered.");
            }
            var registeringUser = new ApplicationUser()
            {
                UserName = dto.Email,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName
            };

            var result = await _userManager.CreateAsync(registeringUser, dto.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(registeringUser, "customer");

                var roles = await _userManager.GetRolesAsync(registeringUser);

                var authenticationResponse = _jwtService.GenerateJwtToken(registeringUser ,roles);

                registeringUser.RefreshToken = authenticationResponse.RefreshToken;
                registeringUser.RefreshTokenExpirationTime = authenticationResponse.RefreshTokenExpirationDateTime;

                await _userManager.UpdateAsync(registeringUser);
                
                return authenticationResponse;
            }
            return null;
        }

        public async Task<AuthenticationResponse> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                return null;
            }
            var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false);
            
            if (result.Succeeded)
            {
                var roles = await _userManager.GetRolesAsync(user);

                var authenticationResponse = _jwtService.GenerateJwtToken(user , roles);

                user.RefreshToken = authenticationResponse.RefreshToken;
                user.RefreshTokenExpirationTime = authenticationResponse.RefreshTokenExpirationDateTime;

                await _userManager.UpdateAsync(user);
                
                return authenticationResponse;
            }
            return null;
        }
        public async Task<bool> SignOut(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return false;
            }
            user.RefreshToken = null;
            user.RefreshTokenExpirationTime = null;

            var result = await _userManager.UpdateAsync(user);

            return result.Succeeded;
        }
        public async Task<AuthenticationResponse> GenerateNewAccessToken(TokenModel tokenModel)
        {
            if (tokenModel == null)
            {
                return null;
            }
            ClaimsPrincipal? principal = _jwtService.GetPrincipalFromExpiredToken(tokenModel.Token);
            if (principal == null)
            {
                return null;
            }
            string? email = principal.FindFirstValue(ClaimTypes.Email);
            ApplicationUser? user = await _userManager.FindByEmailAsync(email);

            if (user == null || user.RefreshToken != tokenModel.RefreshToken || user.RefreshTokenExpirationTime <= DateTime.UtcNow)
            {
                return null;
            }
            var roles = await _userManager.GetRolesAsync(user);

            AuthenticationResponse? authResponse = _jwtService.GenerateJwtToken(user , roles);

            user.RefreshToken = authResponse.RefreshToken;
            user.RefreshTokenExpirationTime = authResponse.RefreshTokenExpirationDateTime;

            await _userManager.UpdateAsync(user);

            return authResponse;
        }
    }
}