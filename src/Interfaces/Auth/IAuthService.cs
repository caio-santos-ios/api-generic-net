using api_generic.src.Models.Base;
using api_generic.src.Responses.Auth;
using api_generic.src.Shared.DTOs.Auth;

namespace api_generic.src.Interfaces.Auth
{
    public interface IAuthService
    {
        Task<ResponseApi<AuthResponse>> LoginAsync(LoginDTO request);
        Task<ResponseApi<AuthResponse>> RefreshTokenAsync(string token);
        Task<ResponseApi<api_generic.src.Models.User>> ResetPasswordAsync(ResetPasswordDTO request);
        Task<ResponseApi<api_generic.src.Models.User>> RequestForgotPasswordAsync(ForgotPasswordDTO request);
        Task<ResponseApi<api_generic.src.Models.User>> ForgotPasswordAsync(ResetPasswordDTO request);
    }
}