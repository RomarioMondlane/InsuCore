using InsuCore.Domain.Entities.PaymentConfig;
using InsuCore.Infrastructure.Instances;

namespace InsuCore.Infrastructure.Repositories
{
    public class PaymentRepository : DbContextInstance
    {


        public Payment Save(Payment payment)
        {
            payment.CreatedAt = DateTime.Now;
            InsuCoreDbContext.Add(payment);
            InsuCoreDbContext.SaveChanges();

            return payment;
        }
        public Payment GetPaymentByExternalId(string ExternalId)
        {
            var payment = InsuCoreDbContext.Payments.FirstOrDefault(x => x.ExternalId == ExternalId);
            return payment;
        }
        public Payment GetPaymentById(int Id)
        {
            var payment = InsuCoreDbContext.Payments.FirstOrDefault(x => x.Id == Id);
            return payment;
        }
        public Payment UpdatePayment(Payment payment)
        {
            payment.UpdatedAt = DateTime.Now;

            InsuCoreDbContext.Payments.Update(payment);
            InsuCoreDbContext.SaveChanges();

            return payment;
        }
        public Payment UpdatePaymentFailed(int paymentId)
        {
            var payment = InsuCoreDbContext.Payments
                .FirstOrDefault(x => x.Id == paymentId);

            if (payment == null)
            {
                throw new KeyNotFoundException($"Payment with ID {paymentId} was not found.");
            }

            if (payment.Status != PaymentStatus.Failed)
            {
                payment.Status = PaymentStatus.Failed;
                payment.UpdatedAt = DateTime.Now;

                InsuCoreDbContext.SaveChanges();
            }

            return payment;
        }
        public List<Payment> GetPaymentsByCreatedAt(DateTime createdAt)
        {
            var payments = InsuCoreDbContext.Payments
                                              .Where(x => x.CreatedAt >= createdAt.Date)
                                              .ToList();
            return payments;
        }

    }
}
