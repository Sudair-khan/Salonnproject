using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities;

public class InvoiceService
{
    public int Id { get; set; } 
    public string InvoiceId { get; set; }
    public int ServiceId { get; set; }
}
