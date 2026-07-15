using InsuCore.Domain.Entities.Insurances;
using InsuCore.Domain.Entities.PaymentConfig;
using InsuCore.Infrastructure.Repositories;

namespace InsuCore.Application.Services.Insurances
{
    public class InsuranceService
    {

        private InsuranceRepository _insuranceRepository;
        private PaymentRepository _paymentRepository;

        public InsuranceService() 
        { 
            _insuranceRepository = new InsuranceRepository();
            _paymentRepository = new PaymentRepository();
        }

        public Insurance GetInsurance(int insuranceId) { 
            
            return _insuranceRepository.GetInsurance(insuranceId);
        }


        public Payment Save(Insurance insurance) {

           var postedInsurance= _insuranceRepository.Save(insurance);
            var payment = new Payment
            {
                ExternalId ="",
                //$"{postedInsurance.InsuranceType.ShortName}|{postedInsurance.Id}",
                AmountToPay = 0
            };
           return _paymentRepository.Save(payment);
        }
    }
}
