using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;

namespace Services.IServices
{
    public class PaymentServise: IPaymentService
    {
        public async Task<bool> AddPaymentMethodAsync(PaymentMethodModel method)
        {
            return await DAL.PaymentMethodDAL.AddPaymentMethodAsync(method);
        }
        public async Task<List<PaymentMethodModel>> GetAllPaymentMethodsAsync()
        {
            return await DAL.PaymentMethodDAL.GetAllPaymentMethodsAsync();
        }
    }
}
