using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedilabApp.Controllers;

[ApiController]
[Route("api/thongke")]
[Authorize]
public class ThongKeController : ControllerBase
{
    private readonly Db _db;
    public ThongKeController(Db db) => _db = db;

    [HttpGet("tong-quan")]
    public async Task<IActionResult> TongQuan()
    {
        using var cn = _db.Open();

        var soBenhNhan = await cn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM BENHNHAN");
        var soPhieu = await cn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM PHIEUXETNGHIEM");
        var choKetQua = await cn.ExecuteScalarAsync<int>(
            @"SELECT COUNT(*) FROM PHIEUXETNGHIEM
              WHERE TRANGTHAI IN (N'Đã tiếp nhận', N'Đã lấy mẫu', N'Đang xét nghiệm')");
        var soLuotXn = await cn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM CHITIETPHIEU");
        var doanhThu = await cn.ExecuteScalarAsync<decimal>("SELECT ISNULL(SUM(SOTIEN), 0) FROM THANHTOAN");

        var phieuGanDay = (await cn.QueryAsync<dynamic>(@"
            SELECT TOP 5
                p.MAPHIEU AS Ma,
                p.MASOPHIEU AS So,
                p.MABN AS Bn,
                b.HOTEN AS TenBenhNhan,
                p.NGAYTAO AS Ngay,
                p.TRANGTHAI AS Tt,
                p.TONGTIEN AS Tong,
                p.TRANGTHAITHANHTOAN AS TtTT
            FROM PHIEUXETNGHIEM p
            JOIN BENHNHAN b ON b.MABN = p.MABN
            ORDER BY p.NGAYTAO DESC, p.MAPHIEU DESC")).ToList();

        var theoNgay = (await cn.QueryAsync<dynamic>(@"
            SELECT
                CONVERT(varchar(10), NGAYTHANHTOAN, 23) AS Ngay,
                SUM(SOTIEN) AS Tong
            FROM THANHTOAN
            GROUP BY CONVERT(varchar(10), NGAYTHANHTOAN, 23)
            ORDER BY Ngay")).ToList();

        // Số phiếu và lượt xét nghiệm theo ngày lập phiếu (giao diện tự gộp thành tuần, tháng)
        var phieuTheoNgay = (await cn.QueryAsync<dynamic>(@"
            SELECT
                CONVERT(varchar(10), p.NGAYTAO, 23) AS Ngay,
                COUNT(DISTINCT p.MAPHIEU) AS SoPhieu,
                COUNT(ct.MACT) AS SoXn
            FROM PHIEUXETNGHIEM p
            LEFT JOIN CHITIETPHIEU ct ON ct.MAPHIEU = p.MAPHIEU
            GROUP BY CONVERT(varchar(10), p.NGAYTAO, 23)
            ORDER BY Ngay")).ToList();

        var theoNhom = (await cn.QueryAsync<dynamic>(@"
            SELECT
                ISNULL(n.TENNHOM, N'Khác') AS Nhom,
                COUNT(*) AS SoLuong
            FROM CHITIETPHIEU ct
            JOIN LOAIXETNGHIEM l ON l.MAXN = ct.MAXN
            LEFT JOIN NHOMXETNGHIEM n ON n.MANHOM = l.MANHOM
            GROUP BY ISNULL(n.TENNHOM, N'Khác')
            ORDER BY SoLuong DESC")).ToList();

        var theoTrangThai = (await cn.QueryAsync<dynamic>(@"
            SELECT
                TRANGTHAI AS TrangThai,
                COUNT(*) AS SoLuong
            FROM PHIEUXETNGHIEM
            GROUP BY TRANGTHAI")).ToList();

        var theoPhuongThuc = (await cn.QueryAsync<dynamic>(@"
            SELECT
                PHUONGTHUC AS PhuongThuc,
                ISNULL(SUM(SOTIEN), 0) AS Tong
            FROM THANHTOAN
            GROUP BY PHUONGTHUC")).ToList();

        return Ok(new
        {
            soBenhNhan,
            soPhieu,
            choKetQua,
            soLuotXn,
            doanhThu,
            phieuGanDay,
            theoNgay,
            phieuTheoNgay,
            theoNhom,
            theoTrangThai,
            theoPhuongThuc
        });
    }
}