using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
// --- CODE BỔ SUNG: Khai báo namespace để nhận diện Service và DTO ---
using Application.Services; 
using Application.DTOs;

namespace API.Controllers // Đã chỉnh sửa namespace cho khớp với dự án của bạn
{
    /// <summary>
    /// Quản lý lịch hẹn khám cho thú cưng
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
        public class AppointmentsController : ControllerBase
    {
        // --- CODE BỔ SUNG: Kết nối với IAppointmentService ---
        private readonly IAppointmentService _appointmentService;

        public AppointmentsController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        // --- Class DTO của bạn (Đã thêm dấu '?' để xóa cảnh báo CS8618 trong image_a27e34.png) ---
        public class AppointmentDto
        {
            public int PetId { get; set; }
            public int VetId { get; set; }
            public int ServiceId { get; set; }
            public DateTime AppointmentDate { get; set; }
            public string Status { get; set; } = "Pending";
            public string? Notes { get; set; } // Thêm '?' để tránh lỗi Null
        }

        /// <summary> Khách hàng tạo lệnh đặt lịch khám mới </summary>
        [HttpPost]
                // SỬA TẠI ĐÂY: Gọi service để lưu dữ liệu thực tế vào DB
        public async Task<IActionResult> Create([FromBody] CreateAppointmentDto dto) 
        {
            var result = await _appointmentService.CreateAsync(dto);
            return Ok(result);
        }

        /// <summary> Xem toàn bộ danh sách lịch hẹn (Dành cho Admin/Bác sĩ) </summary>
        [HttpGet]
                public async Task<IActionResult> GetAll() 
        {
            var data = await _appointmentService.GetAllAsync();
            return Ok(data);
        }

        /// <summary> Xem chi tiết một lịch hẹn cụ thể </summary>
        [HttpGet("{id}")]
                public IActionResult GetById(int id) => Ok();

        /// <summary> Cập nhật thông tin hoặc trạng thái lịch hẹn </summary>
        [HttpPut("{id}")]
                public IActionResult Update(int id, [FromBody] AppointmentDto appointmentDto) => Ok();

        /// <summary> Hủy hoặc xóa lịch hẹn khỏi hệ thống </summary>
        [HttpDelete("{id}")]
                public IActionResult Delete(int id) => Ok();
    }
}