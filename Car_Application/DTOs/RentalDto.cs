using System;
using System.Collections.Generic;
using System.Text;

namespace Car_Application.DTOs
{
    // كائن نقل بيانات عقد التأجير
    public class RentalDto
    {
        public int ID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // يمكن إرساله 0 عند الإنشاء وسيقوم RentalService بحسابه تلقائياً
        public decimal TotalPrice { get; set; }

        public int CustomerId { get; set; }
        public string? CustomerFullName { get; set; } // لعرض اسم الزبون في جدول العقود

        public int VehicleId { get; set; }
        public string? VehicleModel { get; set; }     // لعرض موديل السيارة في جدول العقود
        public string? PlateNumber { get; set; }      // لعرض رقم اللوحة
    }
}
