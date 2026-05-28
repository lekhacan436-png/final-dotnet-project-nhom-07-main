using Application.DTOs;
using Core.Entities;
using Infrastructure.Data; 
using Microsoft.EntityFrameworkCore;

namespace Application.Services;

public class MedicalRecordService : IMedicalRecordService
{
    private readonly AppDbContext _context;

    public MedicalRecordService(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Tạo mới hồ sơ bệnh án và kiểm tra tính hợp lệ của dữ liệu
    /// </summary>
    public async Task<MedicalRecord> CreateAsync(CreateMedicalRecordDto dto)
    {
        // 1. Kiểm tra Pet và Vet có tồn tại không trước khi lưu
        var petExists = await _context.Pets.AnyAsync(p => p.Id == dto.PetId);
        var vetExists = await _context.Vets.AnyAsync(v => v.Id == dto.VetId);

        if (!petExists || !vetExists)
        {
            throw new Exception("Thú cưng hoặc Bác sĩ không tồn tại trong hệ thống.");
        }

        var record = new MedicalRecord
        {
            PetId = dto.PetId,
            VetId = dto.VetId,
            Symptoms = dto.Symptoms,
            Diagnosis = dto.Diagnosis,
            Treatment = dto.Treatment,
            CreatedAt = DateTime.UtcNow // Đảm bảo thời gian đồng bộ
        };

        _context.MedicalRecords.Add(record);
        await _context.SaveChangesAsync();
        return record;
    }

    /// <summary>
    /// Lấy lịch sử bệnh án đầy đủ, bao gồm cả đơn thuốc và chi tiết thuốc
    /// </summary>
    public async Task<IEnumerable<MedicalRecord>> GetByPet(int petId)
    {
        return await _context.MedicalRecords
            .Where(m => m.PetId == petId)
            .Include(m => m.Pet)
            .Include(m => m.Vet)
            // Quan trọng: Load thêm đơn thuốc và các loại thuốc trong đơn đó
            .Include(m => m.Prescriptions)
                .ThenInclude(p => p.PrescriptionItems)
                    .ThenInclude(pi => pi.Medicine)
            .OrderByDescending(m => m.CreatedAt) // Hiện hồ sơ mới nhất lên đầu
            .ToListAsync();
    }

    /// <summary>
    /// Lấy chi tiết một hồ sơ bệnh án cụ thể
    /// </summary>
    public async Task<MedicalRecord?> GetByIdAsync(int id)
    {
        return await _context.MedicalRecords
            .Include(m => m.Pet)
            .Include(m => m.Vet)
            .Include(m => m.Prescriptions)
            .FirstOrDefaultAsync(m => m.Id == id);
    }
}