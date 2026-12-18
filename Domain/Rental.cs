using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    // كلاس يمثل عقد تأجير سيارة لزبون محدد
    public class Rental
    {
        public int ID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalPrice { get; set; }

        // المفتاح الأجنبي للزبون صاحب العقد
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        // المفتاح الأجنبي للسيارة المستأجرة (سيارة واحدة فقط في العقد الواحد)
        public int VehicleId { get; set; }
        public Vehicle Vehicle { get; set; } = null!;

        // علاقة واحد لمتعدد: العقد الواحد يمكن أن يتم عليه أكثر من عملية دفع
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
