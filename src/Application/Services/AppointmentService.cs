using Application.DTOs;
using Core.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Application.Services;

public class AppointmentService : IAppointmentService
{
    private readonly AppDbContext _context;

    public AppointmentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Appointment> CreateAsync(CreateAppointmentDto dto)
    {
        // Chuyển đổi từ DTO sang Entity (Cần khớp với các trường trong Database của bạn)
        var appointment = new Appointment
        {
            PetId = dto.PetId,
            VetId = dto.VetId,
            AppointmentDate = dto.AppointmentDate,
            Status = "Pending", // Mặc định là chờ duyệt
            Notes = dto.Notes
        };

        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();
        return appointment;
    }

    public async Task<IEnumerable<Appointment>> GetAllAsync()
    {
        return await _context.Appointments
            .Include(a => a.Pet) // Nếu muốn lấy cả thông tin thú cưng
            .Include(a => a.Vet) // Nếu muốn lấy cả thông tin bác sĩ
            .ToListAsync();
    }

    public async Task<IEnumerable<Appointment>> GetByPetAsync(int petId)
    {
        return await _context.Appointments
            .Where(a => a.PetId == petId)
            .ToListAsync();
    }
}