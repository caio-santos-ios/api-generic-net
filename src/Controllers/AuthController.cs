using api_generic.src.Interfaces.Auth;
using api_generic.src.Models;
using api_generic.src.Models.Base;
using api_generic.src.Responses.Auth;
using api_generic.src.Shared.DTOs.Auth;
using api_generic.src.Shared.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api_generic.src.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> LoginAsync([FromBody] LoginDTO user)
        {
            if (user == null) return BadRequest("Dados inválidos");

            ResponseApi<AuthResponse> response = await authService.LoginAsync(user);
            return response.IsSuccess ? Ok(new {response.Data}) : BadRequest(new{response.Data, response.Message});
        }
        
        [HttpPost]
        [Route("refresh-token")]
        public async Task<IActionResult> RefreshTokenAsync()
        {
            ResponseApi<AuthResponse> response = await authService.RefreshTokenAsync(Request.Headers.Authorization[0]!.Split(" ")[1]);
            return response.IsSuccess ? Ok(new {response.Data}) : BadRequest(new{response.Data, response.Message});
        }
        
        [Authorize]
        [HttpPut]
        [Route("reset-password")]
        public async Task<IActionResult> ResetPasswordAsync([FromBody] ResetPasswordDTO request)
        {
            if (request == null) return BadRequest("Dados inválidos");

            ResponseApi<User> response = await authService.ResetPasswordAsync(request);
            return response.IsSuccess ? Ok(new {response.Message}) : BadRequest(new{response.Message});
        }
        
        [HttpPut]
        [Route("request-forgot-password")]
        public async Task<IActionResult> RequestForgotPasswordAsync([FromBody] ForgotPasswordDTO request)
        {
            if (request == null) return BadRequest("Dados inválidos");

            ResponseApi<User> response = await authService.RequestForgotPasswordAsync(request);
            return response.IsSuccess ? Ok(new {response.Message}) : BadRequest(new{response.Message});
        }

        [HttpPut]
        [Route("forgot-password")]
        public async Task<IActionResult> ForgotPasswordAsync([FromBody] ResetPasswordDTO request)
        {
            if (request == null) return BadRequest("Dados inválidos");

            ResponseApi<User> response = await authService.ForgotPasswordAsync(request);
            return response.IsSuccess ? Ok(new {response.Message}) : BadRequest(new{response.Message});
        }
    }
}