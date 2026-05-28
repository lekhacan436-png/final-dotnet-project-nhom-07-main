# Tài liệu API
# API Specification - Veterinary Clinic System

## 1. Thông tin chung
- **Base URL:** `https://api.vetclinic.com/v1`
- [cite_start]**Định dạng:** `application/json` [cite: 334]

## 2. Chi tiết Endpoints

### 2.1 Quản lý Thú cưng
- **Endpoint:** `/api/pets`
- **Method:** `GET`
- [cite_start]**Response (200 OK):** Danh sách thú cưng gồm tên, loài, giống[cite: 308].

### 2.2 Lưu hồ sơ bệnh án & Xuất kho (UC-18)
- **Endpoint:** `/api/medical-records`
- **Method:** `POST`
- [cite_start]**Body:** `{ "petId": 1, "diagnosis": "...", "medicines": [...] }` [cite: 463]
- **Responses:**
    - [cite_start]`200 OK`: Lưu thành công và trừ tồn kho[cite: 468].
    - [cite_start]`400 Bad Request`: Thuốc không đủ tồn kho[cite: 464].