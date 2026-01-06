using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public  class SubCategoryModel
    {

        public int SubCategoryId { get; set; }
        public int CategoryId { get; set; }
        public string? ServiceName { get; set; }
    }
}
