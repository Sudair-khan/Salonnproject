using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities;

public class Invoice
{
    public string InvoiceId { get; set; }
    public int EmployeeId { get; set; }
    public int PaymentMethodId { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime DateAndTime { get; set; }
}
