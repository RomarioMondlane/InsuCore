using InsuCore.Application.Interfaces;
using InsuCore.Application.Models;
using InsuCore.Shared.Models;
using InsuCore.Shared.Utils;
using Refit;

namespace InsuCore.Application.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly string _authApi;

        public AuthService()
        {
            _authApi = AppSettingsUtil.GetAppSetting("AuthApi");
        }

        public Shared.Models.ApiResponse<LoginResponse> Authenticate(LoginModel loginModel)
        {
            var authApi = RestService.For<IAuth>(_authApi);

            var res = authApi.Authenticate(loginModel)
                             .GetAwaiter()
                             .GetResult();

            return res.Content;
        }
    }
}
