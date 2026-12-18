using Asp.Versioning;
using AutoMapper;
using Car_Application;
using Car_Application.DTOs;
using Car_Application.WriteDtos;
using Car_Infrastructure;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace Car_API.Controllers
{
    /// <summary>
    /// إدارة أسطول المركبات في الفروع ومتابعة حالتها
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/[controller]")]
    [Authorize]
    public class VehiclesController : ControllerBase
    {
        private readonly RentalService _service;
        private readonly IMapper _mapper;
        private readonly IRepository<Vehicle> _repository;

        public VehiclesController(
            RentalService service,
            IMapper mapper,
            IRepository<Vehicle> repository)
        {
            _service = service;
            _mapper = mapper;
            _repository = repository;
        }

        /// <summary>
        /// عرض قائمة بجميع المركبات مع تفاصيل الفرع والفئة والتسعيرة اليومية
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IEnumerable<VehicleDto>), StatusCodes.Status200OK)]
        public IActionResult GetAll()
        {
            var vehicles = _repository.GetAll(v => v.Branch, v => v.VehicleType);
            var vehiclesDto = _mapper.Map<IEnumerable<VehicleDto>>(vehicles);

            return Ok(vehiclesDto);
        }

        /// <summary>
        /// عرض جميع المركبات المؤجرة ضمن فترة زمنية محددة (تاريخ بداية وتاريخ نهاية)
        /// </summary>
        [HttpGet("rented")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IEnumerable<VehicleDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetRentedVehiclesByDateRange(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            if (startDate.Date > endDate.Date)
            {
                return BadRequest(new
                {
                    Message = "تاريخ النهاية يجب أن يكون أكبر من أو يساوي تاريخ البداية."
                });
            }

            var vehicles = _service.GetRentedVehiclesByDateRange(startDate, endDate);
            var vehiclesDto = _mapper.Map<IEnumerable<VehicleDto>>(vehicles);

            return Ok(vehiclesDto);
        }

        /// <summary>
        /// عرض مركبة محددة بواسطة المعرف الخاص بها
        /// </summary>
        [HttpGet("{id}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(VehicleDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetById(int id)
        {
            var vehicle = _repository.GetById(id);
            if (vehicle == null)
            {
                return NotFound(new { Message = "المركبة المطلوبة غير موجودة." });
            }

            var vehicleDto = _mapper.Map<VehicleDto>(vehicle);
            return Ok(vehicleDto);
        }

        /// <summary>
        /// إنشاء مركبة جديدة وإضافتها إلى الفرع المحدد
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(VehicleDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Create([FromBody] CreateVehicleDto vehicleDto)
        {
            // التحقق المسبق من صحة نص حالة المركبة قبل التحويل
            bool isValidStatus = Enum.TryParse<VehicleStatus>(vehicleDto.Status, true, out _);
            if (!isValidStatus)
            {
                return BadRequest(new
                {
                    Message = "حالة المركبة غير صالحة. القيم المسموحة هي: Available, Rented, Maintenance, OutOfService."
                });
            }

            var vehicle = _mapper.Map<Vehicle>(vehicleDto);
            _repository.Add(vehicle);

            var createdDto = _mapper.Map<VehicleDto>(vehicle);
            return CreatedAtAction(nameof(GetById), new { id = vehicle.ID }, createdDto);
        }

        /// <summary>
        /// تعديل بيانات مركبة محددة بشكل كلي
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Update(int id, [FromBody] CreateVehicleDto vehicleDto)
        {
          

            bool isValidStatus = Enum.TryParse<VehicleStatus>(vehicleDto.Status, true, out _);
            if (!isValidStatus)
            {
                return BadRequest(new
                {
                    Message = "حالة المركبة غير صالحة. القيم المسموحة هي: Available, Rented, Maintenance, OutOfService."
                });
            }

            var existingVehicle = _repository.GetById(id);
            if (existingVehicle == null)
            {
                return NotFound(new { Message = "المركبة المطلوبة غير موجودة." });
            }

            _mapper.Map(vehicleDto, existingVehicle);
            _repository.Update(existingVehicle);

            return NoContent();
        }

        /// <summary>
        /// استلام المركبة من الزبون بعد انتهاء الإيجار وإعادة حالتها إلى متاحة (Available)
        /// </summary>
        [HttpPut("{id}/return")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult ReturnVehicle(int id)
        {
            bool isReturned = _service.ReturnVehicle(id);
            if (!isReturned)
            {
                return NotFound(new { Message = "المركبة المطلوبة غير موجودة." });
            }

            return Ok(new { Message = "تم استلام المركبة وتحديث حالتها إلى متاحة (Available) بنجاح." });
        }

        /// <summary>
        /// تعديل جزئي لبيانات مركبة محددة
        /// </summary>
        [HttpPatch("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Patch(int id, [FromBody] JsonPatchDocument<Vehicle> patchDoc)
        {
            if (patchDoc == null)
            {
                return BadRequest(new { Message = "بيانات التعديل الجزئي غير صالحة." });
            }

            var existingVehicle = _repository.GetById(id);
            if (existingVehicle == null)
            {
                return NotFound(new { Message = "المركبة المطلوبة غير موجودة." });
            }

            _repository.Patch(id, patchDoc);
            return NoContent();
        }

        /// <summary>
        /// حذف مركبة محددة بواسطة المعرف الخاص بها
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete(int id)
        {
            var existingVehicle = _repository.GetById(id);
            if (existingVehicle == null)
            {
                return NotFound(new { Message = "المركبة المطلوبة غير موجودة." });
            }

            _repository.Delete(id);
            return NoContent();
        }
    }
}