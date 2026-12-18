using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Car_Infrastructure
{
    // كلاس مسؤول عن تهيئة البيانات الأولية المطلوبة عند بداية تشغيل البرنامج
    public static class DataSeeder
    {

        public static void SeedInitialData(CarRentalDbContext context)
        {
            // التأكد من عدم تكرار إضافة البيانات إذا كانت موجودة مسبقاً
            if (context.Branches.Any())
            {
                return;
            }

            // 1. إضافة فرع للشركة
            var branch = new Branch
            {
                Name = "الفرع الرئيسي",
                City = "حلب",
                Address = "الشارع العام",
                Phone = "0999111222",
                Email = "main@carrental.com"
            };
            context.Branches.Add(branch);
            context.SaveChanges();

            // 2. إضافة موظف يعمل في هذا الفرع
            var employee = new Employee
            {
                FirstName = "أحمد",
                LastName = "العلي",
                Title = "مدير تأجير",
                DOB = new DateTime(1995, 5, 10),
                Email = "ahmad@carrental.com",
                HiredDate = DateTime.Now,
                BranchId = branch.ID
            };
            context.Employees.Add(employee);

            // 3. إضافة نوع سيارة محدد
            var vehicleType = new VehicleType
            {
                TypeName = "SUV",
                SeatsCount = 5,
                DailyRate = 50.00m
            };
            var BMW = new VehicleType
            {
                TypeName = "BMW",
                SeatsCount = 4,
                DailyRate = 40.00m
            };
            context.VehicleTypes.Add(vehicleType);
            context.VehicleTypes.Add(BMW);

            context.SaveChanges();

            // 4. إضافة سيارة تتبع للفرع ولها النوع المحدد (حالتها الافتراضية Available)
            var vehicle = new Vehicle
            {
                PlateNumber = "ALE-1020",
                Model = "Lexus NX",
                ManufactureYear = 2024,
                Status = VehicleStatus.Available,
                BranchId = branch.ID,
                VehicleTypeId = vehicleType.ID
            };
            var BMWM5 = new Vehicle
            {
                PlateNumber = "MME-19658",
                Model = "BMW M5",
                ManufactureYear = 2020,
                Status = VehicleStatus.Available,
                BranchId = branch.ID,
                VehicleTypeId = BMW.ID
            };
            context.Vehicles.Add(vehicle);
            context.Vehicles.Add(BMWM5);


            // 5. إضافة زبون
            var customer = new Customer
            {
                FirstName = "محمود",
                LastName = "الأسود",
                LicenseNumber = "SY-998877",
                DOB = new DateTime(2002, 9, 1),
                Email = "mahmoud@example.com",
                Phone = "0988776655"
            };
            context.Customers.Add(customer);
            context.SaveChanges();

            // 6. إنشاء عقد تأجير لهذا الزبون والسيارة (وتحويل حالة السيارة إلى Rented)
            var rental = new Rental
            {
                StartDate = DateTime.Now.Date,
                EndDate = DateTime.Now.Date.AddDays(3),
                TotalPrice = 3 * vehicleType.DailyRate, // 150.00
                CustomerId = customer.ID,
                VehicleId = vehicle.ID
            };
            var rental2 = new Rental
            {
                StartDate = DateTime.Now.Date,
                EndDate = DateTime.Now.Date.AddDays(3),
                TotalPrice = 3 * BMW.DailyRate, // 120.00
                CustomerId = customer.ID,
                VehicleId = vehicle.ID
            };
            vehicle.Status = VehicleStatus.Rented; // تغيير حالة السيارة إلى مؤجرة
            BMWM5.Status= VehicleStatus.Rented;
            context.Rentals.Add(rental);
            context.Rentals.Add(rental2);

            context.Vehicles.Update(vehicle);
            context.Vehicles.Update(BMWM5);

            context.SaveChanges();

            // 7. إضافة عملية دفع واحدة مرتبطة بهذا العقد
            var payment = new Payment
            {
                Amount = 150.00m,
                CreatedDate = DateTime.Now,
                RentalId = rental.ID
            };
            var payment2 = new Payment
            {
                Amount = 120.00m,
                CreatedDate = DateTime.Now,
                RentalId = rental2.ID
            };
            context.Payments.Add(payment);
            context.Payments.Add(payment2);

            context.SaveChanges();
        }
    }
}
