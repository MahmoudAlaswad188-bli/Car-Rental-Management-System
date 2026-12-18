using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    // كلاس يمثل بيانات الزبون المستأجر
    public class Customer
    {
        public int ID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;
        public DateTime DOB { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        // علاقة واحد لمتعدد: الزبون الواحد يمكنه إبرام عدة عقود تأجير
        public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
    }
}
