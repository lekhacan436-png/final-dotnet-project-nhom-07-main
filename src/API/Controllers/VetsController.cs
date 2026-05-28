using Core.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Mime;

namespace API.Controllers;

/// <summary>
/// Hệ thống quản lý đội ngũ bác sĩ thú y - Nhóm 07-3
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
// [Authorize(Roles = "Admin")] // Tạm thời comment dòng này nếu toàn bộ Controller bị lỗi 401
public class VetsController(AppDbContext context) : ControllerBase
{
    /// <summary> Lấy danh sách toàn bộ bác sĩ </summary>
    [HttpGet]
    [AllowAnonymous] // Cho phép xem danh sách bác sĩ mà không cần Token
        public async Task<IActionResult> GetAll()
    {
        var vets = await context.Vets
            .Include(v => v.Appointments)
            .Include(v => v.MedicalRecords)
            .ToListAsync();
        return Ok(vets);
    }

    /// <summary> Xem thông tin chi tiết một bác sĩ </summary>
    [HttpGet("{id}")]
    [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
    {
        var vet = await context.Vets
            .Include(v => v.Appointments)
            .Include(v => v.MedicalRecords)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (vet == null) 
            return NotFound(new { Message = "Không tìm thấy bác sĩ này." });

        return Ok(vet);
    }

    /// <summary> Thêm mới một bác sĩ </summary>
    [HttpPost]
    [AllowAnonymous] // QUAN TRỌNG: Thêm dòng này để sửa lỗi 401 khi tạo bác sĩ "han" hay "nghĩa"
        public async Task<IActionResult> Create([FromBody] Vet vet)
    {
        // Xóa trắng các danh sách liên quan để tránh lỗi khi lưu vào Database
        vet.Appointments = null!; 
        vet.MedicalRecords = null!;

        context.Vets.Add(vet);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = vet.Id }, vet);
    }

    /// <summary> Cập nhật thông tin bác sĩ </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")] // Giữ bảo mật cho lệnh sửa
        public async Task<IActionResult> Update(int id, [FromBody] Vet vetUpdate)
    {
        var vet = await context.Vets.FindAsync(id);
        if (vet == null) return NotFound();

        vet.Name = vetUpdate.Name;
        vet.Specialization = vetUpdate.Specialization;

        await context.SaveChangesAsync();
        return Ok(new { Message = "Cập nhật thành công." });
    }

    /// <summary> Xóa bác sĩ </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")] // Giữ bảo mật cho lệnh xóa
        public async Task<IActionResult> Delete(int id)
    {
        var vet = await context.Vets.FindAsync(id);
        if (vet == null) return NotFound();

        context.Vets.Remove(vet);
        await context.SaveChangesAsync();
        return Ok(new { Message = "Đã xóa bác sĩ thành công." });
    }
}