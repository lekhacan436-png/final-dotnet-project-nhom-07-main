namespace Core.Entities;

public class InvoiceItem
{
    // KHÔNG dùng Id ở đây
    public int InvoiceId { get; set; }
    public int MedicineId { get; set; }
    
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; } // Giá tại thời điểm bán

    // Navigation properties
    public Invoice? Invoice { get; set; }
    public Medicine? Medicine { get; set; }
}