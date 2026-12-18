using Asp.Versioning;
using Car_Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Car_API.Controllers
{
  /// <summary>
 /// كونترولر إدارة المصادقة وتسجيل الدخول للحصول على رمز الحماية (JWT Token)
 /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IConfiguration configuration, ILogger<AuthController> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        /// <summary>
        /// تسجيل دخول المستخدم والتحقق من بياناته لإصدار JWT Token
        /// </summary>
        /// <param name="loginDto">بيانات تسجيل الدخول (اسم المستخدم وكلمة المرور)</param>
        /// <returns>رمز الدخول JWT Token مع تاريخ انتهاء الصلاحية</returns>
        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] LoginDto loginDto)
        {
            // 1. قراءة اسم المستخدم وكلمة المرور المعرفين مسبقاً في ملف appsettings.json
            var validUsername = _configuration["AdminCredentials:Username"];
            var validPassword = _configuration["AdminCredentials:Password"];

            // 2. التحقق من تطابق البيانات المدخلة
            if (loginDto.Username != validUsername || loginDto.Password != validPassword)
            {
                _logger.LogWarning("محاولة تسجيل دخول فاشلة لاسم المستخدم: {Username}", loginDto.Username);
                return Unauthorized(new { message = "اسم المستخدم أو كلمة المرور غير صحيحة." });
            }

            // 3. إعداد بيانات الهوية (Claims) التي ستُحفظ داخل الـ Token
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, loginDto.Username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Name, loginDto.Username),
                new Claim(ClaimTypes.Role, "Admin")
            };

            // 4. قراءة مفتاح التشفير وإعدادات الـ JWT من appsettings.json
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
            var signingCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);
            var expirationTime = DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtSettings["DurationInMinutes"]));

            // 5. بناء وتوليد الـ JWT Token
            var tokenOptions = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: expirationTime,
                signingCredentials: signingCredentials
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(tokenOptions);

            // 6. إرجاع الـ Token في الـ Response (مطلوب للقطة الشاشة في Postman)
            return Ok(new
            {
                token = tokenString,
                expiration = expirationTime,
                message = "تم تسجيل الدخول بنجاح."
            });
        }
    }
}
