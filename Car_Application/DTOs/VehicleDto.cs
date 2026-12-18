using System;
using System.Collections.Generic;
using System.Text;

namespace Car_Application.DTOs
{
    public class VehicleDto
    {
        public int ID { get; set; }
        public string PlateNumber { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int ManufactureYear { get; set; }

        // نستقبل ونعرض حالة السيارة كنص واضح (Available, Rented, Maintenance, OutOfService)
        public string Status { get; set; } = "Available";

        public int BranchId { get; set; }
        public string? BranchName { get; set; } // للعرض في Angular

        public int VehicleTypeId { get; set; }
        public string? TypeName { get; set; }   // للعرض في Angular
        public decimal? DailyRate { get; set; } // لعرض السعر اليومي للسيارة مباشرة
    }
}
