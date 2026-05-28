namespace Core.Entities;

public class Appointment : BaseEntity
{
    public DateTime AppointmentDate { get; set; }
    public string? Notes { get; set; }
    public string Status { get; set; } = "Scheduled"; // Các trạng thái: Scheduled, Completed, Cancelled

    // Quan hệ với Thú cưng
    public int PetId { get; set; }
    public Pet? Pet { get; set; }

    // Quan hệ với Bác sĩ (Cần bổ sung)
    public int VetId { get; set; }
    public Vet? Vet { get; set; }
}