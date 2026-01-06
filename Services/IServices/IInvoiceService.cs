using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Entities;

namespace Services.IServices;

public interface IInvoiceService
{
    Task SaveCompleteBillAsync(Invoice invoice, List<int> serviceIds);
}
