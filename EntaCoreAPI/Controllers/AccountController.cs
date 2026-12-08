using Application.DTOs;
using Application.Interfaces;
using Domain.CommonModels;
using Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EntaCoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public Task<IActionResult> Login([FromBody] LoginRequest request)
            => ExecuteAsync(() => _accountService.Login(request));

        [AllowAnonymous]
        [HttpPost("verify-login-otp")]
        public Task<IActionResult> VerifyLoginOtp([FromBody] VerifyLoginOTPRequest request)
            => ExecuteAsync(() => _accountService.VerifyLoginOtp(request));

        [AllowAnonymous]
        [HttpPost("forgot-password")]
        public Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
            => ExecuteAsync(() => _accountService.ForgotPassword(request));

        [AllowAnonymous]
        [HttpPost("reset-password")]
        public Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
            => ExecuteAsync(() => _accountService.ResetPassword(request));

        [Authorize]
        [HttpPost("change-password")]
        public Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
            => ExecuteAsync(() => _accountService.ChangePassword(request));

        [AllowAnonymous]
        [HttpPost("login-otp-regenerate")]
        public Task<IActionResult> LoginOtpRegenerate([FromBody] LoginOTPRegenerateRequest request)
            => ExecuteAsync(() => _accountService.LoginOtpRegenerate(request));

        [Authorize]
        [HttpPost("logout")]
        public Task<IActionResult> Logout()
            => ExecuteAsync(_accountService.LogoutAsync);

        private async Task<IActionResult> ExecuteAsync(Func<Task<ResponseJson>> action)
        {
            try
            {
                return Ok(await action());
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new ResponseJson(new Meta(ex.StatusCode, ex.Message)));
            }
        }
    }
}
