using System.Security.Claims;
using Dapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedilabApp.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly Db _db;
    public AuthController(Db db) => _db = db;

    // POST /api/auth/login  { user, pass }
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginReq req)
    {
        using var cn = _db.Open();
        var tk = await cn.QueryFirstOrDefaultAsync<TaiKhoanRow>(
            @"SELECT MATK AS Ma, TENDANGNHAP AS [User], MATKHAUHASH AS Hash, HOTEN AS Ten,
                     VAITRO AS VaiTro, TRANGTHAI AS TrangThai
              FROM TAIKHOAN WHERE TENDANGNHAP = @User", new { req.User });

        // Thông báo chung cho cả "sai tên" và "sai mật khẩu" để không lộ tài khoản nào tồn tại
        if (tk == null || tk.TrangThai != "Hoạt động" || !KiemTraMatKhau(req.Pass, tk.Hash))
            return Unauthorized(new { message = "Sai tên đăng nhập hoặc mật khẩu." });

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, tk.Ma.ToString()),
            new(ClaimTypes.Name, tk.Ten),
            new(ClaimTypes.Role, tk.VaiTro)          // "Quản lý" hoặc "Nhân viên" -> dùng cho [Authorize(Roles = ...)]
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        return Ok(new { ma = tk.Ma, ten = tk.Ten, vaiTro = tk.VaiTro });
    }

    // POST /api/auth/logout
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok();
    }

    // GET /api/auth/me : thông tin người đang đăng nhập
    [Authorize]
    [HttpGet("me")]
    public IActionResult Me() => Ok(new
    {
        ma = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
        ten = User.Identity!.Name,
        vaiTro = User.FindFirstValue(ClaimTypes.Role)
    });

    // BCrypt.Verify ném lỗi nếu chuỗi hash không đúng định dạng -> coi như sai mật khẩu
    private static bool KiemTraMatKhau(string pass, string hash)
    {
        try { return BCrypt.Net.BCrypt.Verify(pass, hash); }
        catch { return false; }
    }
}
