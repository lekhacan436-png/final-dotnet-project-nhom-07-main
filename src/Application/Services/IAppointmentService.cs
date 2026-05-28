using Application.DTOs; // Giả sử bạn đã có thư mục DTOs
using Core.Entities;

namespace Application.Services;

public interface IAppointmentService
{
    /// <summary>
    /// Tạo mới một lịch hẹn khám
    /// </summary>
    Task<Appointment> CreateAsync(CreateAppointmentDto dto);

    /// <summary>
    /// Lấy danh sách toàn bộ lịch hẹn
    /// </summary>
    Task<IEnumerable<Appointment>> GetAllAsync();

    /// <summary>
    /// Lấy lịch hẹn theo ID thú cưng
    /// </summary>
    Task<IEnumerable<Appointment>> GetByPetAsync(int petId);
}