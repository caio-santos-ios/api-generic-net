using api_generic.src.Models.Base;
using api_generic.src.Shared.DTOs;
using api_generic.src.Shared.DTOs.User;

namespace api_generic.src.Interfaces.User
{
    public interface IUserService
    {
        Task<PaginationApi<List<dynamic>>> GetAllAsync(GetAllDTO request, string userId);
        Task<ResponseApi<dynamic?>> GetByIdAggregateAsync(string id);
        Task<ResponseApi<List<dynamic>>> GetSelectBarberAsync(GetAllDTO request);
        Task<ResponseApi<api_generic.src.Models.User?>> CreateAsync(CreateUserDTO user);
        Task<ResponseApi<api_generic.src.Models.User?>> UpdateAsync(UpdateUserDTO user);
        Task<ResponseApi<api_generic.src.Models.User?>> SavePhotoProfileAsync(SaveUserPhotoDTO user);
        Task<ResponseApi<api_generic.src.Models.User?>> ResendCodeAccessAsync(UpdateUserDTO user);
        Task<ResponseApi<api_generic.src.Models.User?>> RemovePhotoProfileAsync(string id);
        Task<ResponseApi<api_generic.src.Models.User?>> ValidatedAccessAsync(string codeAccess);
        Task<ResponseApi<api_generic.src.Models.User>> DeleteAsync(string id);
    }
}