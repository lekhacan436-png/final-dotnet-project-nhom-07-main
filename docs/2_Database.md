# Thiết kế Cơ sở dữ liệu
# Database Design Documentation - Veterinary Clinic Management

## 1. Sơ đồ thực thể liên kết (ERD)
![Sơ đồ ERD](Chèn_link_ảnh_ERD_từ_tài_liệu_của_bạn_vào_đây)

## 2. Chi tiết các bảng (Table Schema)

### 2.1 Bảng `Pets` (Thú cưng)
| Cột | Kiểu dữ liệu | Ràng buộc | Mô tả |
|:---|:---|:---|:---|
| `Id` | INT | PK, Auto Inc | [cite_start]ID duy nhất [cite: 368] |
| `CustomerId`| INT | FK | [cite_start]Chủ sở hữu [cite: 368] |
| `Name` | NVARCHAR(100)| Not Null | [cite_start]Tên thú cưng [cite: 368] |
| `Species` | NVARCHAR(50) | Not Null | [cite_start]Loài (Chó, Mèo...) [cite: 368] |

### 2.2 Bảng `MedicalRecords` (Hồ sơ bệnh án)
| Cột | Kiểu dữ liệu | Ràng buộc | Mô tả |
|:---|:---|:---|:---|
| `Id` | INT | PK | [cite_start]ID hồ sơ [cite: 370] |
| `PetId` | INT | FK | [cite_start]Thú cưng được khám [cite: 370] |
| `Diagnosis` | NVARCHAR(MAX)| Not Null | [cite_start]Chẩn đoán bệnh [cite: 370] |

## 3. Quy ước đặt tên
- [cite_start]Tên bảng: PascalCase, số nhiều (Ví dụ: `Customers`, `Medicines`)[cite: 343, 349].
- Khóa chính: `Id`.