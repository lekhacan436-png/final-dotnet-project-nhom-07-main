namespace Application.DTOs;

public record CreateAppointmentDto(
    int PetId,
    int VetId,
    DateTime AppointmentDate,
    string? Notes
);