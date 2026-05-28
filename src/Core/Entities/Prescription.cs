namespace Core.Entities;

public class Prescription
{
    public int Id { get; set; }
    public int MedicalRecordId { get; set; }
    public DateTime DateCreated { get; set; } = DateTime.Now;

    // Quan hệ với Hồ sơ bệnh án
    public MedicalRecord? MedicalRecord { get; set; }

    // Danh sách các loại thuốc trong đơn
    public ICollection<PrescriptionItem> PrescriptionItems { get; set; } = new List<PrescriptionItem>();
}