using System;
using System.Collections.Generic;
using System.Text;

namespace Car_Application.DTOs
{
    // كائن نقل بيانات الزبون المستأجر
    public class CustomerDto
    {
        public int ID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;
        public DateTime DOB { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
    }
}

