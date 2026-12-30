
using System.Security.Claims;
using gas_meter_frontend.Models.Authentication;
using gas_meter_frontend.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace gas_meter_frontend.Controllers
{
    [Route("auth")]
    public class AuthenticationController : ControllerBase
    {
        private readonly AuthenticationApiService _authenticationApiService;

        public AuthenticationController(AuthenticationApiService authenticationApiService)
        {
            _authenticationApiService = authenticationApiService;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            [FromForm] LoginRequest request)
        {
            if (!ModelState.IsValid)
            {
                return Redirect("/login?error=invalid");
            }

            LoginResponse? response =
                await _authenticationApiService.LoginAsync(request);

            if (response == null)
            {
                return Redirect("/login?error=credentials");
            }

            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    response.AdminId.ToString()),

                new Claim(ClaimTypes.Email, response.Email),

                new Claim(ClaimTypes.Name, response.FullName),

                new Claim(ClaimTypes.Role, "Admin")
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            var authenticationProperties =
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = response.ExpiresAt
                };

            // Store the backend JWT inside the protected
            // authentication ticket, not browser localStorage.
            authenticationProperties.StoreTokens(
                new[]
                {
                    new AuthenticationToken
                    {
                        Name = "access_token",
                        Value = response.AccessToken
                    }
                });

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                authenticationProperties);

            return Redirect("/");
        }

        [Authorize]
        [HttpPost("logout")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return Redirect("/login");
        }
    }
}
