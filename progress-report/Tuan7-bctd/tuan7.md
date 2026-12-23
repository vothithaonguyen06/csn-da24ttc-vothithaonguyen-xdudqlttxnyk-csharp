# Báo cáo tiến độ tuần 7

**Thời gian:** 23/11/2026 – 29/11/2026

## 1. Công việc thực hiện

- Lập trình chức năng thanh toán: tính tiền còn lại, ghi nhận phương thức thanh toán, cập nhật trạng thái thanh toán của phiếu.
- Xây dựng chức năng in phiếu kết quả.
- Tạo QR-Code chứa mã tra cứu và xây dựng trang tra cứu kết quả dành cho bệnh nhân (không cần tài khoản).
- Xây dựng thống kê số lượng xét nghiệm và doanh thu (dành cho Quản lý).
- Kiểm tra toàn bộ luồng từ tiếp nhận đến trả kết quả và sửa lỗi phát sinh.

## 2. Kết quả đạt được

- Phiếu chỉ được trả kết quả khi đã thanh toán đủ; số tiền thu do máy chủ tính từ dữ liệu, không lấy từ giao diện.
- Có thể in phiếu kết quả khi dữ liệu đã hoàn tất.
- QR-Code chỉ chứa mã tra cứu; quét QR mở trang Web tra cứu và hiển thị kết quả mô phỏng của phiếu đã hoàn tất.
- Trang tra cứu không hiển thị kết quả của phiếu chưa hoàn tất; có ghi chú dữ liệu chỉ mang tính mô phỏng.
- Trang thống kê hiển thị doanh thu theo ngày, số phiếu theo trạng thái và tỷ lệ xét nghiệm theo nhóm.
- Các chức năng chính đã chạy đúng luồng: tiếp nhận → lấy mẫu → xét nghiệm → duyệt kết quả → thanh toán → trả kết quả.

## 3. Khó khăn

Việc quét QR bằng điện thoại cần truy cập được máy chạy ứng dụng trong cùng mạng; phải cấu hình địa chỉ truy cập và cho phép kết nối qua tường lửa.

## 4. Kế hoạch tuần tiếp theo

- Kiểm thử toàn bộ ứng dụng bằng dữ liệu mô phỏng, sửa lỗi và hoàn thiện giao diện.
- Chuẩn bị dữ liệu minh họa, hoàn thiện README.md và quyển báo cáo đồ án.
