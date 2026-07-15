using InsuCore.Domain.Entities;
using InsuCore.Infrastructure.Repositories;
using InsuCore.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace InsuCore.WebApi.Controllers
{
    [Route("[controller]")]
    public class RoleController : ControllerBase
    {
        private LogRepository _logRepository;
        private RoleRepository _roleRepository;
        public RoleController()
        {
            _logRepository = new LogRepository();
            _roleRepository = new RoleRepository();
        }

        [HttpGet]
        public async Task<IActionResult> GetRoles()
        {
            try
            {
                var roles = _roleRepository.GetRoles();
                return Ok(ApiResponse<List<Role>>.SuccessResponse(roles));
            }
            catch (Exception ex)
            {
                _logRepository.Save(ex, "RoleController");
                return Ok(ApiResponse<List<Role>>.ErrorResponse());
            }
        }
    }
}
