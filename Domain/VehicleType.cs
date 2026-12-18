using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    // كلاس يمثل فئة أو نوع السيارة والتسعيرة اليومية الخاصة بها
    public class VehicleType
    {
        public int ID { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public int SeatsCount { get; set; }
        public decimal DailyRate { get; set; }

        // علاقة واحد لمتعدد: النوع الواحد يندرج تحته عدة سيارات
        public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
    }
}
