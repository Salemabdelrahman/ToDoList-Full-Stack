using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TodoList.Api.DTOs;
using TodoList.Api.Interfaces;
using TodoList.Api.Models;

namespace TodoList.Api.Services
{
    public class AuthServices : IAuthService
    {

        // ========================== Configuration: =========================== 
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        public AuthServices(UserManager<ApplicationUser> userManager, IConfiguration config)
        {
            _userManager = userManager;
            _configuration = config;
        }



        // ========================== Methods: =========================== 
        // ----------- RegisterAsync 
        public async Task<IdentityResult> RegisterAsync(RegisterDto dto)
        {
            var user = new ApplicationUser
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                UserName = dto.Email,
                Address = dto.Address,
                City = dto.City,
                PhoneNumber = dto.PhoneNumber
            };
            return await _userManager.CreateAsync(user, dto.Password);
        }

        // ----------- LoginAsync
        public async Task<(string Token, string RefreshToken, string Email)?> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
                return null;

            var token = GenerateJwtToken(user);
            var refreshToken = GenerateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.Now.AddDays(7);
            await _userManager.UpdateAsync(user);

            return (token, refreshToken, user.Email);
        }

        public async Task<(string Token, string RefreshToken)?> RefreshTokenAsync(TokenDto dto)
        {
            var principal = GetPrincipalFromExpiredToken(dto.Token);
            var email = principal?.FindFirst(ClaimTypes.Email)?.Value;

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null || user.RefreshToken != dto.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.Now)
                return null;

            var newToken = GenerateJwtToken(user);
            var newRefreshToken = GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;
            await _userManager.UpdateAsync(user);

            return (newToken, newRefreshToken);
        }



        // ================= JWT =================
        private string GenerateJwtToken(ApplicationUser user)
        {
            var Jwt = _configuration.GetSection("Jwt"); // Get Informations for Token
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id), // Get NameIdentifier by id 
                new Claim(ClaimTypes.Email, user.Email) // Get Email By User Email
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Jwt["Key"])); // Token forgery is prohibited يمنع التوكن يتزور

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken( // Create Token
                    issuer: Jwt["Issuer"], // Expected with a secret key
                    audience: Jwt["Audience"],
                    claims: claims,
                    expires: DateTime.Now.AddHours(2), // The Token Is Valid or Two Hours
                    signingCredentials: creds
                );

            return new JwtSecurityTokenHandler().WriteToken(token); // Convert the Token To String

        }

        // ================= REFRESH TOKEN =================
        private string GenerateRefreshToken()
        {
            var randomBytes = new byte[32];

            using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();

            rng.GetBytes(randomBytes);

            return Convert.ToBase64String(randomBytes);
        }




        private ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
        {
            var Jwt = _configuration.GetSection("Jwt");

            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = true,
                ValidateIssuer = true,
                ValidateIssuerSigningKey = true,
                ValidateLifetime = false, // 

                ValidIssuer = Jwt["Issuer"],
                ValidAudience = Jwt["Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(Jwt["Key"])
                )
            };

            var tokenHandler = new JwtSecurityTokenHandler();

            var principal = tokenHandler.ValidateToken(
                token,
                tokenValidationParameters,
                out SecurityToken securityToken
            );

            var jwtSecurityToken = securityToken as JwtSecurityToken;

            if (jwtSecurityToken == null)
                throw new SecurityTokenException("Invalid token");

            return principal;
        }

    }
}
