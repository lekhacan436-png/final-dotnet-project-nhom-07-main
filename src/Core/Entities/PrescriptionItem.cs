namespace Core.Entities;

public class PrescriptionItem
{
    // KHÔNG dùng Id ở đây vì đã cấu hình HasKey trong AppDbContext
    public int PrescriptionId { get; set; }
    public int MedicineId { get; set; }   
    
    public int Quantity { get; set; }
    public string Dosage { get; set; } = string.Empty;

    // Navigation properties
    public Prescription? Prescription { get; set; }
    public Medicine? Medicine { get; set; }
}