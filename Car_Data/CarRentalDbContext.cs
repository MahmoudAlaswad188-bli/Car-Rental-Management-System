using Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Car_Infrastructure
{
    public class CarRentalDbContext : DbContext
    {

        public CarRentalDbContext(DbContextOptions<CarRentalDbContext> options)
            : base(options)
        {
        }

        // تعريف جداول النظام السبعة
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<VehicleType> VehicleTypes { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Rental> Rentals { get; set; }
        public DbSet<Payment> Payments { get; set; }

        // ضبط العلاقات وخصائص الحقول باستخدام Fluent API
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);



            modelBuilder.Entity<Branch>().HasData(new Branch
            {
                ID = 1,
                Name = "الفرع الرئيسي",
                City = "حلب",
                Address = "الشارع العام",
                Phone = "0999111222",
                Email = "main@carrental.com"
            });

            modelBuilder.Entity<Employee>().HasData(new Employee
            {
                ID = 1,
                FirstName = "أحمد",
                LastName = "العلي",
                Title = "مدير تأجير",
                DOB = new DateTime(1995, 5, 10),
                Email = "ahmad@carrental.com",
                HiredDate = new DateTime(2025, 1, 1),
                BranchId = 1
            });

            modelBuilder.Entity<VehicleType>().HasData( // 3. إضافة نوع سيارة محدد
           new VehicleType
            {
                ID=1,
                TypeName = "SUV",
                SeatsCount = 5,
                DailyRate = 50.00m
            },
            new VehicleType
            {
                ID=2,
                TypeName = "BMW",
                SeatsCount = 4,
                DailyRate = 40.00m
            }
            );

            modelBuilder.Entity<Vehicle>().HasData(
                new Vehicle
            {
                    ID=1,
                PlateNumber = "ALE-1020",
                Model = "Lexus NX",
                ManufactureYear = 2024,
                Status = VehicleStatus.Rented,
                BranchId = 1,
                VehicleTypeId = 1
            },
           new Vehicle
            {
                ID = 2,
                PlateNumber = "MME-19658",
                Model = "BMW M5",
                ManufactureYear = 2020,
                Status = VehicleStatus.Available,
                BranchId = 1,
                VehicleTypeId = 2
            });

            modelBuilder.Entity<Customer>().HasData(new Customer
            {
                ID = 1,
                FirstName = "محمود",
                LastName = "الأسود",
                LicenseNumber = "SY-998877",
                DOB = new DateTime(2002, 9, 1),
                Email = "mahmoud@example.com",
                Phone = "0988776655"
            });

            modelBuilder.Entity<Rental>().HasData(new Rental
            {
                ID=1,
                StartDate = new DateTime(2026, 10, 28),
                EndDate = new DateTime(2026, 10, 31),
                TotalPrice = 150, // 150.00
                CustomerId = 1,
                VehicleId = 1
            },
             new Rental
            {
                ID=2,
                StartDate = new DateTime(2026, 10, 28),
                EndDate = new DateTime(2026, 11, 2),
                TotalPrice = 200, // 120.00
                CustomerId = 1,
                VehicleId = 2
            });

            modelBuilder.Entity<Payment>().HasData(new Payment
            {
                ID=1,
                Amount = 150.00m,
                CreatedDate = new DateTime(2026, 10, 28),
                RentalId = 1
            },
             new Payment
            {
                 ID=2,
                Amount = 200.00m,
                CreatedDate = new DateTime(2026, 10, 28),
                RentalId = 2
            });




            // تخزين حالة السيارة كقيمة نصية في قاعدة البيانات
            modelBuilder.Entity<Vehicle>()
                .Property(v => v.Status)
                .HasConversion<string>();

            // تحديد دقة الحقول المالية (Decimal Precision) وفق معايير SQL Server
            modelBuilder.Entity<VehicleType>()
                .Property(vt => vt.DailyRate)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Rental>()
                .Property(r => r.TotalPrice)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Payment>()
                .Property(p => p.Amount)
                .HasColumnType("decimal(18,2)");

            // 1. علاقة الفرع بالموظفين
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Branch)
                .WithMany(b => b.Employees)
                .HasForeignKey(e => e.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            // 2. علاقة الفرع بالسيارات
            modelBuilder.Entity<Vehicle>()
                .HasOne(v => v.Branch)
                .WithMany(b => b.Vehicles)
                .HasForeignKey(v => v.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            // 3. علاقة نوع السيارة بالسيارات
            modelBuilder.Entity<Vehicle>()
                .HasOne(v => v.VehicleType)
                .WithMany(vt => vt.Vehicles)
                .HasForeignKey(v => v.VehicleTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // 4. علاقة الزبون بعقود التأجير
            modelBuilder.Entity<Rental>()
                .HasOne(r => r.Customer)
                .WithMany(c => c.Rentals)
                .HasForeignKey(r => r.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // 5. علاقة السيارة بعقود التأجير
            modelBuilder.Entity<Rental>()
                .HasOne(r => r.Vehicle)
                .WithMany(v => v.Rentals)
                .HasForeignKey(r => r.VehicleId)
                .OnDelete(DeleteBehavior.Restrict);

            // 6. علاقة عقد التأجير بالدفعات المالية
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Rental)
                .WithMany(r => r.Payments)
                .HasForeignKey(p => p.RentalId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
