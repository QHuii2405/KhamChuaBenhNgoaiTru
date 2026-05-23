using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.EntityFrameworkCore;
using QL_KCB.Application.Services;
using QL_KCB.Application.Services.TiepTan;
using QL_KCB.Application.Services.BacSi;
using QL_KCB.Application.Services.ThuNgan;
using QL_KCB.Application.Services.PhatThuoc;
using QL_KCB.Domain.Interfaces;
using QL_KCB.Infrastructure.Data;
using QL_KCB.Infrastructure.Repositories;
using QL_KCB.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Setup EF Core
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// Setup Dependency Injection for Clean Architecture
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IBenhNhanService, BenhNhanService>();
builder.Services.AddScoped<INhanVienService, NhanVienService>();
builder.Services.AddScoped<IKhoaService, KhoaService>();
builder.Services.AddScoped<IPhongService, PhongService>();
builder.Services.AddScoped<IThuocService, ThuocService>();
builder.Services.AddScoped<IDichVuService, DichVuService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IQuanLyKhoService, QuanLyKhoService>();
builder.Services.AddScoped<IHoaDonService, HoaDonService>();
builder.Services.AddScoped<IBackupService, BackupService>();
builder.Services.AddScoped<ITiepTanService, QL_KCB.Infrastructure.Services.TiepTanService>();
builder.Services.AddScoped<IBacSiService, BacSiService>();
builder.Services.AddScoped<IThuNganService, ThuNganService>();
builder.Services.AddScoped<IPhatThuocService, PhatThuocService>();

// Setup Authentication (JWT)
var secretKey = builder.Configuration["JwtSettings:SecretKey"] ?? "a_very_long_secret_key_for_testing_purposes_only_12345!";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
            ValidateIssuer = false, // Simplify for PoC
            ValidateAudience = false,
            ClockSkew = TimeSpan.Zero
        };
    });

// Setup CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000") // Vite or CRA defaults
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseCors("AllowReactApp");
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Data Seeder for testing
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!context.BenhNhan.Any())
    {
        context.BenhNhan.Add(new QL_KCB.Domain.Entities.BenhNhan { MaBN = "BN001", HoTen = "Nguyễn Văn Test", NgaySinh = new System.DateTime(1990, 1, 1), BHYT = true });
        context.Phong.Add(new QL_KCB.Domain.Entities.Phong { TenPhong = "Phòng Khám Nội 1", TrangThai = true });
        context.Thuoc.Add(new QL_KCB.Domain.Entities.Thuoc { MaThuoc = "T001", TenThuoc = "Panadol", DonViCoBan = "Viên", GiaBan = 5000, CoBHYT = true });
        context.SaveChanges();
    }
}

app.Run();
