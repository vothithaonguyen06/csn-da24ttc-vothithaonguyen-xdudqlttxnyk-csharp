using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedilabApp.Controllers;

[ApiController]
[Route("api/phieu")]
[Authorize]
public class PhieuController : ControllerBase
{
    private readonly Db _db;
    public PhieuController(Db db) => _db = db;

    public record KetQuaItemReq(int ChiSo, int Ct, decimal Gt);
    public record LuuKetQuaReq(List<KetQuaItemReq> Items);
    public record ThanhToanReq(string Pt);
    public record TrangThaiReq(string TrangThai);

    [HttpPost]
    public async Task<IActionResult> Tao(PhieuReq r)
    {
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("MaTk");
        if (!int.TryParse(rawId, out var maNv))
            return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ." });

        var ids = r.Xn.Distinct().ToList();

        using var cn = _db.Open();
        using var tx = cn.BeginTransaction();

        var coBn = await cn.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM BENHNHAN WHERE MABN = @Bn", new { r.Bn }, tx);
        if (coBn == 0)
        {
            tx.Rollback();
            return BadRequest(new { message = "Bệnh nhân không tồn tại." });
        }

        var bangGia = (await cn.QueryAsync<GiaRow>(
            "SELECT MAXN AS Ma, GIA AS Gia FROM LOAIXETNGHIEM WHERE MAXN IN @ids AND TRANGTHAI = N'Đang áp dụng'",
            new { ids }, tx)).ToList();

        if (bangGia.Count != ids.Count)
        {
            tx.Rollback();
            return BadRequest(new { message = "Có xét nghiệm không tồn tại hoặc không còn áp dụng." });
        }

        var tong = bangGia.Sum(x => x.Gia);

        var now = DateTime.Now;
        var tienTo = $"PXN-{now:yyyyMMdd}-";
        var soLonNhat = await cn.ExecuteScalarAsync<int>(
            @"SELECT ISNULL(MAX(TRY_CAST(RIGHT(MASOPHIEU, 3) AS int)), 0)
              FROM PHIEUXETNGHIEM WITH (UPDLOCK, HOLDLOCK)
              WHERE MASOPHIEU LIKE @p", new { p = tienTo + "%" }, tx);
        var so = $"{tienTo}{(soLonNhat + 1):000}";
        var tracuu = TaoMaTraCuu();

        var ma = await cn.ExecuteScalarAsync<int>(
            @"INSERT INTO PHIEUXETNGHIEM (MATK_TIEPNHAN, MABN, MASOPHIEU, MATRACUU, NGAYTAO, TRANGTHAI, TONGTIEN, TRANGTHAITHANHTOAN)
              VALUES (@nv, @bn, @so, @tracuu, @ngay, N'Đã tiếp nhận', @tong, N'Chưa thanh toán');
              SELECT CAST(SCOPE_IDENTITY() AS int);",
            new { nv = maNv, bn = r.Bn, so, tracuu, ngay = now, tong }, tx);

        foreach (var g in bangGia)
        {
            await cn.ExecuteAsync(
                "INSERT INTO CHITIETPHIEU (MAPHIEU, MAXN, DONGIA) VALUES (@ma, @xn, @gia)",
                new { ma, xn = g.Ma, gia = g.Gia }, tx);
        }

        tx.Commit();
        return Ok(new { ma, so, tracuu, tong });
    }

    [HttpPost("{id:int}/lay-mau")]
    public async Task<IActionResult> LayMau(int id)
    {
        using var cn = _db.Open();
        using var tx = cn.BeginTransaction();

        var tt = await cn.ExecuteScalarAsync<string?>(
            "SELECT TRANGTHAI FROM PHIEUXETNGHIEM WHERE MAPHIEU = @id", new { id }, tx);
        if (tt == null)
        {
            tx.Rollback();
            return NotFound(new { message = "Không tìm thấy phiếu." });
        }
        if (tt != "Đã tiếp nhận")
        {
            tx.Rollback();
            return BadRequest(new { message = $"Phiếu đang ở trạng thái \"{tt}\", không thể ghi nhận mẫu." });
        }

        var nhom = await cn.QueryAsync<int>(
            @"SELECT DISTINCT l.MANHOM FROM CHITIETPHIEU c JOIN LOAIXETNGHIEM l ON l.MAXN = c.MAXN
              WHERE c.MAPHIEU = @id", new { id }, tx);
        var loaiMau = nhom.Select(n => n == 1 ? "Máu toàn phần (EDTA)" : "Huyết thanh").Distinct().ToList();

        var soCuoi = await cn.ExecuteScalarAsync<int>(
            "SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(MASOMAU, 3, 10) AS int)), 0) FROM MAUXETNGHIEM WITH (UPDLOCK, HOLDLOCK)",
            null, tx);
        foreach (var loai in loaiMau)
        {
            soCuoi++;
            await cn.ExecuteAsync(
                "INSERT INTO MAUXETNGHIEM (MAPHIEU, MASOMAU, LOAIMAU, NGAYLAYMAU) VALUES (@id, @so, @loai, @ngay)",
                new { id, so = $"M-{soCuoi:0000}", loai, ngay = DateTime.Now }, tx);
        }

        await cn.ExecuteAsync(
            "UPDATE PHIEUXETNGHIEM SET TRANGTHAI = N'Đã lấy mẫu' WHERE MAPHIEU = @id", new { id }, tx);
        tx.Commit();
        return Ok(new { ma = id });
    }

    private static string TaoMaTraCuu()
    {
        const string kyTu = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        var sb = new StringBuilder("TC-");
        for (int i = 0; i < 10; i++) sb.Append(kyTu[RandomNumberGenerator.GetInt32(kyTu.Length)]);
        return sb.ToString();
    }

    [HttpGet]
    public async Task<IActionResult> DanhSach()
    {
        using var cn = _db.Open();

        var rows = (await cn.QueryAsync<dynamic>(@"
            SELECT
                p.MAPHIEU AS Ma,
                p.MASOPHIEU AS So,
                p.MATRACUU AS Tracuu,
                p.MABN AS Bn,
                b.HOTEN AS TenBenhNhan,
                b.NGAYSINH AS NgaySinh,
                b.GIOITINH AS GioiTinh,
                p.NGAYTAO AS Ngay,
                p.TRANGTHAI AS Tt,
                p.TRANGTHAITHANHTOAN AS TtTT,
                p.TONGTIEN AS Tong,
                ISNULL(tt.DaThanhToan, 0) AS DaThanhToan,
                ISNULL(ct.SoLuongXN, 0) AS SoLuongXN
            FROM PHIEUXETNGHIEM p
            JOIN BENHNHAN b ON b.MABN = p.MABN
            OUTER APPLY (
                SELECT SUM(SOTIEN) AS DaThanhToan
                FROM THANHTOAN
                WHERE MAPHIEU = p.MAPHIEU
            ) tt
            OUTER APPLY (
                SELECT COUNT(*) AS SoLuongXN
                FROM CHITIETPHIEU
                WHERE MAPHIEU = p.MAPHIEU
            ) ct
            ORDER BY p.NGAYTAO DESC, p.MAPHIEU DESC")).ToList();

        return Ok(rows);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ChiTiet(int id)
    {
        using var cn = _db.Open();

        var p = await cn.QueryFirstOrDefaultAsync<dynamic>(@"
            SELECT
                p.MAPHIEU AS Ma,
                p.MASOPHIEU AS So,
                p.MATRACUU AS Tracuu,
                p.MABN AS Bn,
                b.HOTEN AS TenBenhNhan,
                b.NGAYSINH AS NgaySinh,
                b.GIOITINH AS GioiTinh,
                p.NGAYTAO AS Ngay,
                p.TRANGTHAI AS Tt,
                p.TRANGTHAITHANHTOAN AS TtTT,
                p.TONGTIEN AS Tong,
                tk.HOTEN AS TenNhanVien
            FROM PHIEUXETNGHIEM p
            JOIN BENHNHAN b ON b.MABN = p.MABN
            LEFT JOIN TAIKHOAN tk ON tk.MATK = p.MATK_TIEPNHAN
            WHERE p.MAPHIEU = @id", new { id });

        if (p == null)
            return NotFound(new { message = "Không tìm thấy phiếu." });

        var mau = (await cn.QueryAsync<dynamic>(@"
            SELECT MAMAU AS Ma, MASOMAU AS So, LOAIMAU AS Loai, NGAYLAYMAU AS NgayLayMau
            FROM MAUXETNGHIEM
            WHERE MAPHIEU = @id
            ORDER BY MAMAU", new { id })).ToList();

        var chiSo = (await cn.QueryAsync<dynamic>(@"
            SELECT
                ct.MACT AS Ct,
                cs.MACHISO AS ChiSo,
                cs.MACODE AS Code,
                cs.TENCHISO AS Ten,
                cs.DONVITINH AS Dv,
                cs.GIATRIMIN AS [Min],
                cs.GIATRIMAX AS [Max],
                kq.GIATRI AS Gt,
                kq.MATK_NHAP AS Nhap,
                kq.NGAYNHAP AS NgayNhap,
                kq.MATK_DUYET AS Duyet,
                kq.NGAYDUYET AS NgayDuyet
            FROM CHITIETPHIEU ct
            JOIN CHISOXETNGHIEM cs ON cs.MAXN = ct.MAXN
            LEFT JOIN KETQUA kq ON kq.MACT = ct.MACT AND kq.MACHISO = cs.MACHISO
            WHERE ct.MAPHIEU = @id
            ORDER BY ct.MACT, cs.MACHISO", new { id })).ToList();

        return Ok(new
        {
            p.Ma,
            p.So,
            p.Tracuu,
            p.Bn,
            p.TenBenhNhan,
            p.NgaySinh,
            p.GioiTinh,
            p.Ngay,
            p.Tt,
            p.TtTT,
            p.Tong,
            p.TenNhanVien,
            mau,
            chiSo
        });
    }

    [HttpPut("{id:int}/trang-thai")]
    public async Task<IActionResult> DoiTrangThai(int id, TrangThaiReq r)
    {
        // API này chỉ dùng cho bước "Bắt đầu xét nghiệm". Các bước khác có API riêng
        // (lấy mẫu, duyệt kết quả, trả kết quả) kèm điều kiện nghiệp vụ của chúng.
        if (r?.TrangThai?.Trim() != "Đang xét nghiệm")
            return BadRequest(new { message = "Trạng thái chuyển đến không hợp lệ." });

        using var cn = _db.Open();

        // Kiểm tra trạng thái cũ ngay trong câu UPDATE, nên hai người bấm cùng lúc
        // cũng chỉ có một người chuyển được.
        var affected = await cn.ExecuteAsync(
            @"UPDATE PHIEUXETNGHIEM SET TRANGTHAI = N'Đang xét nghiệm'
              WHERE MAPHIEU = @id AND TRANGTHAI = N'Đã lấy mẫu'",
            new { id });

        if (affected == 0)
            return BadRequest(new { message = "Chỉ phiếu đã lấy mẫu mới được bắt đầu xét nghiệm." });

        return Ok(new { ma = id, trangThai = "Đang xét nghiệm" });
    }

    [HttpPost("{id:int}/ket-qua")]
    public async Task<IActionResult> LuuKetQua(int id, LuuKetQuaReq r)
    {
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("MaTk");
        if (!int.TryParse(rawId, out var maNv))
            return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ." });

        if (r?.Items == null || r.Items.Count == 0)
            return BadRequest(new { message = "Không có giá trị kết quả nào để lưu." });

        using var cn = _db.Open();
        using var tx = cn.BeginTransaction();

        var tt = await cn.ExecuteScalarAsync<string?>(
            "SELECT TRANGTHAI FROM PHIEUXETNGHIEM WHERE MAPHIEU = @id", new { id }, tx);
        if (tt == null) { tx.Rollback(); return NotFound(new { message = "Không tìm thấy phiếu." }); }
        if (tt != "Đang xét nghiệm") { tx.Rollback(); return BadRequest(new { message = "Chỉ nhập kết quả khi phiếu đang xét nghiệm." }); }

        foreach (var item in r.Items)
        {
            if (item.Gt < 0) { tx.Rollback(); return BadRequest(new { message = "Giá trị kết quả phải là số không âm." }); }

            var hopLe = await cn.ExecuteScalarAsync<int>(@"
                SELECT COUNT(*)
                FROM CHITIETPHIEU ct
                JOIN CHISOXETNGHIEM cs ON cs.MAXN = ct.MAXN
                WHERE ct.MAPHIEU = @id AND ct.MACT = @Ct AND cs.MACHISO = @ChiSo",
                new { id, item.Ct, item.ChiSo }, tx);
            if (hopLe == 0) { tx.Rollback(); return BadRequest(new { message = "Chỉ số không thuộc phiếu này." }); }

            var co = await cn.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM KETQUA WHERE MACT = @Ct AND MACHISO = @ChiSo",
                new { item.Ct, item.ChiSo }, tx);

            if (co > 0)
            {
                await cn.ExecuteAsync(@"
                    UPDATE KETQUA
                    SET GIATRI = @Gt, MATK_NHAP = @nv, NGAYNHAP = @ngay
                    WHERE MACT = @Ct AND MACHISO = @ChiSo",
                    new { item.Gt, nv = maNv, ngay = DateTime.Now, item.Ct, item.ChiSo }, tx);
            }
            else
            {
                await cn.ExecuteAsync(@"
                    INSERT INTO KETQUA (MACT, MACHISO, GIATRI, MATK_NHAP, NGAYNHAP)
                    VALUES (@Ct, @ChiSo, @Gt, @nv, @ngay)",
                    new { item.Ct, item.ChiSo, item.Gt, nv = maNv, ngay = DateTime.Now }, tx);
            }
        }

        tx.Commit();
        return Ok(new { ma = id });
    }

    [HttpPost("{id:int}/duyet-ket-qua")]
    [Authorize(Roles = "Quản lý")]
    public async Task<IActionResult> DuyetKetQua(int id)
    {
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("MaTk");
        if (!int.TryParse(rawId, out var maQl))
            return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ." });

        using var cn = _db.Open();
        using var tx = cn.BeginTransaction();

        var tt = await cn.ExecuteScalarAsync<string?>(
            "SELECT TRANGTHAI FROM PHIEUXETNGHIEM WHERE MAPHIEU = @id", new { id }, tx);
        if (tt == null) { tx.Rollback(); return NotFound(new { message = "Không tìm thấy phiếu." }); }

        var tongChiSo = await cn.ExecuteScalarAsync<int>(@"
            SELECT COUNT(*)
            FROM CHITIETPHIEU ct
            JOIN CHISOXETNGHIEM cs ON cs.MAXN = ct.MAXN
            WHERE ct.MAPHIEU = @id", new { id }, tx);

        var daNhap = await cn.ExecuteScalarAsync<int>(@"
            SELECT COUNT(*)
            FROM CHITIETPHIEU ct
            JOIN CHISOXETNGHIEM cs ON cs.MAXN = ct.MAXN
            JOIN KETQUA kq ON kq.MACT = ct.MACT AND kq.MACHISO = cs.MACHISO
            WHERE ct.MAPHIEU = @id AND kq.GIATRI IS NOT NULL", new { id }, tx);

        if (tongChiSo == 0 || daNhap < tongChiSo)
        {
            tx.Rollback();
            return BadRequest(new { message = "Cần nhập đủ tất cả chỉ số trước khi duyệt." });
        }

        await cn.ExecuteAsync(@"
            UPDATE kq
            SET kq.MATK_DUYET = @maQl, kq.NGAYDUYET = @ngay
            FROM KETQUA kq
            JOIN CHITIETPHIEU ct ON ct.MACT = kq.MACT
            WHERE ct.MAPHIEU = @id",
            new { maQl, ngay = DateTime.Now, id }, tx);

        await cn.ExecuteAsync(
            "UPDATE PHIEUXETNGHIEM SET TRANGTHAI = N'Đã có kết quả' WHERE MAPHIEU = @id",
            new { id }, tx);

        tx.Commit();
        return Ok(new { ma = id });
    }

    [HttpPost("{id:int}/tra-ket-qua")]
    public async Task<IActionResult> TraKetQua(int id)
    {
        using var cn = _db.Open();
        var row = await cn.QueryFirstOrDefaultAsync<dynamic>(
            "SELECT TRANGTHAI AS Tt, TRANGTHAITHANHTOAN AS TtTT FROM PHIEUXETNGHIEM WHERE MAPHIEU = @id",
            new { id });

        if (row == null) return NotFound(new { message = "Không tìm thấy phiếu." });
        if ((string)row.Tt != "Đã có kết quả")
            return BadRequest(new { message = "Phiếu chưa có kết quả để trả." });
        if ((string)row.TtTT != "Đã thanh toán")
            return BadRequest(new { message = "Cần thanh toán trước khi trả kết quả." });

        await cn.ExecuteAsync(
            "UPDATE PHIEUXETNGHIEM SET TRANGTHAI = N'Đã trả kết quả' WHERE MAPHIEU = @id",
            new { id });

        return Ok(new { ma = id });
    }

    [HttpPost("{id:int}/thanh-toan")]
    public async Task<IActionResult> ThanhToan(int id, ThanhToanReq r)
    {
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("MaTk");
        if (!int.TryParse(rawId, out var maNv))
            return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ." });

        var pt = string.IsNullOrWhiteSpace(r?.Pt) ? "Tiền mặt" : r.Pt.Trim();

        using var cn = _db.Open();
        using var tx = cn.BeginTransaction();

        var p = await cn.QueryFirstOrDefaultAsync<dynamic>(
            "SELECT MAPHIEU AS Ma, TONGTIEN AS Tong FROM PHIEUXETNGHIEM WHERE MAPHIEU = @id",
            new { id }, tx);
        if (p == null) { tx.Rollback(); return NotFound(new { message = "Không tìm thấy phiếu." }); }

        decimal tong = (decimal)p.Tong;
        var daTra = await cn.ExecuteScalarAsync<decimal>(
            "SELECT ISNULL(SUM(SOTIEN), 0) FROM THANHTOAN WHERE MAPHIEU = @id",
            new { id }, tx);
        var conLai = tong - daTra;
        if (conLai <= 0)
        {
            tx.Rollback();
            return BadRequest(new { message = "Phiếu này đã thanh toán đủ." });
        }

        await cn.ExecuteAsync(@"
            INSERT INTO THANHTOAN (MAPHIEU, MATK_THUNGAN, SOTIEN, PHUONGTHUC, NGAYTHANHTOAN)
            VALUES (@id, @maNv, @conLai, @pt, @ngay)",
            new { id, maNv, conLai, pt, ngay = DateTime.Now }, tx);

        await cn.ExecuteAsync(
            "UPDATE PHIEUXETNGHIEM SET TRANGTHAITHANHTOAN = N'Đã thanh toán' WHERE MAPHIEU = @id",
            new { id }, tx);

        tx.Commit();
        return Ok(new { ma = id, soTien = conLai });
    }
}