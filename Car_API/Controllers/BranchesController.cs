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

namespace Car_API.Controllers
{
    /// <summary>
    /// إدارة فروع الشركة في المحافظات (إضافة، عرض، تعديل، وحذف الفروع)
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/[controller]")]
    [Authorize] // قفل جميع التوابع (الكتابة والتعديل والحذف) لتتطلب JWT Token
    public class BranchesController : ControllerBase
    {
        private readonly IRepository<Branch> _branchRepo;
        private readonly IMapper _mapper;
        // 1. حقن المستودع العام وأداة التحويل AutoMapper
        public BranchesController(IRepository<Branch> branchRepo, IMapper mapper)
        {
            _branchRepo = branchRepo;
            _mapper = mapper;
        }

        /// <summary>
        /// عرض جميع فروع الشركة (متاح للجميع بدون Token)
        /// </summary>
        [HttpGet]
        [AllowAnonymous] // استثناء عملية القراءة من شرط الـ Token
        public IActionResult GetAll()
        {
            var branches = _branchRepo.GetAll();
            var branchesDto = _mapper.Map<IEnumerable<BranchDto>>(branches);
            return Ok(branchesDto);
        }
        /// <summary>
        /// عرض بيانات فرع محدد بواسطة المعرف ID (متاح للجميع بدون Token)
        /// </summary>
        [HttpGet("{id}")]
        [AllowAnonymous]
        public IActionResult GetById(int id)
        {
            var branch = _branchRepo.GetById(id);
            if (branch == null)
                return NotFound(new { message = "الفرع المطلوب غير موجود." });

            var branchDto = _mapper.Map<BranchDto>(branch);
            return Ok(branchDto);
        }

        /// <summary>
        /// إضافة فرع جديد في محافظة معينة (يتطلب JWT Token)
        /// </summary>
        [HttpPost]
        public IActionResult Create([FromBody] CreateBranchDto branchDto)
        {
            // تحويل الـ DTO القادم من المستخدم إلى كيان يفهمه EF Core
            var branch = _mapper.Map<Branch>(branchDto);
            _branchRepo.Add(branch);

            // إرجاع الكائن بعد أن أخذ رقم ID جديد من قاعدة البيانات
            var createdDto = _mapper.Map<BranchDto>(branch);
            return CreatedAtAction(nameof(GetById), new { id = branch.ID }, createdDto);
        }
        /// <summary>
        /// تعديل كلي لبيانات الفرع (يتطلب JWT Token)
        /// </summary>
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] CreateBranchDto branchDto)
        {
           
            var existingBranch = _branchRepo.GetById(id);
            if (existingBranch == null)
                return NotFound(new { message = "الفرع المطلوب غير موجود." });

            // نسخ التعديلات من الـ DTO إلى الكائن الأصلي وتحديثه
            _mapper.Map(branchDto, existingBranch);
            _branchRepo.Update(existingBranch);

            return NoContent();
        }

        /// <summary>
        /// تعديل جزئي لبيانات الفرع باستخدام JsonPatch (يتطلب JWT Token)
        /// </summary>
        [HttpPatch("{id}")]
        public IActionResult Patch(int id, [FromBody] JsonPatchDocument<Branch> patchDoc)
        {
            if (patchDoc == null)
                return BadRequest();

            var existingBranch = _branchRepo.GetById(id);
            if (existingBranch == null)
                return NotFound(new { message = "الفرع المطلوب غير موجود." });

            _branchRepo.Patch(id, patchDoc);
            return NoContent();
        }

        /// <summary>
        /// حذف فرع من النظام (يتطلب JWT Token)
        /// </summary>
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existingBranch = _branchRepo.GetById(id);
            if (existingBranch == null)
                return NotFound(new { message = "الفرع المطلوب غير موجود." });

            _branchRepo.Delete(id);
            return NoContent();
        }
    }
}

