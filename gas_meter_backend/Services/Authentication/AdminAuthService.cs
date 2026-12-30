
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using gas_meter_backend.Authentication;
using gas_meter_backend.Helpers.Authentication;
using gas_meter_backend.Models.Authentication;
using gas_meter_backend.Repositories.Interfaces;
using gas_meter_backend.Services.Interfaces;
using Microsoft.IdentityModel.Tokens;

namespace gas_meter_backend.Services.Authentication
{
    public class AdminAuthService : IAdminAuthService
    {
        private readonly IAdminAuthRepository _adminAuthRepository;
        private readonly TokenSettings _tokenSettings;

        public AdminAuthService(
            IAdminAuthRepository adminAuthRepository,
            TokenSettings tokenSettings)
        {
            _adminAuthRepository = adminAuthRepository;
            _tokenSettings = tokenSettings;
        }

        public async Task<LoginResponse?> LoginAsync(
            LoginRequest request)
        {
            // 1. Find Admin using email.
            AdminUser? admin =
                await _adminAuthRepository.GetByEmailAsync(
                    request.Email.Trim());

            // 2. Check Admin existence and active status.
            if (admin == null || !admin.IsActive)
            {
                return null;
            }

            // 3. Verify password.
            bool isPasswordValid =
                PasswordHasherHelper.VerifyPassword(
                    request.Password,
                    admin.PasswordHash);

            if (!isPasswordValid)
            {
                return null;
            }

            // 4. Generate JWT token.
            string fullName =
                $"{admin.FirstName} {admin.LastName}".Trim();

            DateTime expiresAt = DateTime.UtcNow.AddMinutes(
                _tokenSettings.ExpiryInMinutes);

            var claims = new[]
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    admin.AdminId.ToString()),

                new Claim(ClaimTypes.Email, admin.Email),

                new Claim(
                    ClaimTypes.Name,
                    fullName),

                new Claim(ClaimTypes.Role, "Admin"),

                new Claim(
                    JwtRegisteredClaimNames.Jti,
                    Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_tokenSettings.SecretKey));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _tokenSettings.Issuer,
                audience: _tokenSettings.Audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials);

            string accessToken =
                new JwtSecurityTokenHandler().WriteToken(token);

            // 5. Return login response.
            return new LoginResponse
            {
                AccessToken = accessToken,
                TokenType = "Bearer",
                ExpiresAt = expiresAt,
                AdminId = admin.AdminId,
                Email = admin.Email,
                FullName = fullName
            };
        }
    }
}
