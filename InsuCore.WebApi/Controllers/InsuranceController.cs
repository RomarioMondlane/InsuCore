using AutoMapper;
using InsuCore.Application.DTOs;
using InsuCore.Application.Services;
using InsuCore.Application.Services.Clients;
using InsuCore.Application.Services.Insurances;
using InsuCore.Domain.Entities.Clients;
using InsuCore.Domain.Entities.Insurances;
using InsuCore.Infrastructure.Repositories;
using InsuCore.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace InsuCore.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class InsuranceController : ControllerBase
    {

        private readonly IMapper _mapper;
        private LogRepository _logRepository;
        private InsuranceService _insuranceService;



        public InsuranceController(IMapper mapper)
        {
            _mapper = mapper;
            _logRepository = new LogRepository();
            _insuranceService=new InsuranceService();
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetInsurance(int id)
        {
            try
            {
                var insurance= _insuranceService.GetInsurance(id);
                var insuranceDto= _mapper.Map<InsuranceDto>(insurance);
               
                return Ok(ApiResponse<InsuranceDto>.SuccessResponse(insuranceDto));
            }
            catch (Exception ex)
            {
                _logRepository.Save(ex, "InsuranceController");

                return Ok(ApiResponse<InsuranceDto>.ErrorResponse());
            }
        }

        [HttpPost]
        public async Task<IActionResult> Save(InsuranceDto insuranceDto)
        { 
        
                try
                {
                    var authHeader = Request.Headers["Authorization"].FirstOrDefault();
                    var user = new AuditorAware().Audit(authHeader);
                    var insurance = _mapper.Map<Insurance>(insuranceDto);
                    insurance.CreatedById = user.Id;
                    insurance.CreatedBy = null;
                var createdInsurance = _insuranceService.Save(insurance);

                var paymentDto = _mapper.Map<PaymentDto>(createdInsurance);

                    return Ok(ApiResponse<PaymentDto>.SuccessResponse(paymentDto));
                }
                catch (Exception ex)
                {
                    _logRepository.Save(ex, "InsuranceController");
                    return Ok(ApiResponse<PaymentDto>.ErrorResponse(message: "Falha ao criar o seguro"));
                }
            }
        }
}
