using System.Text.Json.Serialization; // <-- 1. BẮT BUỘC thêm dòng này để dùng được JsonIgnore

namespace Core.Entities;

public class Vet : BaseEntity
{
    public required string Name { get; set; }
    public string? Specialization { get; set; }

    [JsonIgnore] // <-- 2. Thêm vào đây để Swagger không hiện Appointments dài ngoằng
    public List<Appointment> Appointments { get; set; } = [];

    [JsonIgnore] // <-- 3. Thêm vào đây để Swagger không hiện MedicalRecords
    public List<MedicalRecord> MedicalRecords { get; set; } = [];
}