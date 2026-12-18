using Asp.Versioning;
using AutoMapper;
using Car_Application.DTOs;
using Car_Application.WriteDtos;
using Car_Infrastructure;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Car_API.Controllers
{
    /// <summary>
    /// إدارة فئات المركبات والتسعيرة اليومية لكل فئة
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/[controller]")]
    [Authorize]
    public class VehicleTypesController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IRepository<VehicleType> _repository;

        public VehicleTypesController(IMapper mapper, IRepository<VehicleType> repository)
        {
            _mapper = mapper;
            _repository = repository;
        }

        /// <summary>
        /// عرض قائمة بجميع فئات المركبات المتوفرة في الشركة
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IEnumerable<VehicleTypeDto>), StatusCodes.Status200OK)]
        public IActionResult GetAll()
        {
            var vehicleTypes = _repository.GetAll();
            var vehicleTypesDto = _mapper.Map<IEnumerable<VehicleTypeDto>>(vehicleTypes);

            return Ok(vehicleTypesDto);
        }

        /// <summary>
        /// عرض بيانات فئة مركبة محددة بواسطة المعرف الخاص بها
        /// </summary>
        [HttpGet("{id}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(VehicleTypeDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetById(int id)
        {
            var vehicleType = _repository.GetById(id);
            if (vehicleType == null)
            {
                return NotFound(new { Message = "فئة المركبة المطلوبة غير موجودة." });
            }

            var vehicleTypeDto = _mapper.Map<VehicleTypeDto>(vehicleType);
            return Ok(vehicleTypeDto);
        }

        /// <summary>
        /// إنشاء فئة مركبات جديدة وتحديد سعر إيجارها اليومي
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(VehicleTypeDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Create([FromBody] CreateVehicleTypeDto vehicleTypeDto)
        {
            if (vehicleTypeDto.DailyRate <= 0)
            {
                return BadRequest(new { Message = "التسعيرة اليومية يجب أن تكون أكبر من الصفر." });
            }

            var vehicleType = _mapper.Map<VehicleType>(vehicleTypeDto);
            _repository.Add(vehicleType);

            var createdDto = _mapper.Map<VehicleTypeDto>(vehicleType);
            return CreatedAtAction(nameof(GetById), new { id = vehicleType.ID }, createdDto);
        }

        /// <summary>
        /// تعديل بيانات فئة مركبة محددة بشكل كلي
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Update(int id, [FromBody] CreateVehicleTypeDto vehicleTypeDto)
        {
           

            if (vehicleTypeDto.DailyRate <= 0)
            {
                return BadRequest(new { Message = "التسعيرة اليومية يجب أن تكون أكبر من الصفر." });
            }

            var existingType = _repository.GetById(id);
            if (existingType == null)
            {
                return NotFound(new { Message = "فئة المركبة المطلوبة غير موجودة." });
            }

            _mapper.Map(vehicleTypeDto, existingType);
            _repository.Update(existingType);

            return NoContent();
        }

        /// <summary>
        /// تعديل جزئي لبيانات فئة مركبة محددة
        /// </summary>
        [HttpPatch("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Patch(int id, [FromBody] JsonPatchDocument<VehicleType> patchDoc)
        {
            if (patchDoc == null)
            {
                return BadRequest(new { Message = "بيانات التعديل الجزئي غير صالحة." });
            }

            var existingType = _repository.GetById(id);
            if (existingType == null)
            {
                return NotFound(new { Message = "فئة المركبة المطلوبة غير موجودة." });
            }

            _repository.Patch(id, patchDoc);
            return NoContent();
        }

        /// <summary>
        /// حذف فئة مركبة محددة بواسطة المعرف الخاص بها
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete(int id)
        {
            var existingType = _repository.GetById(id);
            if (existingType == null)
            {
                return NotFound(new { Message = "فئة المركبة المطلوبة غير موجودة." });
            }

            _repository.Delete(id);
            return NoContent();
        }
    }
}