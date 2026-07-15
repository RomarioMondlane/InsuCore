using AutoMapper;
using InsuCore.Application.Services.Payments;
using InsuCore.Domain.Entities.PaymentConfig; 
using InsuCore.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace InsuCore.WebApi.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class PaymentController : ControllerBase
    {
        //private LogRepository _logRepository;
        //private VehicleInsuranceRepository _vehicleInsuranceRepository;
        //private VehicleClientRepository _vehicleClientRepository;
        //private PaymentService _paymentService;
        //private PaymentRepository _paymentRepository;
        //private readonly IMapper _mapper;

        //public PaymentController(IMapper mapper)
        //{
        //    _mapper = mapper;
        //    _logRepository = new LogRepository();
        //    _vehicleInsuranceRepository = new VehicleInsuranceRepository();
        //    _vehicleClientRepository = new VehicleClientRepository();
        //    _paymentService=new PaymentService();
        //    _paymentRepository=new PaymentRepository();
        //}


        //[HttpPost]
        //public async Task<IActionResult> PostPayment(PaymentModel paymentModel)
        //{
        //    try
        //    {
        //        var payment= _paymentService.ProcessPaymentAsync(paymentModel);

        //        return Ok(ApiResponse<Payment>.SuccessResponse(payment));

        //    }
        //    catch (InvalidOperationException ex)
        //    {
        //        _paymentRepository.UpdatePaymentFailed(paymentModel.PaymentId);
        //        _logRepository.Save(ex, "PaymentController");
        //        return Ok(ApiResponse<Payment>.ErrorResponse(ex.Message));
        //    }
        //    catch (Exception ex)
        //    {
        //        _paymentRepository.UpdatePaymentFailed(paymentModel.PaymentId);
        //        _logRepository.Save(ex, "PaymentController");
        //        return Ok(ApiResponse<Payment>.ErrorResponse());
        //    }

        //}
        //[HttpGet("Vehicle")]
        //public async Task<IActionResult> GetPayment(int insuranceId)
        //{
        //    try
        //    {

        //        var externalId = $"Vehicle|{insuranceId}";
        //        var payment = _paymentRepository.GetPaymentByExternalId(externalId);

        //        return Ok(ApiResponse<Payment>.SuccessResponse(payment));

        //    }
        //    catch (InvalidOperationException ex)
        //    {
        //        _logRepository.Save(ex, "PaymentController");
        //        return Ok(ApiResponse<Payment>.ErrorResponse(ex.Message));
        //    }
        //    catch (Exception ex)
        //    {
        //        _logRepository.Save(ex, "PaymentController");
        //        return Ok(ApiResponse<Payment>.ErrorResponse());
        //    }

      //  }

    }
}
