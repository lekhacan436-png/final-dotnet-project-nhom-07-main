namespace Core.Entities;

public class MedicalRecord : BaseEntity
{
    public int PetId { get; set; }
    public Pet? Pet { get; set; }

    public int VetId { get; set; }
    public Vet? Vet { get; set; }

    public string? Symptoms { get; set; }
    public string? Diagnosis { get; set; }
    public string? Treatment { get; set; }

    public List<Prescription> Prescriptions { get; set; } = [];
}