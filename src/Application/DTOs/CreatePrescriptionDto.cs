namespace Application.DTOs;

public class CreatePrescriptionDto
{
    // --- BỔ SUNG DÒNG NÀY ĐỂ HẾT LỖI BUILD ---
    public int MedicalRecordId { get; set; } 

    // Danh sách các loại thuốc cần kê trong đơn
    public List<PrescriptionItemDto> Items { get; set; } = new(); 
}

public class PrescriptionItemDto
{
    public int MedicineId { get; set; }
    public int Quantity { get; set; }
    public string Dosage { get; set; } = string.Empty;  
}