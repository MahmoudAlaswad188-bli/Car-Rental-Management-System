
using Asp.Versioning;
using Car_Application;
using Car_Application.Profiles;
using Car_Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text; 
namespace Car_API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            // =========================================================================
            // 1. إعداد مكتبة Serilog لكتابة الأخطاء في ملف نصي يتولد بشكل يومي
            // =========================================================================
            Log.Logger = new LoggerConfiguration()
                .WriteTo.Console()
                .WriteTo.File(
                    path: "C:/Users/AGA-STORE/Desktop/car-rental-log-.txt",
                    rollingInterval: RollingInterval.Day) // يضيف تاريخ اليوم تلقائياً لاسم الملف
                .CreateLogger();

            // جملة اختبارية للتأكد من إنشاء الملف فوراً عند تشغيل البرنامج
            Log.Information("تم تشغيل نظام تأجير السيارات بنجاح!");

            // 2. تفعيل Serilog بالطريقة الحديثة التي استخدمتها في مشروعك السابق
            builder.Services.AddSerilog();


            // =========================================================================
            // 2. تسجيل قاعدة البيانات والـ Repositories والـ Services و AutoMapper
            // =========================================================================
            builder.Services.AddDbContext<CarRentalDbContext>(options =>
      options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
   .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning)));

            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            builder.Services.AddScoped<RentalService>();

            builder.Services.AddAutoMapper(typeof(MappingProfile));

            // تفعيل الكنترولرز مع دعم مكتبة NewtonsoftJson لتشغيل الـ PATCH
            builder.Services.AddControllers().AddNewtonsoftJson();


            // =========================================================================
            // 3. إعداد دعم الإصدارات API Versioning بحيث يكون V1.0 هو الافتراضي
            // =========================================================================
            builder.Services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0); // الإصدار الافتراضي V1.0
                options.AssumeDefaultVersionWhenUnspecified = true; // اعتماد V1.0 تلقائياً إذا لم يحدده المستخدم
                options.ReportApiVersions = true; // إرسال الإصدارات المدعومة في ترويسة الرد (Response Headers)
            });



            // =========================================================================
            // 4. إعداد نظام الحماية والمصادقة باستخدام JWT Token
            // =========================================================================
            var jwtSettings = builder.Configuration.GetSection("JwtSettings");
            var secretKey = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings["Issuer"],
                    ValidAudience = jwtSettings["Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(secretKey)
                };
            });

            // =========================================================================
            // 5. تفعيل سياسة CORS للسماح لواجهة Angular المستقبلية بالاتصال مع الـ API
            // =========================================================================
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngularApp", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

    





                // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
                builder.Services.AddOpenApi();

          
        

            var app = builder.Build();



            // =========================================================================
            // 7. معالج أخطاء شامل (Global Exception Middleware) لحفظ أي Exception في Serilog
            // =========================================================================
            app.Use(async (context, next) =>
            {
                try
                {
                    await next();
                }
                catch (Exception ex)
                {
                    // تسجيل الخطأ وتفاصيله تلقائياً في ملف الـ Log اليومي عبر Serilog
                    Log.Error(ex, "حدث خطأ غير متوقع أثناء معالجة الطلب: {Path}", context.Request.Path);

                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsJsonAsync(new
                    {
                        StatusCode = 500,
                        Message = "حدث خطأ داخلي في النظام، تم تسجيل تفاصيل الخطأ في ملف الـ Log.",
                        DetailedError = ex.Message
                    });
                }
            });




            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwaggerUI(options =>
        options.SwaggerEndpoint("/openapi/v1.json", "v1")
    );
            }
            // تفعيل CORS قبل المصادقة
            app.UseHttpsRedirection();
            app.UseCors("AllowAngularApp");

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
