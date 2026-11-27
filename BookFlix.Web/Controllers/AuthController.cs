using BookFlix.Web.Extensions;
using BookFlix.Web.Helpers;
using BookFlix.Core.Service_Interfaces;
using BookFlix.Web.Dtos.Auth;
using BookFlix.Web.Dtos.User;
using BookFlix.Web.Mapper_Interfaces;
using BookFlix.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace BookFlix.Web.Controllers
{
    [Route("api/auth")]
    [EnableRateLimiting("AuthLimiter")]
    public class AuthController : ApiController
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService;
        private readonly IUserMapper _userMapper;
        private readonly IJwtService _jwtService;
        private readonly IExternalAuthService _externalAuthService;
        private readonly IConfiguration _configuration;

        public AuthController(IAuthService authService, IUserService userService, IUserMapper userMapper, IJwtService jwtService, IExternalAuthService externalAuthService, IConfiguration configuration)
        {
            _authService = authService;
            _userService = userService;
            _userMapper = userMapper;
            _jwtService = jwtService;
            _externalAuthService = externalAuthService;
            _configuration = configuration;
        }

        [HttpPost("signup")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> SignupAsync(UserCreateDto userCreateDto)
        {
            var user = _userMapper.ToUser(userCreateDto);
            var result = await _userService.AddUserAsUserAsync(user);

            if (result.IsFailure) return HandleFailure(result);
            string ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
            var authResult = await _authService.LoginAsync(userCreateDto.Email, userCreateDto.Password, ipAddress);
            if (authResult.IsFailure) return HandleFailure(authResult);

            Response.SetTokenCookies(authResult.Value.AccessToken, authResult.Value.RefreshToken, _configuration);

            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("signup/admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> SignupAsAdminAsync(UserCreateDto userCreateDto)
        {
            var user = _userMapper.ToUser(userCreateDto);
            var result = await _userService.AddUserAsAdminAsync(user);

            if (result.IsFailure) return HandleFailure(result);

            string ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
            var authResult = await _authService.LoginAsync(userCreateDto.Email, userCreateDto.Password, ipAddress);

            if (authResult.IsFailure) return HandleFailure(authResult);

            Response.SetTokenCookies(authResult.Value.AccessToken, authResult.Value.RefreshToken, _configuration);

            return Ok();
        }

        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> LoginAsync([FromBody] LoginDto loginDto)
        {
            string ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
            var result = await _authService.LoginAsync(loginDto.Email, loginDto.Password, ipAddress);

            if (result.IsFailure) return HandleFailure(result);

            Response.SetTokenCookies(result.Value.AccessToken, result.Value.RefreshToken, _configuration);

            return Ok(new { token = result.Value.AccessToken });
        }

        [HttpGet("external-login")]
        [DisableRateLimiting]
        [ProducesResponseType(StatusCodes.Status302Found)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ExternalLoginAsync([FromQuery] int providerId, [FromQuery] string returnUrl)
        {
            var callbackUrl = Url.RouteUrl("ExternalCallback", new { providerId, returnUrl });

            var result = await _externalAuthService.CreateChallengeAsync(providerId, callbackUrl, returnUrl);
            if (result.IsFailure) return HandleFailure(result);

            return Challenge(result.Value.Properties, result.Value.Name);
        }

        [HttpGet("external-callback", Name = "ExternalCallback")]
        [DisableRateLimiting]
        [ProducesResponseType(StatusCodes.Status302Found)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> ExternalCallbackAsync([FromQuery] int providerId, [FromQuery] string returnUrl)
        {
            var result = await _externalAuthService.HandleCallbackAsync(HttpContext, providerId, returnUrl);
            if (result.IsFailure) return HandleFailure(result);

            Response.SetTokenCookies(result.Value.AccessToken, result.Value.RefreshToken, _configuration);

            var clientRedirectUrl = RedirectHelper.ResolveOAuthRedirectUrl(Url, _configuration, result.Value.ReturnUrl);
            return Redirect(clientRedirectUrl);
        }

        [HttpPost("refresh")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> RefreshAsync()
        {
            var refreshToken = Request.GetRefreshTokenFromCookies();

            var result = await _userService.UpdateUserRefreshTokenAsync(refreshToken);

            if (result.IsFailure) return HandleFailure(result);

            Response.SetTokenCookies(result.Value.AccessToken, result.Value.RefreshToken, _configuration);

            return Ok();
        }

        [HttpPost("logout")]
        [DisableRateLimiting]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> LogoutAsync()
        {
            var refreshToken = Request.GetRefreshTokenFromCookies();
            await _userService.RevokeUserRefreshTokenAsync(refreshToken);
            Response.DeleteTokenCookies(_configuration);

            return Ok();
        }

        [HttpPost("is-authenticated")]
        [DisableRateLimiting]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> IsAuthenticatedAsync()
        {
            var refreshToken = Request.GetRefreshTokenFromCookies();

            var isAuthenticated = await _jwtService.IsValidRefreshToken(refreshToken);

            return Ok(isAuthenticated);
        }
    }
}
