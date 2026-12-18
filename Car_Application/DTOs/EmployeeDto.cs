using System;
using System.Collections.Generic;
using System.Text;

namespace Car_Application.DTOs
{
    // كائن نقل بيانات الموظف مع إظهار اسم الفرع لواجهة العرض
    public class EmployeeDto
    {
        public int ID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public DateTime DOB { get; set; }
        public string Email { get; set; } = string.Empty;
        public DateTime HiredDate { get; set; }

        public int BranchId { get; set; }
        // حقل إضافي للعرض فقط في الجداول الأمامية (يملؤه AutoMapper تلقائياً عند القراءة)
        public string? BranchName { get; set; }
    }
}
