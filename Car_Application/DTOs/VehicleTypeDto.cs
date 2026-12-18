using System;
using System.Collections.Generic;
using System.Text;

namespace Car_Application.DTOs
{
    // كائن نقل بيانات فئة السيارة (SUV, Sedan, Economy...)
    public class VehicleTypeDto
    {
        public int ID { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public int SeatsCount { get; set; }
        public decimal DailyRate { get; set; }
    }
}
