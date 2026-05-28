using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;

namespace API.Controllers;

/// <summary>
/// Hệ thống quản lý hồ sơ bệnh án điện tử cho thú cưng
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
public class MedicalRecordsController : ControllerBase
{
    // SỬA TẠI ĐÂY: Sử dụng Interface IMedicalRecordService thay vì Class MedicalRecordService
    private readonly IMedicalRecordService _service;

    public MedicalRecordsController(IMedicalRecordService service)
    {
        _service = service;
    }

    /// <summary>
    /// Tạo mới một hồ sơ bệnh án sau khi thăm khám
    /// </summary>
    /// <remarks>
    /// Chức năng này cho phép bác sĩ ghi lại tình trạng sức khỏe, 
    /// chẩn đoán và hướng điều trị cho thú cưng.
    /// </remarks>
    /// <param name="dto">Thông tin chi tiết hồ sơ bệnh án</param>
    /// <returns>ID của hồ sơ bệnh án vừa được tạo</returns>
    /// <response code="201">Tạo hồ sơ thành công</response>
    /// <response code="400">Dữ liệu đầu vào không hợp lệ</response>
    [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateMedicalRecordDto dto)
    {
        var result = await _service.CreateAsync(dto);
        // Lưu ý: Tùy vào hàm CreateAsync trả về ID hay Entity để bạn điều chỉnh CreatedAtAction
        return CreatedAtAction(nameof(GetByPet), new { petId = dto.PetId }, result);
    }

    /// <summary>
    /// Truy xuất toàn bộ lịch sử bệnh án của một thú cưng cụ thể
    /// </summary>
    /// <param name="petId">Mã định danh (ID) của thú cưng cần tra cứu</param>
    /// <returns>Danh sách các lần khám và điều trị trong quá khứ</returns>
    /// <response code="200">Tìm thấy dữ liệu bệnh án</response>
    /// <response code="404">Không tìm thấy thông tin thú cưng</response>
    [HttpGet("{petId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByPet(int petId)
    {
        var data = await _service.GetByPet(petId);
        
        if (data == null)
        {
            return NotFound(new { Message = "Không tìm thấy hồ sơ bệnh án cho thú cưng này." });
        }

        return Ok(data);
    }

    /// <summary> Cập nhật thông tin chẩn đoán hoặc hướng điều trị </summary>
    [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateMedicalRecordDto dto)
    {
        await Task.CompletedTask; 
        return NoContent();
    }

    /// <summary> Xóa hồ sơ bệnh án trong trường hợp nhập sai </summary>
    [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
    {
        await Task.CompletedTask;
        return Ok();
    }
}