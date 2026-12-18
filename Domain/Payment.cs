using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    // كلاس يمثل الدفعات المالية المسجلة على عقد التأجير
    public class Payment
    {
        public int ID { get; set; }
        public decimal Amount { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // المفتاح الأجنبي لربط الدفعة المالية بعقد التأجير الخاص بها
        public int RentalId { get; set; }
        public Rental Rental { get; set; } = null!;
    }
}
