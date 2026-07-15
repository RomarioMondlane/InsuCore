using InsuCore.Shared.Models;
using InsuCore.Shared.Utils; 

namespace InsuCore.WebApi.Middlewares
{

    public class AuthMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;
        private readonly string _authApiUrl;
        private readonly List<string> _whiteList;

        public AuthMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            _configuration = configuration;

            // Load settings
            _authApiUrl = AppSettingsUtil.GetAppSetting("AuthApi");
            _whiteList = AppSettingsUtil.GetAppSetting("WhiteListPaths")
                                       .Split(",", StringSplitOptions.RemoveEmptyEntries)
                                       .Select(p => p.Trim())
                                       .ToList();
        }

        public async Task Invoke(HttpContext context)
        {
            // Allow whitelisted paths to skip authentication
            var requestPath = context.Request.Path.Value ?? string.Empty;

            if (_whiteList.Contains(requestPath, StringComparer.OrdinalIgnoreCase))
            {
                await _next(context);
                return;
            }

            // Get the token from Authorization header
            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

            if (string.IsNullOrEmpty(token))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("Authorization header missing.");
                return;
            }

            try
            {
                // Prepare the request to validate token
                var tokenStatusBody = new TokenStatusBody { token = token };
                var response =  HttpRequestUtil.HttpPostAction(
                    _authApiUrl,
                    JsonUtil.Serialize(tokenStatusBody),
                    "Auth/tokenStatus"
                );

                var content = await response.Content.ReadAsStringAsync();
                var parsedResponse = JsonUtil.DeserializeObject<ApiResponse<TokenStatusResponse>>(content);

                if (parsedResponse?.Success != true)
                {
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    await context.Response.WriteAsync("Erro ao validar o token.");
                    return;
                }

                var tStatus = parsedResponse.Data;
                switch (tStatus.Status)
                {
                    case 101:
                        tStatus.Message = "Falha na autenticação";
                        goto Unauthorized;
                    case 102:
                        tStatus.Message = "Sessão expirada";
                        goto Unauthorized;
                    case 103:
                        goto Unauthorized;
                    case 100:
                    default:
                        // Token valid, continue pipeline
                        break;
                }
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsync($"Erro interno: {ex.Message}");
                return;
            }

            await _next(context);
            return;

        Unauthorized:
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync(JsonUtil.Serialize("Não autorizado"));
        }
    }
    //public class AuthMiddleware
    //{
    //    private readonly RequestDelegate _next;
    //    private readonly IConfiguration _configuration;
    //    private string _authApiUrl = AppSettingsUtil.GetAppSetting("AuthApi");
    //    private List<string> _whiteList= AppSettingsUtil.GetAppSetting("WhiteListPaths").Split(",").ToList();

    //    public AuthMiddleware(RequestDelegate next, IConfiguration configuration)
    //    {
    //        _next = next;
    //        _configuration = configuration;
    //    }

    //    public async Task Invoke(HttpContext context)
    //    {
    //        var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

    //        if (string.IsNullOrEmpty(token) || !_whiteList.Contains(context.Request.Path))
    //        {
    //            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
    //            await context.Response.WriteAsync("Authorization header missing.");
    //            return;
    //        }
    //        if (!_whiteList.Contains(context.Request.Path)) { 
    //        try
    //        {
    //            var tokenStatusBody = new TokenStatusBody { token = token };
    //            var response = HttpRequestUtil.HttpPostAction(_authApiUrl, JsonUtil.Serialize(tokenStatusBody), "Auth/tokenStatus");

    //            var parsedResponse = JsonUtil.DeserializeObject<ApiResponse<TokenStatusResponse>>(response.Content.ReadAsStringAsync().Result);

    //            if (parsedResponse?.Success == true)
    //            {
    //                var tStatus = parsedResponse.Data;

    //                switch (tStatus.Status)
    //                {
    //                    case 101: // Invalid token
    //                    case 102: // Expired token
    //                        tStatus.Message = tStatus.Status == 101
    //                            ? "Falha na autenticação"
    //                            : "Sessão expirada";

    //                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
    //                        await context.Response.WriteAsync(JsonUtil.Serialize(tStatus));
    //                        return;
    //                    case 103:
    //                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
    //                        await context.Response.WriteAsync(JsonUtil.Serialize(tStatus));
    //                        return;

    //                    case 100: // Token válido
    //                    default:
    //                        // Continue pipeline
    //                        break;
    //                }
    //            }
    //            else
    //            {
    //                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
    //                await context.Response.WriteAsync("Erro ao validar o token.");
    //                return;
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
    //            await context.Response.WriteAsync($"Erro interno: {ex.Message}");
    //            return;
    //        }
    //        }

    //        await _next(context);
    //    }
    //}

}
