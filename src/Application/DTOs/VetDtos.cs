namespace API.DTOs;
public record PetCreateRequest(string Name, int OwnerId);
public record PrescriptionRequest(List<OrderItem> Items);
public record OrderItem(int MedicationId, int Quantity);