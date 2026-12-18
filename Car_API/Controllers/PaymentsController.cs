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
    /// إدارة الدفعات المالية وحساب إجمالي عائدات الشركة
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/[controller]")]
    [Authorize]
    public class PaymentsController : ControllerBase
    {
        private readonly RentalService _service;
        private readonly IMapper _mapper;
        private readonly IRepository<Payment> _repository;

        public PaymentsController(
            RentalService service,
            IMapper mapper,
            IRepository<Payment> repository)
        {
            _service = service;
            _mapper = mapper;
            _repository = repository;
        }

        /// <summary>
        /// عرض قائمة بجميع الدفعات المالية المسجلة في النظام
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IEnumerable<PaymentDto>), StatusCodes.Status200OK)]
        public IActionResult GetAll()
        {
            var payments = _repository.GetAll();
            var paymentsDto = _mapper.Map<IEnumerable<PaymentDto>>(payments);

            return Ok(paymentsDto);
        }

        /// <summary>
        /// حساب إجمالي العائد المالي للشركة ضمن فترة زمنية محددة (تاريخ بداية وتاريخ نهاية)
        /// </summary>
        [HttpGet("revenue")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetCompanyRevenue(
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

            decimal totalRevenue = _service.CalculateCompanyRevenue(startDate, endDate);

            return Ok(new
            {
                StartDate = startDate.Date,
                EndDate = endDate.Date,
                TotalRevenue = totalRevenue
            });
        }

        /// <summary>
        /// عرض بيانات دفعة مالية محددة بواسطة المعرف الخاص بها
        /// </summary>
        [HttpGet("{id}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(PaymentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetById(int id)
        {
            var payment = _repository.GetById(id);
            if (payment == null)
            {
                return NotFound(new { Message = "الدفعة المالية المطلوبة غير موجودة." });
            }

            var paymentDto = _mapper.Map<PaymentDto>(payment);
            return Ok(paymentDto);
        }

        /// <summary>
        /// تسجيل دفعة مالية جديدة مرتبطة بعقد إيجار
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(PaymentDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Create([FromBody] CreatePaymentDto paymentDto)
        {
            if (paymentDto.Amount <= 0)
            {
                return BadRequest(new { Message = "قيمة الدفعة المالية يجب أن تكون أكبر من الصفر." });
            }

            var payment = _mapper.Map<Payment>(paymentDto);
            _repository.Add(payment);

            var createdDto = _mapper.Map<PaymentDto>(payment);
            return CreatedAtAction(nameof(GetById), new { id = payment.ID }, createdDto);
        }

        /// <summary>
        /// تعديل بيانات دفعة مالية محددة بشكل كلي
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Update(int id, [FromBody] CreatePaymentDto paymentDto)
        {

            if (paymentDto.Amount <= 0)
            {
                return BadRequest(new { Message = "قيمة الدفعة المالية يجب أن تكون أكبر من الصفر." });
            }

            var existingPayment = _repository.GetById(id);
            if (existingPayment == null)
            {
                return NotFound(new { Message = "الدفعة المالية المطلوبة غير موجودة." });
            }

            _mapper.Map(paymentDto, existingPayment);
            _repository.Update(existingPayment);

            return NoContent();
        }

        /// <summary>
        /// تعديل جزئي لبيانات دفعة مالية محددة
        /// </summary>
        [HttpPatch("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Patch(int id, [FromBody] JsonPatchDocument<Payment> patchDoc)
        {
            if (patchDoc == null)
            {
                return BadRequest(new { Message = "بيانات التعديل الجزئي غير صالحة." });
            }

            var existingPayment = _repository.GetById(id);
            if (existingPayment == null)
            {
                return NotFound(new { Message = "الدفعة المالية المطلوبة غير موجودة." });
            }

            _repository.Patch(id, patchDoc);
            return NoContent();
        }

        /// <summary>
        /// حذف دفعة مالية محددة بواسطة المعرف الخاص بها
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete(int id)
        {
            var existingPayment = _repository.GetById(id);
            if (existingPayment == null)
            {
                return NotFound(new { Message = "الدفعة المالية المطلوبة غير موجودة." });
            }

            _repository.Delete(id);
            return NoContent();
        }
    }
}