namespace Core.Entities;

public class Pet : BaseEntity // Nên kế thừa BaseEntity để có Id và CreatedAt
{
    public required string Name { get; set; }
    
    // Bổ sung để khớp với Controller
    public string? Species { get; set; } 
    public string? Breed { get; set; }
    public DateTime? DateOfBirth { get; set; }

    public int OwnerId { get; set; }
    // Đổi từ User sang Owner để đồng bộ
    public Owner? Owner { get; set; } 
    
    public List<Appointment> Appointments { get; set; } = [];
}