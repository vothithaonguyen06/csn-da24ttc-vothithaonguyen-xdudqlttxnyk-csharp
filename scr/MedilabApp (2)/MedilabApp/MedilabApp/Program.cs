using Dapper;
using Microsoft.AspNetCore.Authentication.Cookies;
using MedilabApp;

var builder = WebApplication.CreateBuilder(args);

// Các truy vấn Dapper trả về kiểu dynamic được ghi ra JSON như từ điển, nên phải đặt DictionaryKeyPolicy
// để tên trường cũng ra dạng chữ thường đầu (TenBenhNhan -> tenBenhNhan), thống nhất với các lớp DTO.
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.DictionaryKeyPolicy = System.Text.Json.JsonNamingPolicy.CamelCase);
builder.Services.AddSingleton<Db>();   // lớp mở kết nối SQL Server (xem Db.cs)

// Đăng nhập bằng cookie. Khi chưa đăng nhập / không đủ quyền, API trả mã 401 / 403 (thay vì chuyển trang).
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.Cookie.Name = "medilab_auth";
        o.Cookie.HttpOnly = true;                       // JavaScript không đọc được cookie
        o.ExpireTimeSpan = TimeSpan.FromHours(8);
        o.Events.OnRedirectToLogin = ctx => { ctx.Response.StatusCode = 401; return Task.CompletedTask; };
        o.Events.OnRedirectToAccessDenied = ctx => { ctx.Response.StatusCode = 403; return Task.CompletedTask; };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// Chỉ để học tập: tài khoản nào còn mật khẩu giả (chưa băm BCrypt) thì đặt mật khẩu mẫu 123456.
using (var cn = app.Services.GetRequiredService<Db>().Open())
{
    cn.Execute("UPDATE TAIKHOAN SET MATKHAUHASH = @h WHERE MATKHAUHASH NOT LIKE '$2%'",
               new { h = BCrypt.Net.BCrypt.HashPassword("123456") });
}

app.UseStaticFiles();            // phục vụ giao diện trong thư mục wwwroot
app.UseAuthentication();         // thứ tự quan trọng: xác thực trước, phân quyền sau
app.UseAuthorization();

app.MapGet("/", () => Results.Redirect("/login.html"));
app.MapControllers();
app.Run();