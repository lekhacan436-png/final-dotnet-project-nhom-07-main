# Đặc tả yêu cầu (SRS)
<<<<<<< HEAD
=======
# Software Requirements Specification (SRS) - Hệ thống Quản lý Phòng khám Thú y

## 1. Giới thiệu
### 1.1 Mục đích
[cite_start]Số hóa quy trình vận hành phòng khám thú y từ tiếp nhận, chẩn đoán, kê đơn đến lập hóa đơn[cite: 273].
### 1.2 Phạm vi dự án
- [cite_start]**Hệ thống sẽ làm:** Quản lý khách hàng, thú cưng, hồ sơ bệnh án, lịch hẹn, kho thuốc và báo cáo doanh thu[cite: 278, 279, 281, 284].
- [cite_start]**Hệ thống không làm:** Thanh toán tự động qua ngân hàng, tích hợp thiết bị xét nghiệm, ứng dụng di động[cite: 286, 287, 288].

## 2. Mô tả tổng quan
### 2.1 Các nhóm người dùng (User Classes)
- [cite_start]**Administrator:** Quản trị hệ thống, tài khoản, xem báo cáo[cite: 294].
- [cite_start]**Bác sĩ thú y:** Khám bệnh, chẩn đoán, kê đơn thuốc[cite: 294].
- [cite_start]**Lễ tân:** Tiếp nhận khách, quản lý lịch hẹn, lập hóa đơn[cite: 294].
- [cite_start]**Nhân viên kho:** Quản lý tồn kho thuốc và vật tư y tế[cite: 294].

## 3. Yêu cầu chức năng (Functional Requirements)
| ID | Tính năng | Mô tả (User Story) | Ưu tiên |
|:---|:---|:---|:---|
| UC-01 | Đăng nhập | [cite_start]Đăng nhập hệ thống qua JWT[cite: 301]. | Cao |
| UC-12 | Tiếp nhận ca | [cite_start]Lễ tân tạo phiếu khám mới (CheckedIn)[cite: 315]. | Cao |
| UC-14 | Kê đơn thuốc | [cite_start]Bác sĩ chọn thuốc từ kho, ghi liều lượng[cite: 317]. | Cao |
| UC-18 | Xuất kho tự động| [cite_start]Tự động trừ tồn kho khi xác nhận đơn thuốc[cite: 322]. | Cao |

## 4. Yêu cầu phi chức năng
- [cite_start]**Công nghệ:** .NET 8, SQL Server 2022, React + TypeScript[cite: 334, 336, 338].
- [cite_start]**Bảo mật:** JWT (Bearer Token), mật khẩu băm BCrypt[cite: 337].
- [cite_start]**Hiệu năng:** Phản hồi API < 2 giây, hỗ trợ 50 người dùng đồng thời[cite: 339].
>>>>>>> 615952f8598616b16e1ce8d3facde2acd6db458e
