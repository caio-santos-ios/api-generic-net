using api_generic.src.Models.Base;
using api_generic.src.Shared.Utils;

namespace api_generic.src.Interfaces.User
{
    public interface IUserRepository
    {
        Task<ResponseApi<api_generic.src.Models.User?>> CreateAsync(api_generic.src.Models.User user);
        Task<ResponseApi<List<dynamic>>> GetAllAsync(PaginationUtil<api_generic.src.Models.User> pagination);
        Task<ResponseApi<List<dynamic>>> GetSelectBarberAsync(PaginationUtil<api_generic.src.Models.User> pagination);
        Task<ResponseApi<dynamic?>> GetByIdAggregateAsync(string id);
        Task<ResponseApi<api_generic.src.Models.User?>> GetByIdAsync(string id);
        Task<ResponseApi<api_generic.src.Models.User?>> GetByUserNameAsync(string userName);
        Task<ResponseApi<api_generic.src.Models.User?>> GetByEmailAsync(string email);
        Task<ResponseApi<api_generic.src.Models.User?>> GetByPhoneAsync(string phone);
        Task<ResponseApi<api_generic.src.Models.User?>> GetByCodeAccessAsync(string codeAccess);
        Task<int> GetCountDocumentsAsync(PaginationUtil<api_generic.src.Models.User> pagination);
        Task<bool> GetAccessValitedAsync(string codeAccess);
        Task<ResponseApi<api_generic.src.Models.User?>> UpdateCodeAccessAsync(string userId, string codeAccess);
        Task<ResponseApi<api_generic.src.Models.User?>> UpdateAsync(api_generic.src.Models.User request);
        Task<ResponseApi<api_generic.src.Models.User?>> ValidatedAccessAsync(string codeAccess);
        Task<ResponseApi<api_generic.src.Models.User>> DeleteAsync(string id);
    }
}