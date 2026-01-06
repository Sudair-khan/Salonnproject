using Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Services.IServices
{
    public interface IPaymentService
    {
        Task<bool> AddPaymentMethodAsync(PaymentMethodModel method);
        Task<List<PaymentMethodModel>> GetAllPaymentMethodsAsync();
    }
}
