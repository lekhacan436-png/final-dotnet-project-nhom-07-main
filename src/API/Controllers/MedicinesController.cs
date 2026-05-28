using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Application.DTOs; // Giả định DTO của bạn nằm trong namespace này
using Infrastructure.Data; // THÊM DÒNG NÀY: Để nhận diện AppDbContext
using Core.Entities;       // THÊM DÒNG NÀY: Để nhận diện thực thể Medicine

namespace API.Controllers;

/// <summary>
/// Quản lý kho thuốc và vật tư y tế
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class MedicinesController : ControllerBase
{
    private readonly AppDbContext _context;

    public MedicinesController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary> Lấy danh sách toàn bộ thuốc trong kho </summary>
    [HttpGet]
        public async Task<IActionResult> GetAll()
    {
        var medicines = await _context.Medicines.ToListAsync();
        return Ok(medicines);
    }

    /// <summary> Thêm loại thuốc mới vào danh mục </summary>
    [HttpPost]
        public async Task<IActionResult> Add([FromBody] MedicineDto dto)
    {
        var medicine = new Medicine
        {
            Name = dto.Name,
            Unit = dto.Unit,
            UnitPrice = dto.UnitPrice,
            StockQuantity = dto.StockQuantity,
            Description = dto.Description
        };

        _context.Medicines.Add(medicine);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = medicine.Id }, medicine);
    }

    /// <summary> Cập nhật thông tin thuốc hoặc điều chỉnh số lượng tồn kho </summary>
    [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] MedicineDto dto)
    {
        var medicine = await _context.Medicines.FindAsync(id);
        if (medicine == null) return NotFound(new { Message = "Không tìm thấy loại thuốc này trong kho." });

        medicine.Name = dto.Name;
        medicine.Unit = dto.Unit;
        medicine.UnitPrice = dto.UnitPrice;
        medicine.StockQuantity = dto.StockQuantity;
        medicine.Description = dto.Description;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    /// <summary> Xóa thuốc khỏi danh mục </summary>
    [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
    {
        var medicine = await _context.Medicines.FindAsync(id);
        if (medicine == null) return NotFound(new { Message = "Không thể xóa vì không tìm thấy mã thuốc này." });

        _context.Medicines.Remove(medicine);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Đã xóa thuốc khỏi hệ thống thành công." });
    }
} 