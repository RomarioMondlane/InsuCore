using AutoMapper;
using InsuCore.Application.DTOs;
using InsuCore.Domain.Entities;
using InsuCore.Infrastructure.Repositories;
using InsuCore.Infrastructure.Repositories.Employees;
using InsuCore.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace InsuCore.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IMapper _mapper;
        private LogRepository _logRepository;
        private EmployeeRoleRepository _employeeRoleRepository;

        public EmployeeController(IMapper mapper)
        {
            _mapper = mapper;
            _employeeRoleRepository = new EmployeeRoleRepository();
            _logRepository = new LogRepository();
        }



        [HttpGet("GetRoles")]
        public async Task<IActionResult> GetRoles([FromQuery] string userCode)
        {
            try
            {
                var eRole = _employeeRoleRepository.GetEmployeeRoles(userCode);
                var eRoleDTO = _mapper.Map<List<EmployeeRoleDTO>>(eRole);
                return Ok(ApiResponse<List<Role>>.SuccessResponse(eRoleDTO.ConvertAll(er => new Role
                {
                    Id = er.Role.Id,
                    Name = er.Role.Name
                })));
            }
            catch (Exception ex)
            {
                _logRepository.Save(ex, "EmployeeController");
                return Ok(ApiResponse<List<Role>>.ErrorResponse());
            }
        }

        [HttpPut("Role/Management")]
        public async Task<IActionResult> UpdateEmployeeRoles([FromBody] RoleManagement role)
        {
            try
            {
                List<EmployeeRole> employeeRoles;

                // Use a switch expression to make it clear which action is performed
                switch (role.action)
                {
                    case RoleManagementAction.Adding:
                        employeeRoles = _employeeRoleRepository.AddEmployeeRole(role.UserCode, role.roleId);
                        break;

                    case RoleManagementAction.Removing:
                        employeeRoles = _employeeRoleRepository.RemoveEmployeeRole(role.UserCode, role.roleId);
                        break;

                    default:
                        return BadRequest(ApiResponse<string>.ErrorResponse("Invalid role management action."));
                }

                // Map to DTO and then to Role response model
                var roleDTOs = _mapper.Map<List<EmployeeRoleDTO>>(employeeRoles);
                var roles = roleDTOs.Select(er => new Role
                {
                    Id = er.Role.Id,
                    Name = er.Role.Name
                }).ToList();

                return Ok(ApiResponse<List<Role>>.SuccessResponse(roles));
            }
            catch (Exception ex)
            {
                _logRepository.Save(ex, "EmployeeController");
                return Ok(ApiResponse<List<Role>>.ErrorResponse());
            }
        } 
    }

}
