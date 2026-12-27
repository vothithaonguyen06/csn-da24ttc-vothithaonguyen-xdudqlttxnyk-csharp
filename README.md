# Xây dựng ứng dụng quản lý Trung tâm xét nghiệm y khoa

Đồ án cơ sở ngành: ứng dụng Web mô phỏng quy trình **tiếp nhận bệnh nhân → lập phiếu → lấy mẫu → xét nghiệm → duyệt kết quả → thanh toán → trả kết quả**.

> Toàn bộ dữ liệu là dữ liệu mô phỏng. Hệ thống không kết nối thiết bị xét nghiệm và không chẩn đoán y khoa.

| Thông tin | Nội dung |
|---|---|
| Sinh viên | Võ Thị Thảo Nguyên – MSSV 110124247 – Lớp DA24TTC |
| Giảng viên hướng dẫn | ThS. Lê Phong Dũ |
| Email | vtthaonguyen06@gmail.com |
| Điện thoại | 0397510938 |

## 1. Chức năng

- Đăng nhập, phân quyền Quản lý / Nhân viên.
- Quản lý bệnh nhân (xem, tìm, thêm, sửa).
- Xem danh mục loại xét nghiệm, chỉ số, đơn vị, khoảng tham chiếu và giá.
- Lập phiếu xét nghiệm, ghi nhận mẫu, theo dõi trạng thái.
- Nhập và duyệt kết quả; tự đánh giá Thấp / Bình thường / Cao.
- Thanh toán, trả và in phiếu kết quả.
- Thống kê theo ngày, tuần, tháng (Quản lý).
- Bệnh nhân tra cứu kết quả bằng mã tra cứu, không cần tài khoản.

## 2. Công nghệ

C#, ASP.NET Core (.NET 8), Dapper, BCrypt.Net-Next, Microsoft SQL Server, HTML, CSS, JavaScript.

## 3. Cấu trúc thư mục

```
.
├── README.md
├── setup/             script tạo CSDL, ràng buộc, dữ liệu mẫu, kiểm tra
├── scr/
│   ├── MedilabApp/    mã nguồn C#, HTML, CSS, JavaScript
│   └── design/        sơ đồ, CDM, PDM, bản thiết kế Figma
├── progress-report/   báo cáo tiến độ hàng tuần
└── thesis/
    ├── doc/           quyển đồ án bản Word
    ├── pdf/           quyển đồ án bản PDF
    └── abs/           slide, poster, ảnh giao diện
```

## 4. Cài đặt và chạy

Yêu cầu: .NET SDK 8, SQL Server Express, SSMS.

1. Trong SSMS, tạo CSDL `QLTTXNYK`.
2. Trên CSDL này, chạy lần lượt trong `setup/`: `QLTTXNYK.sql`, `01_RangBuoc.sql`, `02_DuLieuMau.sql`.
3. Sửa tên máy chủ SQL trong `scr/MedilabApp/MedilabApp/appsettings.json` (mặc định `localhost\SQLEXPRESS01`).
4. Chạy chương trình rồi mở địa chỉ hiện trên cửa sổ lệnh:

```bash
cd scr/MedilabApp/MedilabApp
dotnet run
```

Tài khoản mẫu: `admin` (Quản lý), `nhanvien1`, `nhanvien2` (Nhân viên); mật khẩu `123456` (chỉ dùng cho học tập).

## 5. Hình ảnh

![Đăng nhập](thesis/abs/images/01-dang-nhap.png)

![Trang chủ](thesis/abs/images/02-trang-chu.png)

![Quản lý kết quả](thesis/abs/images/06-ket-qua.png)

Xem thêm ảnh giao diện trong `thesis/abs/images/` và sơ đồ thiết kế trong `scr/design/`.

## 6. Tiến độ

| Tuần | Thời gian (2026) | Nội dung | Trạng thái |
|---|---|---|---|
| 1 | 12/10 – 18/10 | Tìm hiểu đề tài, xác định yêu cầu | Hoàn thành |
| 2 | 19/10 – 25/10 | Sơ đồ hoạt động, ERD, lược đồ quan hệ | Hoàn thành |
| 3 | 26/10 – 01/11 | Cơ sở dữ liệu SQL Server, dữ liệu mô phỏng | Hoàn thành |
| 4 | 02/11 – 08/11 | Giao diện Web cơ bản | Hoàn thành |
| 5 | 09/11 – 15/11 | Đăng nhập, bệnh nhân, phiếu, mẫu | Hoàn thành |
| 6 | 16/11 – 22/11 | Nhập kết quả, trạng thái, đánh giá kết quả | Hoàn thành |
| 7 | 23/11 – 22/12 | Thanh toán, in phiếu, tra cứu, thống kê | Hoàn thành |
| 8 | 23/12 – 28/12 | Kiểm thử, hoàn thiện giao diện và báo cáo | Đang thực hiện |

## 7. Hạn chế

- Chưa quản lý tài khoản và chưa thêm, sửa danh mục xét nghiệm trên giao diện.
- Máy chủ chưa phân quyền theo vai trò cho chức năng cập nhật giá và thống kê.
- Chưa có kiểm thử tự động; ứng dụng mới chạy cục bộ.