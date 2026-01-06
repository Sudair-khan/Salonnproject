using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class EmployeeModel
    {
        public int EmployeeId { get; set; }

        public int SalonId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Speciality { get; set; }
        public string PhoneNumber { get; set; }
        public string CNIC { get; set; }
        public DateTime? DateOfJoining { get; set; }

        public int ExperienceYears { get; set; }
        public string CurrentAddress { get; set; }
        public string PermanentAddress { get; set; }
        public bool IsOwner { get; set; }
        public bool ActiveStatus { get; set; }
    }

}



