using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Data; 
using Core.Entities; 
using Application.DTOs; 

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicesController : ControllerBase
{
    private readonly AppDbContext _context;

    public ServicesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
        public async Task<IActionResult> GetAll()
    {
        var services = await _context.Services.ToListAsync();
        return Ok(services);
    }

    [HttpPost]
        public async Task<IActionResult> Add([FromBody] CreateServiceDto dto) // Đã sửa thành CreateServiceDto để khớp với record bạn khai báo
    {
        var service = new Service
        {
            Name = dto.Name,
            Price = dto.Price,
            Description = dto.Description
        };

        _context.Services.Add(service);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = service.Id }, service);
    }

    [HttpPut("{id}")]
        public async Task<IActionResult> UpdateService(int id, [FromBody] CreateServiceDto dto) // Sử dụng CreateServiceDto đồng nhất
    {
        var service = await _context.Services.FindAsync(id);
        if (service == null) return NotFound(new { Message = "Không tìm thấy dịch vụ." });

        service.Name = dto.Name;
        service.Price = dto.Price;
        service.Description = dto.Description;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteService(int id)
    {
        var service = await _context.Services.FindAsync(id);
        if (service == null) return NotFound(new { Message = "Không tìm thấy mã dịch vụ." });

        _context.Services.Remove(service);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Đã xóa dịch vụ thành công." });
    }
}