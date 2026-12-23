using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace MedilabApp.Controllers;

[ApiController]
[Route("api/benhnhan")]
[Authorize]
public class BenhNhanController : ControllerBase
{
    private readonly Db _db;
    public BenhNhanController(Db db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> DanhSach([FromQuery] string? q)
    {
        using var cn = _db.Open();
        const string sql = @"
            SELECT
                MABN AS Ma,
                ISNULL(HOTEN, N'') AS Ten,
                CASE WHEN NGAYSINH IS NULL THEN '' ELSE CONVERT(varchar(10), NGAYSINH, 23) END AS Ns,
                ISNULL(GIOITINH, N'') AS Gt,
                ISNULL(SODIENTHOAI, '') AS Sdt,
                ISNULL(DIACHI, N'') AS Dc
            FROM BENHNHAN
            WHERE (@q IS NULL OR @q = ''
                OR HOTEN LIKE N'%' + @q + N'%'
                OR SODIENTHOAI LIKE '%' + @q + '%'
                OR CAST(MABN AS varchar(20)) = @q)
            ORDER BY MABN DESC;";

        var ds = await cn.QueryAsync<BenhNhanDto>(sql, new { q = q?.Trim() });
        return Ok(ds);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ChiTiet(int id)
    {
        using var cn = _db.Open();
        const string sql = @"
            SELECT
                MABN AS Ma,
                ISNULL(HOTEN, N'') AS Ten,
                CASE WHEN NGAYSINH IS NULL THEN '' ELSE CONVERT(varchar(10), NGAYSINH, 23) END AS Ns,
                ISNULL(GIOITINH, N'') AS Gt,
                ISNULL(SODIENTHOAI, '') AS Sdt,
                ISNULL(DIACHI, N'') AS Dc
            FROM BENHNHAN
            WHERE MABN = @id;";

        var bn = await cn.QueryFirstOrDefaultAsync<BenhNhanDto>(sql, new { id });
        return bn == null ? NotFound(new { message = "Không tìm thấy bệnh nhân." }) : Ok(bn);
    }

    [HttpPost]
    public async Task<IActionResult> Them(BenhNhanReq r)
    {
        var loi = KiemTraNgaySinh(r);
        if (loi != null) return loi;

        using var cn = _db.Open();
        const string sql = @"
            INSERT INTO BENHNHAN (HOTEN, NGAYSINH, GIOITINH, SODIENTHOAI, DIACHI)
            VALUES (@Ten, @Ns, @Gt, @Sdt, @Dc);
            SELECT CAST(SCOPE_IDENTITY() AS int);";

        var ma = await cn.ExecuteScalarAsync<int>(sql, new
        {
            Ten = r.Ten.Trim(),
            r.Ns,
            Gt = r.Gt.Trim(),
            Sdt = r.Sdt.Trim(),
            Dc = r.Dc.Trim()
        });

        return Ok(new { ma });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Sua(int id, BenhNhanReq r)
    {
        var loi = KiemTraNgaySinh(r);
        if (loi != null) return loi;

        using var cn = _db.Open();
        const string sql = @"
            UPDATE BENHNHAN
            SET HOTEN = @Ten, NGAYSINH = @Ns, GIOITINH = @Gt, SODIENTHOAI = @Sdt, DIACHI = @Dc
            WHERE MABN = @id;";

        var soDong = await cn.ExecuteAsync(sql, new
        {
            Ten = r.Ten.Trim(),
            r.Ns,
            Gt = r.Gt.Trim(),
            Sdt = r.Sdt.Trim(),
            Dc = r.Dc.Trim(),
            id
        });

        return soDong == 0
            ? NotFound(new { message = "Không tìm thấy bệnh nhân." })
            : Ok(new { ma = id });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Xoa(int id)
    {
        using var cn = _db.Open();
        try
        {
            var soDong = await cn.ExecuteAsync(
                "DELETE FROM BENHNHAN WHERE MABN = @id;",
                new { id });

            return soDong == 0
                ? NotFound(new { message = "Không tìm thấy bệnh nhân." })
                : Ok(new { ma = id });
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return BadRequest(new { message = "Không thể xóa vì bệnh nhân đã có phiếu xét nghiệm." });
        }
    }

    private IActionResult? KiemTraNgaySinh(BenhNhanReq r)
    {
        if (!r.Ns.HasValue)
            return BadRequest(new { message = "Vui lòng chọn ngày sinh." });

        var ns = r.Ns.Value;
        if (ns > DateTime.Today || ns.Year < 1900)
            return BadRequest(new { message = "Ngày sinh không hợp lệ." });

        return null;
    }
}