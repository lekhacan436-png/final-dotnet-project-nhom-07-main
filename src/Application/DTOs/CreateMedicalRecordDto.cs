namespace Application.DTOs;

public class CreateMedicalRecordDto
{
    public int PetId { get; set; }
    public int VetId { get; set; }
    public string? Symptoms { get; set; }
    public string? Diagnosis { get; set; }
    public string? Treatment { get; set; }
}