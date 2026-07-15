using InsuCore.Application.Models;
using InsuCore.Shared.Models;

namespace InsuCore.Application.Interfaces
{
    public interface IAuthService
    {
        Shared.Models.ApiResponse<LoginResponse> Authenticate(LoginModel loginModel);
    }
}
