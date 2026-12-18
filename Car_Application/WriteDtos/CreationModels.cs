using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Car_Application.WriteDtos
{
    // 1. إضافة أو تعديل فرع
    public class CreateBranchDto
    {
        [Required(ErrorMessage = "اسم الفرع مطلوب.")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "موقع الفرع (المحافظة/العنوان) مطلوب.")]
        [MaxLength(200)]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "رقم هاتف الفرع مطلوب.")]
        [Phone]
        public string Phone { get; set; } = string.Empty;
    }

    // 2. إضافة أو تعديل موظف
    public class CreateEmployeeDto
    {
        [Required(ErrorMessage = "الاسم الأول مطلوب.")]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "الكنية مطلوبة.")]
        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "المسمى الوظيفي مطلوب.")]
        public string Title { get; set; } = string.Empty;

        [Required]
        public DateTime DOB { get; set; }

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب.")]
        [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة.")]
        public string Email { get; set; } = string.Empty;

        [Required]
        public DateTime HiredDate { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "يجب تحديد معرف فرع صالح.")]
        public int BranchId { get; set; }
    }

    // 3. إضافة أو تعديل زبون
    public class CreateCustomerDto
    {
        [Required(ErrorMessage = "الاسم الأول للزبون مطلوب.")]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "كنية الزبون مطلوبة.")]
        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "رقم رخصة القيادة مطلوب.")]
        public string DriverLicenseNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "رقم الهاتف مطلوب.")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب.")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }

    // 4. إضافة أو تعديل فئة مركبة
    public class CreateVehicleTypeDto
    {
        [Required(ErrorMessage = "اسم الفئة (مثل SUV، سعة 7 ركاب...) مطلوب.")]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue, ErrorMessage = "التسعيرة اليومية يجب أن تكون أكبر من الصفر.")]
        public decimal DailyRate { get; set; }
    }

    // 5. إضافة أو تعديل مركبة
    public class CreateVehicleDto
    {
        [Required(ErrorMessage = "رقم اللوحة مطلوب.")]
        public string PlateNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "موديل المركبة مطلوب.")]
        public string Model { get; set; } = string.Empty;

        [Range(1990, 2100, ErrorMessage = "سنة الصنع غير منطقية.")]
        public int ManufactureYear { get; set; }

        [Required(ErrorMessage = "حالة المركبة مطلوبة (Available, Rented, Maintenance, OutOfService).")]
        public string Status { get; set; } = "Available";

        [Range(1, int.MaxValue, ErrorMessage = "يجب تحديد معرف فرع صالح.")]
        public int BranchId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "يجب تحديد معرف فئة مركبة صالح.")]
        public int VehicleTypeId { get; set; }
    }

    // 6. إضافة أو تعديل عقد إيجار
    public class CreateRentalDto
    {
        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        // اختياري: إذا أرسله المستخدم بـ 0 سيقوم RentalService بحسابه تلقائياً (عدد الأيام × السعر اليومي)
        public decimal TotalPrice { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "يجب تحديد معرف زبون صالح.")]
        public int CustomerId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "يجب تحديد معرف مركبة صالح.")]
        public int VehicleId { get; set; }
    }

    // 7. إضافة أو تعديل دفعة مالية
    public class CreatePaymentDto
    {
        [Range(0.01, double.MaxValue, ErrorMessage = "قيمة الدفعة المالية يجب أن تكون أكبر من الصفر.")]
        public decimal Amount { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "طريقة الدفع مطلوبة (Cash, CreditCard, BankTransfer...).")]
        public string PaymentMethod { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "يجب تحديد معرف عقد إيجار صالح.")]
        public int RentalId { get; set; }
    }
}
