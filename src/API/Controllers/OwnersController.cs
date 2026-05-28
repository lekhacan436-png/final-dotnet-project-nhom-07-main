using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Data; 
using Core.Entities; 
using Application.DTOs; 

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OwnersController : ControllerBase
{
    private readonly AppDbContext _context;

    public OwnersController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary> Lấy danh sách tất cả chủ nuôi </summary>
    [HttpGet]
        public async Task<IActionResult> GetAll()
    {
        var owners = await _context.Owners.ToListAsync();
        return Ok(owners);
    }

    /// <summary> Thêm một chủ nuôi mới vào hệ thống </summary>
    [HttpPost]
        public async Task<IActionResult> Add([FromBody] OwnerUpdateDto dto) // Đã đổi từ OwnerDto thành OwnerUpdateDto để khớp với record bạn tạo
    {
        var owner = new Owner
        {
            FullName = dto.FullName,
            PhoneNumber = dto.PhoneNumber,
            Address = dto.Address,
            Email = dto.Email
        };

        _context.Owners.Add(owner);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = owner.Id }, owner);
    }

    /// <summary> Cập nhật thông tin chủ nuôi </summary>
    [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOwner(int id, [FromBody] OwnerUpdateDto dto)
    {
        var owner = await _context.Owners.FindAsync(id);
        if (owner == null) return NotFound(new { Message = "Không tìm thấy thông tin chủ nuôi này." });

        owner.FullName = dto.FullName;
        owner.PhoneNumber = dto.PhoneNumber;
        owner.Address = dto.Address;
        owner.Email = dto.Email;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    /// <summary> Xóa chủ nuôi khỏi hệ thống </summary>
    [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOwner(int id)
    {
        var owner = await _context.Owners.FindAsync(id);
        if (owner == null) return NotFound(new { Message = "Không thể xóa vì không tìm thấy mã chủ nuôi này." });

        _context.Owners.Remove(owner);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Đã xóa thông tin chủ nuôi thành công." });
    }
}