using AutoMapper;
using Car_Application.DTOs;
using Car_Application.WriteDtos;
using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Car_Application.Profiles
{
    // كلاس إعدادات AutoMapper للتحويل التلقائي بين كيانات النظام (Entities) وكائنات نقل البيانات (DTOs)
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // التحويل من كلاسات الإضافة/التعديل (Write DTOs) إلى الكيانات (Entities)
            CreateMap<CreateBranchDto, Branch>();
            CreateMap<CreateEmployeeDto, Employee>();
            CreateMap<CreateCustomerDto, Customer>();
            CreateMap<CreateVehicleTypeDto, VehicleType>();

            CreateMap<CreateVehicleDto, Vehicle>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => Enum.Parse<VehicleStatus>(src.Status, true)));

            CreateMap<CreateRentalDto, Rental>();
            CreateMap<CreatePaymentDto, Payment>();
            // 1. تحويل الفرع، نوع السيارة، الزبون، والدفعة المالية بالاتجاهين
            CreateMap<Branch, BranchDto>().ReverseMap();
            CreateMap<VehicleType, VehicleTypeDto>().ReverseMap();
            CreateMap<Customer, CustomerDto>().ReverseMap();
            CreateMap<Payment, PaymentDto>().ReverseMap();

            // 2. تحويل الموظف مع جلب اسم الفرع تلقائياً عند القراءة
            CreateMap<Employee, EmployeeDto>()
                .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch != null ? src.Branch.Name : null))
                .ReverseMap()
                .ForMember(dest => dest.Branch, opt => opt.Ignore());

            // 3. تحويل السيارة مع جلب اسم الفرع ونوع السيارة والسعر اليومي وتحويل الحالة (Enum <-> String)
            CreateMap<Vehicle, VehicleDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch != null ? src.Branch.Name : null))
                .ForMember(dest => dest.TypeName, opt => opt.MapFrom(src => src.VehicleType != null ? src.VehicleType.TypeName : null))
                .ForMember(dest => dest.DailyRate, opt => opt.MapFrom(src => src.VehicleType != null ? src.VehicleType.DailyRate : (decimal?)null))
                .ReverseMap()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => Enum.Parse<VehicleStatus>(src.Status, true)))
                .ForMember(dest => dest.Branch, opt => opt.Ignore())
                .ForMember(dest => dest.VehicleType, opt => opt.Ignore());

            // 4. تحويل عقد التأجير مع دمج الاسم الكامل للزبون وموديل السيارة عند العرض
            CreateMap<Rental, RentalDto>()
                .ForMember(dest => dest.CustomerFullName, opt => opt.MapFrom(src => src.Customer != null ? $"{src.Customer.FirstName} {src.Customer.LastName}" : null))
                .ForMember(dest => dest.VehicleModel, opt => opt.MapFrom(src => src.Vehicle != null ? src.Vehicle.Model : null))
                .ForMember(dest => dest.PlateNumber, opt => opt.MapFrom(src => src.Vehicle != null ? src.Vehicle.PlateNumber : null))
                .ReverseMap()
                .ForMember(dest => dest.Customer, opt => opt.Ignore())
                .ForMember(dest => dest.Vehicle, opt => opt.Ignore());
        }
    }
}
