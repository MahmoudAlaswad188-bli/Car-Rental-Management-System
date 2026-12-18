using System;
using System.Collections.Generic;
using System.Text;

namespace Car_Application.DTOs
{
    // كائن نقل بيانات الفرع (مثل فرع حلب، دمشق، حمص...)
    public class BranchDto
    {

        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty; // المحافظة / المدينة
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
