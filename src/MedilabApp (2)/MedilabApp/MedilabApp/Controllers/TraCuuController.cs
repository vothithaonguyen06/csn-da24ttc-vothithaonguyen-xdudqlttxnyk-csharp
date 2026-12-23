using Dapper;
using Microsoft.AspNetCore.Mvc;

namespace MedilabApp.Controllers;

[ApiController]
[Route("api/tracuu")]
public class TraCuuController : ControllerBase
{
    private readonly Db _db;
    public TraCuuController(Db db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Tra([FromQuery] string? ma)
    {
        var code = (ma ?? "").Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(code))
            return BadRequest(new { message = "Vui lòng nhập mã tra cứu." });

        using var cn = _db.Open();
        var p = await cn.QueryFirstOrDefaultAsync<dynamic>(@"
            SELECT
                p.MAPHIEU AS Ma,
                p.MASOPHIEU AS So,
                p.MATRACUU AS Tracuu,
                p.NGAYTAO AS Ngay,
                p.TRANGTHAI AS Tt,
                b.HOTEN AS TenBenhNhan,
                b.NGAYSINH AS NgaySinh,
                b.GIOITINH AS GioiTinh
            FROM PHIEUXETNGHIEM p
            JOIN BENHNHAN b ON b.MABN = p.MABN
            WHERE UPPER(p.MATRACUU) = @code", new { code });

        if (p == null)
            return NotFound(new { message = "Không tìm thấy phiếu với mã này. Vui lòng kiểm tra lại mã tra cứu." });

        var chiSo = new List<dynamic>();
        string tt = (string)p.Tt;
        if (tt == "Đã có kết quả" || tt == "Đã trả kết quả")
        {
            chiSo = (await cn.QueryAsync<dynamic>(@"
                SELECT
                    cs.MACODE AS Code,
                    cs.TENCHISO AS Ten,
                    cs.DONVITINH AS Dv,
                    cs.GIATRIMIN AS [Min],
                    cs.GIATRIMAX AS [Max],
                    kq.GIATRI AS Gt
                FROM CHITIETPHIEU ct
                JOIN CHISOXETNGHIEM cs ON cs.MAXN = ct.MAXN
                LEFT JOIN KETQUA kq ON kq.MACT = ct.MACT AND kq.MACHISO = cs.MACHISO
                WHERE ct.MAPHIEU = @maPhieu
                ORDER BY ct.MACT, cs.MACHISO", new { maPhieu = (int)p.Ma })).ToList();
        }

        return Ok(new
        {
            p.Ma,
            p.So,
            p.Tracuu,
            p.Ngay,
            p.Tt,
            p.TenBenhNhan,
            p.NgaySinh,
            p.GioiTinh,
            chiSo
        });
    }
}