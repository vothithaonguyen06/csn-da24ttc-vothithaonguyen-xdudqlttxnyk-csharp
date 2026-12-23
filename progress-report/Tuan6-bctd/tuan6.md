# Báo cáo tiến độ tuần 6

**Thời gian:** 16/11/2026 – 22/11/2026

## 1. Công việc thực hiện

- Lập trình API nhập và lưu kết quả cho từng chỉ số của phiếu xét nghiệm.
- Viết hàm xác định trạng thái kết quả Thấp / Bình thường / Cao theo khoảng tham chiếu mô phỏng.
- Lập trình chức năng duyệt kết quả (Quản lý) và các thao tác chuyển trạng thái phiếu.
- Hoàn thiện trang Quản lý kết quả: danh sách phiếu, chi tiết phiếu, nhập kết quả, hiển thị màu theo trạng thái.
- Kiểm thử chức năng với dữ liệu mẫu.

## 2. Kết quả đạt được

- Kết quả nhập vào được lưu trong bảng KETQUA kèm người nhập, người duyệt và thời điểm.
- Hệ thống tự gán Thấp / Bình thường / Cao và hiển thị màu sắc tương ứng; không đưa ra chẩn đoán hay kết luận bệnh.
- Trạng thái phiếu chỉ chuyển theo đúng thứ tự, máy chủ từ chối các bước chuyển không hợp lệ.
- Chỉ Quản lý được duyệt kết quả; Nhân viên chỉ nhập kết quả.
- Đã kiểm thử với các phiếu mẫu, kết quả khớp với kiểm tra bằng câu lệnh SQL.
- Đã commit mã nguồn lên GitHub.

## 3. Khó khăn

Cần xử lý trường hợp nhập thiếu chỉ số, nhập lại kết quả đã lưu và ràng buộc thứ tự trạng thái; một số lỗi phát sinh khi nhập số thập phân do khác định dạng.

## 4. Kế hoạch tuần tiếp theo

- Hoàn thiện thanh toán và in phiếu kết quả.
- Tạo QR-Code và trang tra cứu kết quả cho bệnh nhân.
- Xây dựng thống kê xét nghiệm và doanh thu; kiểm tra luồng hoạt động, sửa lỗi.
