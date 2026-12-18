using System;
using System.Collections.Generic;
using System.Text;

namespace Car_Application.DTOs
{
    // كائن استلام اسم المستخدم وكلمة المرور عند تسجيل الدخول
    public class LoginDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
