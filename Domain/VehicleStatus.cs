using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public enum VehicleStatus
    {
        Available,      // متاحة للتأجير
        Rented,         // مؤجرة حالياً
        Maintenance,    // في الصيانة
        OutOfService    // خارج الخدمة
    }
}
