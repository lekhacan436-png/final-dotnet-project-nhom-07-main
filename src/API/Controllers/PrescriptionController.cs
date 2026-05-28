using Application.DTOs;  
using Core.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Mime;

namespace API.Controllers;

/// <summary>
/// Hệ thống kê đơn thuốc và quản lý dược phẩm - Vet Clinic
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Authorize(Roles = "Admin")] 
public class PrescriptionController(AppDbContext context) : ControllerBase
{
    /// <summary> Lấy danh sách toàn bộ các đơn thuốc đã kê </summary>
    [HttpGet]
        public async Task<IActionResult> GetAll()
    {
        var prescriptions = await context.Prescriptions
            .Include(p => p.PrescriptionItems)
            .ToListAsync();
        return Ok(prescriptions);
    }

    /// <summary> Xem chi tiết một đơn thuốc cụ thể </summary>
    [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
    {
        var prescription = await context.Prescriptions
            .Include(p => p.PrescriptionItems)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (prescription == null) 
            return NotFound(new { Message = "Không tìm thấy đơn thuốc này." });

        return Ok(prescription);
    }

    /// <summary>
    /// Thực hiện kê đơn thuốc và tự động cập nhật số lượng tồn kho
    /// </summary>
    [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreatePrescription([FromBody] CreatePrescriptionDto request)
    {
        // 1. Khởi tạo đơn thuốc mới
        var prescription = new Prescription
        {
            // DÒNG QUAN TRỌNG: Gán ID hồ sơ bệnh án để khớp với Id=1 trong dữ liệu của bạn
            MedicalRecordId = request.MedicalRecordId, 
            PrescriptionItems = new List<PrescriptionItem>()
        };

        foreach (var item in request.Items)
        {
            var med = await context.Medicines.FindAsync(item.MedicineId);

            if (med == null)
                return BadRequest($"Lỗi: Không tìm thấy thuốc có ID {item.MedicineId}.");

            // Kiểm tra tồn kho
            if (med.StockQuantity < item.Quantity)
                return BadRequest($"Lỗi: Thuốc '{med.Name}' không đủ số lượng (Hiện còn: {med.StockQuantity}).");

            // 2. Trừ kho thực tế
            med.StockQuantity -= item.Quantity;

            prescription.PrescriptionItems.Add(new PrescriptionItem
            {
                MedicineId = item.MedicineId, 
                Quantity = item.Quantity,
                Dosage = item.Dosage  
            });
        }

        // 3. Lưu vào SQL Server
        context.Prescriptions.Add(prescription);
        await context.SaveChangesAsync();

        return Ok(new { 
            Message = "Kê đơn thành công!", 
            Detail = "Hệ thống đã cập nhật số lượng thuốc trong kho." 
        });
    }

    /// <summary> Xóa đơn thuốc khỏi hệ thống </summary>
    [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
    {
        var prescription = await context.Prescriptions.FindAsync(id);
        if (prescription == null) 
            return NotFound(new { Message = "Không thể xóa vì không tìm thấy đơn thuốc này." });

        context.Prescriptions.Remove(prescription);
        await context.SaveChangesAsync();
        return Ok(new { Message = "Đã xóa đơn thuốc thành công." });
    }
}