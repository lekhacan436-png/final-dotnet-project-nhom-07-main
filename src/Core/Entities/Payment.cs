namespace Core.Entities;

public class Payment : BaseEntity
{
    public int InvoiceId { get; set; }
    public Invoice? Invoice { get; set; }

    public string Method { get; set; } = "Cash";
    public DateTime PaidAt { get; set; } = DateTime.UtcNow;
}