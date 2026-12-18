using Car_Infrastructure;
using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Car_Application
{
    // خدمة إدارة عقود التأجير والاستعلامات التحليلية الخاصة بالنظام
    public class RentalService
    {
        private readonly IRepository<Rental> _rentalRepo;
        private readonly IRepository<Vehicle> _vehicleRepo;
        private readonly IRepository<VehicleType> _vehicleTypeRepo;
        private readonly IRepository<Payment> _paymentRepo;
        private readonly IRepository<Customer> _customerRepo;

        public RentalService(
            IRepository<Rental> rentalRepo,
            IRepository<Vehicle> vehicleRepo,
            IRepository<VehicleType> vehicleTypeRepo,
            IRepository<Payment> paymentRepo,
            IRepository<Customer> customerRepo)
        {
            _rentalRepo = rentalRepo;
            _vehicleRepo = vehicleRepo;
            _vehicleTypeRepo = vehicleTypeRepo;
            _paymentRepo = paymentRepo;
            _customerRepo = customerRepo;
        }

        public (Rental? CreatedRental, string? ErrorMessage) CreateRentalContract(Rental rental)
        {
            if (rental == null)
            {
                return (null, "Rental data cannot be null.");
            }

            // 1. التحقق من صحة الفترة الزمنية للعقد على مستوى منطق العمل
            if (rental.EndDate.Date < rental.StartDate.Date)
            {
                return (null, "Rental end date must be greater than or equal to start date.");
            }

            // 2. التحقق من وجود الزبون
            var customer = _customerRepo.GetById(rental.CustomerId);
            if (customer == null)
            {
                return (null, $"Customer with id {rental.CustomerId} was not found.");
            }

            // 3. التحقق من وجود السيارة
            var vehicle = _vehicleRepo.GetById(rental.VehicleId);
            if (vehicle == null)
            {
                return (null, $"Vehicle with id {rental.VehicleId} was not found.");
            }

            // 4. التحقق من أن السيارة متاحة فعلياً للتأجير
            if (vehicle.Status != VehicleStatus.Available)
            {
                return (null, $"Vehicle with id {rental.VehicleId} is currently {vehicle.Status} and cannot be rented.");
            }

            // 5. التحقق من فئة السيارة لحساب التكلفة اليومية بشكل صريح
            var vehicleType = _vehicleTypeRepo.GetById(vehicle.VehicleTypeId);
            if (vehicleType == null)
            {
                return (null, $"Vehicle type with id {vehicle.VehicleTypeId} was not found.");
            }

            int rentalDays = (rental.EndDate.Date - rental.StartDate.Date).Days;
            if (rentalDays == 0)
            {
                rentalDays = 1; // تأجير نفس اليوم يُحسب كيوم عمل واحد
            }

            if (rental.TotalPrice <= 0)
            {
                decimal calculatedPrice = rentalDays * vehicleType.DailyRate;
                rental.TotalPrice = calculatedPrice;
            }

            // 6. تحديث حالة السيارة وحفظ العقد
            vehicle.Status = VehicleStatus.Rented;
            _vehicleRepo.Update(vehicle);
            _rentalRepo.Add(rental);

            return (rental, null);
        }

        public IEnumerable<Vehicle>? GetVehiclesByCustomerId(int customerId)
        {
            var customer = _customerRepo.GetById(customerId);
            if (customer == null)
            {
                return null;
            }

            var customerRentals = _rentalRepo.Find(
                r => r.CustomerId == customerId,
                r => r.Vehicle,
                r => r.Vehicle.Branch,
                r => r.Vehicle.VehicleType
            );

            // فصل خطوات استخراج السيارات في متغيرات واضحة لسهولة التتبع (Debugging)
            var rentalsWithVehicles = customerRentals.Where(r => r.Vehicle != null);
            var rentedVehicles = rentalsWithVehicles.Select(r => r.Vehicle);
            var uniqueVehicles = rentedVehicles.DistinctBy(v => v.ID).ToList();

            return uniqueVehicles;
        }

        public IEnumerable<Vehicle> GetRentedVehiclesByDateRange(DateTime startDate, DateTime endDate)
        {
            DateTime normalizedStart = startDate.Date;
            DateTime normalizedEnd = endDate.Date;

            var rentalsInPeriod = _rentalRepo.Find(
                r => r.StartDate.Date <= normalizedEnd && r.EndDate.Date >= normalizedStart,
                r => r.Vehicle,
                r => r.Vehicle.Branch,
                r => r.Vehicle.VehicleType
            );

            var rentalsWithVehicles = rentalsInPeriod.Where(r => r.Vehicle != null);
            var rentedVehicles = rentalsWithVehicles.Select(r => r.Vehicle);
            var uniqueVehicles = rentedVehicles.DistinctBy(v => v.ID).ToList();

            return uniqueVehicles;
        }

        public decimal CalculateCompanyRevenue(DateTime startDate, DateTime endDate)
        {
            DateTime normalizedStart = startDate.Date;
            DateTime normalizedEnd = endDate.Date;

            var paymentsInPeriod = _paymentRepo.Find(
                p => p.CreatedDate.Date >= normalizedStart && p.CreatedDate.Date <= normalizedEnd
            );

            decimal totalRevenue = paymentsInPeriod.Sum(p => p.Amount);
            return totalRevenue;
        }

        public bool ReturnVehicle(int vehicleId)
        {
            var vehicle = _vehicleRepo.GetById(vehicleId);
            if (vehicle == null)
            {
                return false;
            }

            vehicle.Status = VehicleStatus.Available;
            _vehicleRepo.Update(vehicle);

            return true;
        }
    }
}