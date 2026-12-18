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

namespace Car_API.Controllers
{
    /// <summary>
    /// إدارة بيانات الموظفين العاملين في فروع الشركة
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/[controller]")]
    [Authorize]
    public class EmployeesController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IRepository<Employee> _repository;

        public EmployeesController( IMapper mapper,
         IRepository<Employee> repository)
        {
            _mapper = mapper;
            _repository = repository;
          
        }
        
        /// <summary>
        /// عرض بيانات موظف بواسطة المعرف الخاص به
        /// </summary>
        [HttpGet("{id}")]
        [AllowAnonymous]
        public IActionResult GetById(int id)
        {
            var employee = _repository.GetById(id);
            if (employee == null)
                return NotFound(new { message = "ان الموظف المطلوب غير موجود لدينا"});

            var emp = _mapper.Map<EmployeeDto>(employee);
            return Ok(emp);
        }
        /// <summary>
        /// عرض قائمة بجميع الموظفين مع اسم الفرع التابعين له
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetAll()
        {
            var employees = _repository.GetAll(e => e.Branch);
            var employeesDto = _mapper.Map<IEnumerable<EmployeeDto>>(employees);
            return Ok(employeesDto);
        }
        /// <summary>
        /// انشاء موظف جديد واضافته الى قاعدة البيانات
        /// </summary>
        [HttpPost]
        public IActionResult Create([FromBody] CreateEmployeeDto createDto)
        {

            var employee = _mapper.Map<Employee>(createDto);
            _repository.Add(employee);


            var createdReadDto = _mapper.Map<EmployeeDto>(employee); // نرجعه كـ EmployeeDto ليظهر الـ ID الجديد للمستخدم

            return CreatedAtAction(nameof(GetById), new { id = employee.ID }, createdReadDto);
        }
        /// <summary>
        /// تعديل موظف محدد
        /// </summary>
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] CreateEmployeeDto updateDto) // <-- استخدمنا CreateEmployeeDto
        {
            var existingEmployee = _repository.GetById(id);
            if (existingEmployee == null)
            {
                return NotFound(new { Message = "الموظف المطلوب غير موجود لدينا." });
            }

            _mapper.Map(updateDto, existingEmployee);
            _repository.Update(existingEmployee);

            return NoContent();
        }

        /// <summary>
        /// تعديل جزئي لبيانات موظف محدد
        /// </summary>
        [HttpPatch("{id}")]
        public IActionResult Patch(int id, [FromBody] JsonPatchDocument<Employee> patchDoc)
        {
            if (patchDoc == null)
                return BadRequest();

            var existingemployee = _repository.GetById(id);
            if (existingemployee == null)
                return NotFound(new { message = "ان الموظف المطلوب غير موجود لدينا" });
            _repository.Patch(id, patchDoc);
            return NoContent();
        }

        /// <summary>
        /// حذف موظف محدد بواسطة المعرف الخاص به
        /// </summary>
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existingemployee = _repository.GetById(id);
            if (existingemployee == null)
                return NotFound(new { message = "ان الموظف المطلوب غير موجود لدينا" });

            _repository.Delete(id);
            return NoContent();
        }
    }

}