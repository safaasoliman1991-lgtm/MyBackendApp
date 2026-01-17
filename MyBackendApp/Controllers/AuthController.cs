using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using MyBackendApp.Models;
using MyBackendApp.Services;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace MyBackendApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly IRefreshTokenStore _refreshTokenStore;
        private readonly IUserService _userService;

        public AuthController(
            IConfiguration config,
            IRefreshTokenStore refreshTokenStore,
            IUserService userService)
        {
            _config = config;
            _refreshTokenStore = refreshTokenStore;
            _userService = userService;
        }

        [HttpPost("login")]
        [EnableRateLimiting("fixed")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            // Validate input
            if (!ModelState.IsValid)
            {
                return BadRequest(new { message = "Invalid request" });
            }

            var user = await _userService.ValidateCredentialsAsync(
                request.Username,
                request.Password
            );

            if (user == null)
            {
                // Generic error message (don't reveal if username exists)
                return Unauthorized(new { message = "Invalid credentials" });
            }

            var accessToken = GenerateJwtToken(
                user.Id,
                user.Username,
                user.Roles,
                user.Permissions // NEW: Include permissions
            );

            // Set access token in HttpOnly cookie
            SetAuthCookie("accessToken", accessToken,
                DateTime.UtcNow.AddMinutes(15));

            var refreshToken = await GenerateAndStoreRefreshTokenAsync(user.Id);

            // Set refresh token in separate HttpOnly cookie
            SetAuthCookie("refreshToken", refreshToken.Token,
                refreshToken.ExpiresAtUtc);

            // Return user info including permissions
            return Ok(new
            {
                user = new
                {
                    id = user.Id,
                    username = user.Username,
                    roles = user.Roles,
                    permissions = user.Permissions // NEW: Return permissions
                }
            });
        }

        [HttpGet("status")]
        [Authorize]
        public IActionResult CheckSessionStatus()
        {
            var user = new
            {
                id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                username = User.Identity?.Name,
                roles = User.Claims
                    .Where(c => c.Type == ClaimTypes.Role)
                    .Select(c => c.Value)
                    .ToArray(),
                permissions = User.Claims
                    .Where(c => c.Type == "Permission")
                    .Select(c => c.Value)
                    .ToArray()
            };

            return Ok(new { user });
        }

        [HttpPost("refresh")]
        [EnableRateLimiting("fixed")]
        public async Task<IActionResult> Refresh()
        {
            var refreshTokenValue = Request.Cookies["refreshToken"];

            if (string.IsNullOrEmpty(refreshTokenValue))
            {
                return Unauthorized(new { message = "No refresh token" });
            }

            var storedToken = await _refreshTokenStore.GetAsync(refreshTokenValue);

            if (storedToken == null ||
                storedToken.IsRevoked ||
                storedToken.ExpiresAtUtc <= DateTime.UtcNow)
            {
                return Unauthorized(new { message = "Invalid refresh token" });
            }

            var user = await _userService.GetByIdAsync(storedToken.UserId);

            if (user == null)
            {
                return Unauthorized(new { message = "User not found" });
            }

            // Revoke old refresh token
            await _refreshTokenStore.RevokeAsync(storedToken.Token);

            // Generate new tokens with updated permissions
            var newRefreshToken = await GenerateAndStoreRefreshTokenAsync(user.Id);
            var newAccessToken = GenerateJwtToken(
                user.Id,
                user.Username,
                user.Roles,
                user.Permissions // Include permissions
            );

            // Set both tokens in cookies
            SetAuthCookie("accessToken", newAccessToken,
                DateTime.UtcNow.AddMinutes(15));
            SetAuthCookie("refreshToken", newRefreshToken.Token,
                newRefreshToken.ExpiresAtUtc);

            return Ok(new { message = "Token refreshed" });
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var refreshTokenValue = Request.Cookies["refreshToken"];

            if (!string.IsNullOrEmpty(refreshTokenValue))
            {
                await _refreshTokenStore.RevokeAsync(refreshTokenValue);
            }

            // Clear both cookies
            Response.Cookies.Delete("refreshToken");
            Response.Cookies.Delete("accessToken");

            return Ok(new { message = "Logged out" });
        }

        private void SetAuthCookie(string name, string value, DateTime expires)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = expires,
                Path = "/"
            };
            Response.Cookies.Append(name, value, cookieOptions);
        }

        private string GenerateJwtToken(
            string userId,
            string username,
            IEnumerable<string> roles,
            IEnumerable<string> permissions) // NEW: Add permissions parameter
        {
            var jwtSettings = _config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, userId),
                new Claim(JwtRegisteredClaimNames.UniqueName, username),
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            // Add role claims
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            // NEW: Add permission claims
            foreach (var permission in permissions)
            {
                claims.Add(new Claim("Permission", permission));
            }

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expires = DateTime.UtcNow.AddMinutes(
                double.Parse(jwtSettings["AccessTokenExpirationMinutes"]!));

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private async Task<RefreshToken> GenerateAndStoreRefreshTokenAsync(string userId)
        {
            var jwtSettings = _config.GetSection("Jwt");
            var days = double.Parse(jwtSettings["RefreshTokenExpirationDays"]!);

            var randomBytes = RandomNumberGenerator.GetBytes(64);
            var refreshTokenString = Convert.ToBase64String(randomBytes);

            var refreshToken = new RefreshToken
            {
                Token = refreshTokenString,
                UserId = userId,
                ExpiresAtUtc = DateTime.UtcNow.AddDays(days),
                IsRevoked = false
            };

            await _refreshTokenStore.SaveAsync(refreshToken);
            return refreshToken;
        }
    }

    // Add validation attributes
    public class LoginRequest
    {
        [Required]
        [StringLength(30, MinimumLength = 4)]
        [RegularExpression(@"^[\S]{4,30}$")]
        public string Username { get; set; } = string.Empty;

        [Required]
        [StringLength(30, MinimumLength = 8)]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[@$!%*?&])[\S]{8,30}$")]
        public string Password { get; set; } = string.Empty;
    }
}