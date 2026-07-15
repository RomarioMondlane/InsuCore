using InsuCore.Application.Interfaces;
using InsuCore.Application.Models;
using InsuCore.Infrastructure.Repositories;
using InsuCore.Shared.Models;
using InsuCore.Shared.Utils;
using Microsoft.AspNetCore.Mvc;

namespace InsuCore.WebApi.Controllers.Auth
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private LogRepository _logRepository; 

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            try
            {
                var authResponse= _authService.Authenticate(model); 
                return Ok(authResponse);

            }
            catch (Exception ex)
            {
                _logRepository.Save(ex, "AuthController");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<LoginResponse>.ErrorResponse(
                        "Ocorreu um erro interno. Por favor, tente novamente mais tarde."));
            }

        }

    }

}   
