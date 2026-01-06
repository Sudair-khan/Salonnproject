using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public  class SalonRateListModel
    {
        public int SalonRateId { get; set; }
        public int SalonId { get; set; } = 1;
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public string GenderType { get; set; } 
        public string AgeGroup { get; set; }    
        public decimal CustomPrice { get; set; }
        public bool IsActive { get; set; } = true;

    }
}
