namespace Core.Entities;

public class Medicine : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; } // Cần thiết cho hóa đơn
    public int StockQuantity { get; set; } 
    public string? Description { get; set; }
}