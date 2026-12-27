using System.ComponentModel.DataAnnotations;

namespace MedilabApp;


// ===== Dữ liệu trả về cho giao diện =====
// Tên thuộc tính trùng với tên trường trong data.js (ASP.NET tự đổi thành chữ thường đầu: Ma -> ma, VaiTro -> vaiTro)
public class TaiKhoanDto { public int Ma { get; set; } public string User { get; set; } = ""; public string Ten { get; set; } = ""; public string VaiTro { get; set; } = ""; public string TrangThai { get; set; } = ""; }
public class TaiKhoanRow : TaiKhoanDto { public string Hash { get; set; } = ""; }   // dùng nội bộ khi đăng nhập, KHÔNG trả ra ngoài
public class NhomDto { public int Ma { get; set; } public string Ten { get; set; } = ""; }
public class LoaiXnDto { public int Ma { get; set; } public int Nhom { get; set; } public string Ten { get; set; } = ""; public decimal Gia { get; set; } }
public class ChiSoDto { public int Ma { get; set; } public int Xn { get; set; } public string Code { get; set; } = ""; public string Ten { get; set; } = ""; public string Dv { get; set; } = ""; public decimal Min { get; set; } public decimal Max { get; set; } }
public class BenhNhanDto { public int Ma { get; set; } public string Ten { get; set; } = ""; public string Ns { get; set; } = ""; public string Gt { get; set; } = ""; public string Sdt { get; set; } = ""; public string Dc { get; set; } = ""; }
public class PhieuDto { public int Ma { get; set; } public string So { get; set; } = ""; public int Bn { get; set; } public int Nv { get; set; } public string Tracuu { get; set; } = ""; public DateTime Ngay { get; set; } public string Tt { get; set; } = ""; public decimal Tong { get; set; } public string TtTT { get; set; } = ""; }
public class ChiTietDto { public int Ma { get; set; } public int Phieu { get; set; } public int Xn { get; set; } public decimal Gia { get; set; } }
public class MauDto { public int Ma { get; set; } public int Phieu { get; set; } public string So { get; set; } = ""; public string Loai { get; set; } = ""; public DateTime? Ngay { get; set; } }
public class KetQuaDto { public int ChiSo { get; set; } public int Ct { get; set; } public decimal Gt { get; set; } public int? Nhap { get; set; } public DateTime? NgayNhap { get; set; } public int? Duyet { get; set; } public DateTime? NgayDuyet { get; set; } }
public class ThanhToanDto { public int Ma { get; set; } public int Phieu { get; set; } public int Nv { get; set; } public decimal Sotien { get; set; } public string Pt { get; set; } = ""; public DateTime Ngay { get; set; } }
public class GiaRow { public int Ma { get; set; } public decimal Gia { get; set; } }

// ===== Dữ liệu giao diện gửi lên (kèm quy tắc kiểm tra ở máy chủ) =====
public class BenhNhanReq
{
    [Required(ErrorMessage = "Họ tên không được để trống.")]
    [StringLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự.")]
    public string Ten { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng chọn ngày sinh.")]
    public DateTime? Ns { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn giới tính.")]
    [RegularExpression("^(Nam|Nữ)$", ErrorMessage = "Giới tính phải là Nam hoặc Nữ.")]
    public string Gt { get; set; } = "";

    [Required(ErrorMessage = "Số điện thoại không được để trống.")]
    [RegularExpression(@"^(0|\+84)\d{9}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số, bắt đầu bằng 0.")]
    public string Sdt { get; set; } = "";

    [Required(ErrorMessage = "Địa chỉ không được để trống.")]
    [StringLength(200, ErrorMessage = "Địa chỉ tối đa 200 ký tự.")]
    public string Dc { get; set; } = "";
}
public class LoaiXnGiaReq
{
    [Range(0, double.MaxValue, ErrorMessage = "Giá xét nghiệm không được âm.")]
    public decimal Gia { get; set; }
}

public class PhieuReq
{
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn bệnh nhân.")]
    public int Bn { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn xét nghiệm.")]
    [MinLength(1, ErrorMessage = "Vui lòng chọn ít nhất một xét nghiệm.")]
    public List<int> Xn { get; set; } = new();
}

public record LoginReq(string User, string Pass);