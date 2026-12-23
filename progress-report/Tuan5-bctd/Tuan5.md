# Báo cáo tiến độ tuần 5

**Thời gian:** 09/11/2026 – 15/11/2026

## 1. Công việc thực hiện

- Tạo project ASP.NET Core Web API (.NET 8), cấu hình phục vụ giao diện HTML/CSS/JS và chuỗi kết nối SQL Server (CSDL QLTTXNYK).
- Xây dựng chức năng đăng nhập và phân quyền Quản lý/Nhân viên (băm mật khẩu BCrypt, xác thực bằng cookie).
- Lập trình API trả dữ liệu dạng JSON (bệnh nhân, danh mục loại xét nghiệm, chỉ số, giá, phiếu) cho giao diện và API thêm, sửa bệnh nhân; tìm kiếm thực hiện trên giao diện.
- Lập trình API tạo phiếu xét nghiệm (tự sinh mã phiếu, mã tra cứu, tính tổng tiền từ bảng giá) và ghi nhận mẫu xét nghiệm.
- Kết nối các trang giao diện với API thay cho dữ liệu mẫu tĩnh.

## 2. Kết quả đạt được

- Ứng dụng đọc và ghi dữ liệu thật trên SQL Server cho bệnh nhân, phiếu xét nghiệm, chi tiết phiếu và mẫu.
- Đăng nhập bằng tài khoản trong bảng TAIKHOAN; Nhân viên không truy cập được chức năng dành cho Quản lý.
- Dữ liệu nhập được kiểm tra ở cả giao diện (JavaScript) và máy chủ (C#); cơ sở dữ liệu có ràng buộc khóa chính, khóa ngoại.
- Tổng tiền phiếu được tính lại ở máy chủ từ bảng giá, không phụ thuộc số liệu gửi từ giao diện.
- Đã commit mã nguồn và cập nhật README.md lên GitHub.

## 3. Khó khăn

Còn lúng túng khi dùng C# truy vấn SQL Server (kết nối, truy vấn có tham số, giao dịch khi lưu phiếu và chi tiết phiếu) và khi chuyển giao diện sang gọi API bất đồng bộ.

## 4. Kế hoạch tuần tiếp theo

- Lập trình nhập, lưu và duyệt kết quả xét nghiệm.
- Tự động xác định Thấp / Bình thường / Cao theo khoảng tham chiếu mô phỏng.
- Quản lý chuyển trạng thái phiếu: Đã tiếp nhận → Đã lấy mẫu → Đang xét nghiệm → Đã có kết quả → Đã trả kết quả.
