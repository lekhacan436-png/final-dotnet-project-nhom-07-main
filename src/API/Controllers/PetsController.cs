using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Data; 
using Core.Entities; 
using Application.DTOs; 

namespace API.Controllers;

/// <summary>
/// Quản lý danh sách và thông tin thú cưng
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class PetsController : ControllerBase
{
    private readonly AppDbContext _context;

    public PetsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
        public async Task<IActionResult> GetActive()
    {
        var pets = await _context.Pets.ToListAsync();
        return Ok(pets);
    }

    [HttpPost]
        public async Task<IActionResult> Add([FromBody] PetUpdateDto dto)
    {
        var pet = new Pet
        {
            Name = dto.Name,
            Species = dto.Species,
            Breed = dto.Breed,
            DateOfBirth = dto.DateOfBirth,
            OwnerId = dto.OwnerId
        };

        _context.Pets.Add(pet);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetActive), new { id = pet.Id }, pet);
    }

    [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePet(int id, [FromBody] PetUpdateDto dto)
    {
        var pet = await _context.Pets.FindAsync(id);
        if (pet == null) return NotFound(new { Message = "Không tìm thấy hồ sơ thú cưng này." });

        pet.Name = dto.Name;
        pet.Species = dto.Species;
        pet.Breed = dto.Breed;
        pet.DateOfBirth = dto.DateOfBirth;
        pet.OwnerId = dto.OwnerId;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePet(int id)
    {
        var pet = await _context.Pets.FindAsync(id);
        if (pet == null) return NotFound(new { Message = "Không thể xóa vì không tìm thấy mã thú cưng này." });

        _context.Pets.Remove(pet);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Đã xóa hồ sơ thú cưng thành công." });
    }
}