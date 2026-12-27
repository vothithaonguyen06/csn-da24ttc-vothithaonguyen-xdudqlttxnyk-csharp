using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedilabApp.Controllers;

[ApiController]
[Route("api/danhmuc")]
[Authorize]
public class DanhMucController : ControllerBase
{
    private readonly Db _db;
    public DanhMucController(Db db) => _db = db;

    // GET /api/danhmuc/nhom
    [HttpGet("nhom")]
    public async Task<IActionResult> Nhom()
    {
        using var cn = _db.Open();
        var data = await cn.QueryAsync<NhomDto>(
            "SELECT MANHOM AS Ma, TENNHOM AS Ten FROM NHOMXETNGHIEM ORDER BY MANHOM");
        return Ok(data);
    }

    // GET /api/danhmuc/loai
    [HttpGet("loai")]
    public async Task<IActionResult> Loai([FromQuery] int? nhom)
    {
        using var cn = _db.Open();
        var data = await cn.QueryAsync<LoaiXnDto>(
            @"SELECT MAXN AS Ma, MANHOM AS Nhom, TENXN AS Ten, GIA AS Gia
              FROM LOAIXETNGHIEM
              WHERE TRANGTHAI = N'Đang áp dụng' AND (@nhom IS NULL OR MANHOM = @nhom)
              ORDER BY MAXN",
            new { nhom });
        return Ok(data);
    }

    // GET /api/danhmuc/chiso
    [HttpGet("chiso")]
    public async Task<IActionResult> ChiSo([FromQuery] int? xn)
    {
        using var cn = _db.Open();
        var data = await cn.QueryAsync<ChiSoDto>(
            @"SELECT MACHISO AS Ma, MAXN AS Xn, MACODE AS Code, TENCHISO AS Ten,
                     DONVITINH AS Dv, GIATRIMIN AS [Min], GIATRIMAX AS [Max]
              FROM CHISOXETNGHIEM
              WHERE (@xn IS NULL OR MAXN = @xn)
              ORDER BY MACHISO",
            new { xn });
        return Ok(data);
    }

    // PUT /api/danhmuc/loai/{id}/gia : cập nhật giá loại xét nghiệm
    [HttpPut("loai/{id:int}/gia")]
    public async Task<IActionResult> CapNhatGia(int id, [FromBody] LoaiXnGiaReq r)
    {
        using var cn = _db.Open();
        var soDong = await cn.ExecuteAsync(
            "UPDATE LOAIXETNGHIEM SET GIA = @Gia WHERE MAXN = @id",
            new { r.Gia, id });
        return soDong == 0 ? NotFound(new { message = "Không tìm thấy loại xét nghiệm." }) : Ok(new { ma = id });
    }
}