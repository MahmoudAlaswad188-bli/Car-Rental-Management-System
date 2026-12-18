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
using System.Collections.Generic;

namespace Car_API.Controllers
{
    /// <summary>
    /// إدارة عقود تأجير المركبات للزبائن
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/[controller]")]
    [Authorize]
    public class RentalsController : ControllerBase
    {
        private readonly RentalService _service;
        private readonly IMapper _mapper;
        private readonly IRepository<Rental> _repository;

        public RentalsController(
            RentalService service,
            IMapper mapper,
            IRepository<Rental> repository)
        {
            _service = service;
            _mapper = mapper;
            _repository = repository;
        }
        /// <summary>
        /// عرض قائمة بجميع عقود الإيجار مع تفاصيل الزبون والمركبة
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IEnumerable<RentalDto>), StatusCodes.Status200OK)]
        public IActionResult GetAll()
        {
            var rentals = _repository.GetAll(r => r.Customer, r => r.Vehicle);
            var rentalsDto = _mapper.Map<IEnumerable<RentalDto>>(rentals);

            return Ok(rentalsDto);
        }

        /// <summary>
        /// عرض بيانات عقد إيجار محدد بواسطة المعرف الخاص به
        /// </summary>
        [HttpGet("{id}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(RentalDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetById(int id)
        {
            var rental = _repository.GetById(id);
            if (rental == null)
            {
                return NotFound(new { Message = "عقد الإيجار المطلوب غير موجود." });
            }

            var rentalDto = _mapper.Map<RentalDto>(rental);
            return Ok(rentalDto);
        }

        /// <summary>
        /// إنشاء عقد إيجار جديد وحساب التكلفة وتحديث حالة المركبة إلى مؤجرة
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(RentalDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Create([FromBody] CreateRentalDto rentalDto)
        {
            var rental = _mapper.Map<Rental>(rentalDto);
            var (createdRental, errorMessage) = _service.CreateRentalContract(rental);

            if (errorMessage != null)
            {
                return BadRequest(new { Message = errorMessage });
            }

            var createdDto = _mapper.Map<RentalDto>(createdRental);
            return CreatedAtAction(nameof(GetById), new { id = createdRental!.ID }, createdDto);
        }

        /// <summary>
        /// تعديل بيانات عقد إيجار محدد بشكل كلي
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Update(int id, [FromBody] CreateRentalDto rentalDto)
        {
            

            if (rentalDto.EndDate.Date < rentalDto.StartDate.Date)
            {
                return BadRequest(new { Message = "تاريخ نهاية العقد يجب أن يكون أكبر من أو يساوي تاريخ البداية." });
            }

            var existingRental = _repository.GetById(id);
            if (existingRental == null)
            {
                return NotFound(new { Message = "عقد الإيجار المطلوب غير موجود." });
            }

            _mapper.Map(rentalDto, existingRental);
            _repository.Update(existingRental);

            return NoContent();
        }

        /// <summary>
        /// تعديل جزئي لبيانات عقد إيجار محدد
        /// </summary>
        [HttpPatch("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Patch(int id, [FromBody] JsonPatchDocument<Rental> patchDoc)
        {
            if (patchDoc == null)
            {
                return BadRequest(new { Message = "بيانات التعديل الجزئي غير صالحة." });
            }

            var existingRental = _repository.GetById(id);
            if (existingRental == null)
            {
                return NotFound(new { Message = "عقد الإيجار المطلوب غير موجود." });
            }

            _repository.Patch(id, patchDoc);
            return NoContent();
        }

        /// <summary>
        /// حذف عقد إيجار محدد بواسطة المعرف الخاص به
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete(int id)
        {
            var existingRental = _repository.GetById(id);
            if (existingRental == null)
            {
                return NotFound(new { Message = "عقد الإيجار المطلوب غير موجود." });
            }

            _repository.Delete(id);
            return NoContent();
        }
    }
}