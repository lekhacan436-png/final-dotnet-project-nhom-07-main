namespace Application.DTOs;

public class CreateInvoiceDto
{
    public int PetId { get; set; }
    public List<CreateInvoiceItemDto> Items { get; set; } = [];
}

public class CreateInvoiceItemDto
{
    // Đổi ItemName thành MedicineId để khớp với thuộc tính trong InvoiceItem.cs của bạn
    public int MedicineId { get; set; } 
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}