namespace Domain
{
    // كلاس يمثل السيارة المتوفرة في الشركة
    public class Vehicle
    {
        public int ID { get; set; }
        public string PlateNumber { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int ManufactureYear { get; set; }

        // الحالة الافتراضية للسيارة عند إضافتها تكون متاحة للتأجير
        public VehicleStatus Status { get; set; } = VehicleStatus.Available;

        // المفتاح الأجنبي لربط السيارة بالفرع الذي تتواجد فيه
        public int BranchId { get; set; }
        public Branch Branch { get; set; } = null!;

        // المفتاح الأجنبي لربط السيارة بنوعها المحدد
        public int VehicleTypeId { get; set; }
        public VehicleType VehicleType { get; set; } = null!;

        // علاقة واحد لمتعدد: السيارة يمكن أن يكون لها سجل من عقود التأجير بأوقات مختلفة
        public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
    }
}
