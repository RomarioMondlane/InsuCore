using InsuCore.Application.Models;
using InsuCore.Shared.Models;
using Refit;

namespace InsuCore.Application.Interfaces
{
    public interface IAuth
    {
        
        [Post("/Auth/login")]
        Task<Refit.ApiResponse<Shared.Models.ApiResponse<LoginResponse>>> Authenticate(LoginModel loginModel);
    }
}
