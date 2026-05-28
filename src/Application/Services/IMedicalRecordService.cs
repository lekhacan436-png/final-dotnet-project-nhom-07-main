using Application.DTOs;
using Core.Entities;

namespace Application.Services;

public interface IMedicalRecordService
{
    /// <summary>
    /// Định nghĩa hàm tạo mới hồ sơ bệnh án
    /// </summary>
    /// <param name="dto">Dữ liệu từ Client gửi lên</param>
    Task<MedicalRecord> CreateAsync(CreateMedicalRecordDto dto);

    /// <summary>
    /// Định nghĩa hàm lấy danh sách hồ sơ theo ID thú cưng
    /// </summary>
    /// <param name="petId">ID của thú cưng cần tra cứu</param>
    Task<IEnumerable<MedicalRecord>> GetByPet(int petId);
}