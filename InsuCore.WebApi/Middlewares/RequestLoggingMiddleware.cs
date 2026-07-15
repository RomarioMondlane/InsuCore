using InsuCore.Application.Services;
using InsuCore.Domain.Entities;
using InsuCore.Infrastructure.Instances;
using InsuCore.Shared.Models;
using InsuCore.Shared.Utils;
using iText.StyledXmlParser.Jsoup.Safety;
using System.Net;
using System.Text;
using System.Text.Json;

namespace InsuCore.WebApi.Middlewares
{
    public class RequestLoggingMiddleware :  DbContextInstance
    {
        private readonly RequestDelegate _next;
        private readonly List<string> _whiteList;

        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
            _whiteList = AppSettingsUtil.GetAppSetting("WhiteListPaths")
                                     .Split(",", StringSplitOptions.RemoveEmptyEntries)
                                     .Select(p => p.Trim())
                                     .ToList();
        }
        public async Task InvokeAsync(HttpContext context)
        {
            // Enable buffering so the request body can be read multiple times
            context.Request.EnableBuffering();
//#if (!DEBUG)
//            var userAgent = context.Request.Headers["User-Agent"].ToString();

//            if (userAgent.Contains("postman", StringComparison.OrdinalIgnoreCase) ||
//                userAgent.Contains("insomnia", StringComparison.OrdinalIgnoreCase))
//            {
//                context.Response.StatusCode = StatusCodes.Status403Forbidden;
//                context.Response.ContentType = "application/json";

//                var response = ApiResponse<object>.ErrorResponse(
//                    message: "Não é permitido fazer requisições por meio dessa via em produção",
//                    errors: new List<string>
//                    {
//                     "Cliente não autorizado para este ambiente"
//                    },
//                    statusCode: StatusCodes.Status403Forbidden
//                );

//                var options = new JsonSerializerOptions
//                {
//                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
//                };

//                await context.Response.WriteAsync(JsonSerializer.Serialize(response, options));

//                return;
//            }
//#endif
            var requestPath = context.Request.Path.Value ?? string.Empty;
            bool isWhiteListed = _whiteList.Contains(
                requestPath,
                StringComparer.OrdinalIgnoreCase);

            string body = string.Empty;

            if (context.Request.ContentLength > 0 && context.Request.Body.CanSeek)
            {
                using (var reader = new StreamReader(
                    context.Request.Body,
                    Encoding.UTF8,
                    detectEncodingFromByteOrderMarks: false,
                    bufferSize: 1024,
                    leaveOpen: true))
                {
                    body = await reader.ReadToEndAsync();
                    context.Request.Body.Position = 0;
                }
            }

            // Log ALL requests (including whitelist)
            if (context.Request.Method != "GET")
            {
                var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();

                Employee? user = null;

                if (!string.IsNullOrEmpty(authHeader))
                {
                   // user = new AuditorAware().Audit(authHeader);
                }

                var ipAddress = context.Connection.RemoteIpAddress;
                string? clientHostName = null;

                if (ipAddress != null)
                {
                    try
                    {
                        var hostEntry = await Dns.GetHostEntryAsync(ipAddress);
                        clientHostName = hostEntry.HostName;
                    }
                    catch
                    {
                        clientHostName = ipAddress.ToString();
                    }
                }

                var log = new RequestLog
                {
                    IpAddress = ipAddress?.ToString(),
                    ComputerName = clientHostName,
                    RequestBody = body,
                    Path = context.Request.Path,
                    UserCode = user?.ExternalId,
                    RequestMethod = context.Request.Method
                };

                try
                {
                    InsuCoreDbContext.RequestLogs.Add(log);
                    await InsuCoreDbContext.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"RequestLoggingMiddleware Error: {ex.Message}");
                }
            }

            // Skip extra validations for whitelisted routes
            if (isWhiteListed)
            {
                await _next(context);
                return;
            }

            // Other middleware logic here...

            await _next(context);
        }

         
    }
}
