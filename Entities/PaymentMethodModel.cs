using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class PaymentMethodModel
    {
        public int Pk_PaymentMethodId { get; set; }
        public string PaymentMethodName { get; set; } = string.Empty;
    }
}
