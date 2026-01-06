using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DAL;
using Entities;
using Services.IServices;

namespace Services.Services;

public class InvoiceService : IInvoiceService
{
    private readonly InvoiceDAL _invoiceDAL;
    private readonly InvoiceServiceDAL _invoiceServiceDAL;

    public InvoiceService(
        InvoiceDAL invoiceDAL,
        InvoiceServiceDAL invoiceServiceDAL)
    {
        _invoiceDAL = invoiceDAL;
        _invoiceServiceDAL = invoiceServiceDAL;
    }

    public async Task SaveCompleteBillAsync(
        Invoice invoice,
        List<int> serviceIds)
    {
        // 1️⃣ Save invoice (parent)
        await _invoiceDAL.InsertInvoiceAsync(invoice);

        // 2️⃣ Save services (child)
        await _invoiceServiceDAL
            .InsertInvoiceServicesAsync(invoice.InvoiceId, serviceIds);
    }
}
