using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class SalonModel
    {
        public int SalonId { get; set; }

        public string? SalonName { get; set; }

        public string? SalonType { get; set; }

        public string? City { get; set; }

        public string? Area { get; set; }

        public string? Location { get; set; }

        public string? PhoneNumber { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
