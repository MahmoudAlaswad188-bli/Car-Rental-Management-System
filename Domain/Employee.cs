using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Employee
    {
        public int ID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public DateTime DOB { get; set; }
        public string Email { get; set; } = string.Empty;
        public DateTime HiredDate { get; set; }

        // المفتاح الأجنبي لربط الموظف بفرع واحد فقط
        public int BranchId { get; set; }
        public Branch Branch { get; set; } = null!;

    }
}
