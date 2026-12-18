using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Branch
    {
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // علاقة واحد لمتعدد: الفرع الواحد يعمل فيه عدة موظفين
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();

        // علاقة واحد لمتعدد: الفرع الواحد يحتوي على عدة سيارات
        public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
    }
}
