using InsuCore.Domain.Entities.PaymentConfig;
using InsuCore.Infrastructure.Repositories;
using InsuCore.Shared.Models;

namespace InsuCore.Application.Services.Payments
{
    public partial class PaymentService
    {

        private PaymentRepository _paymentRepository;
        
        private LogRepository _logRepository;

        public PaymentService()
        {
            
            _paymentRepository = new PaymentRepository();
            _logRepository = new LogRepository();
            
        }

        public Payment ProcessPaymentAsync(PaymentModel paymentModel)
        {
            var payment = _paymentRepository.GetPaymentById(paymentModel.PaymentId);
            if (payment == null)
                throw new Exception("Payment not found");
            if (payment.Status == PaymentStatus.Paid)
            {
                throw new InvalidOperationException("Esta apólice já está paga.");
            }
            var parts = payment.ExternalId?.Split('|');
            var insuranceToPay = parts[0];
            var insuranceId = int.Parse(parts[1]);
            if (insuranceToPay != null &&
                insuranceToPay.Equals("Vehicle", StringComparison.OrdinalIgnoreCase))
            {
                if (paymentModel.PaymentChannelId == 1)
                {
                    //    var mpesaPaymentResponse =
                    //    MpesaHelper.ProcessTransaction(paymentModel.SourceAccount, payment.AmountToPay, vPackage.TransactionReference,
                    //                                vInsurance.Reference);
                    //_logRepository.Save($"PaymentRequest {JsonUtil.Serialize(paymentModel)} PaymentResponse: ${JsonUtil.Serialize(mpesaPaymentResponse)}", $"PaymentServiceResponse:Mpesa");
                    //MpesaResponseHelper.HandleMpesaResponse(mpesaPaymentResponse);
                    ////payment.Status = PaymentStatus.Failed;
                    //payment.Reference = mpesaPaymentResponse.Output_ConversationID.ToUpper();
                    //payment.AmountPaid = payment.AmountToPay;
                    //payment.SourceAccount = paymentModel.SourceAccount;
                    //payment.TransactionId = mpesaPaymentResponse.Output_TransactionID.ToUpper();
                    //payment.Status = PaymentStatus.Paid;
                    //payment.PaymentDate = DateTime.Now;



                    //_ = _vehicleInsuranceRepository.UpdateDurationRangeByPaymentDate(insuranceId, (DateTime)payment.PaymentDate);

                    //OnVehicleInsurancePaymentSucceeded(vInsurance, payment);
                }
            }
            else if (insuranceToPay != null &&
                insuranceToPay.Equals("funeral", StringComparison.OrdinalIgnoreCase))
            {

                if (paymentModel.PaymentChannelId == 1)
                {
                    //var fInsurance = _funeralInsuranceRepository.GetFuneralInsurance(insuranceId);
                    //// var vPackage = _vehicleInsurancePackageRepository.GetVehicleInsurancePackage(vInsurance.VehicleInsurancePackageId);
                    //var mpesaPaymentResponse =
                    //                            MpesaHelper.ProcessTransaction(paymentModel.SourceAccount, payment.AmountToPay, fInsurance.FuneralInsurancePackageType.TransactionReference,
                    //                            fInsurance.Reference);

                    //_logRepository.Save($"PaymentRequest {JsonUtil.Serialize(paymentModel)} PaymentResponse: ${JsonUtil.Serialize(mpesaPaymentResponse)}", $"PaymentServiceResponse:Mpesa");
                    //MpesaResponseHelper.HandleMpesaResponse(mpesaPaymentResponse);

                    //payment.Reference = mpesaPaymentResponse.Output_ConversationID.ToUpper();
                    //payment.AmountPaid = payment.AmountToPay;
                    //payment.SourceAccount = paymentModel.SourceAccount;
                    //payment.TransactionId = mpesaPaymentResponse.Output_TransactionID.ToUpper();
                    //payment.Status = PaymentStatus.Paid;
                    //payment.PaymentDate = DateTime.Now;

                    //OnFuneralInsurancePaymentSucceeded(fInsurance, payment);


                    //   _ = _vehicleInsuranceRepository.UpdateDurationRangeByPaymentDate(insuranceId, (DateTime)payment.PaymentDate);

                    //   OnVehicleInsurancePaymentSucceeded(vInsurance, payment);
                }
            }
            var updatedPayment = _paymentRepository.UpdatePayment(payment);


            return updatedPayment;
        }
    }



}
