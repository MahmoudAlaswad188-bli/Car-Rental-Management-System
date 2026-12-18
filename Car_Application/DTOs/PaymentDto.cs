using System;
using System.Collections.Generic;
using System.Text;

namespace Car_Application.DTOs
{
    // كائن نقل بيانات الدفعات المالية المسجلة على العقود
    public class PaymentDto
    {
        public int ID { get; set; }
        public decimal Amount { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int RentalId { get; set; }
    }
}
