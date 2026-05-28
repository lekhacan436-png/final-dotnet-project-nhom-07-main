using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities;

public class Invoice : BaseEntity
{
    // Tổng tiền của hóa đơn
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    // Trạng thái hóa đơn: Pending (Chờ), Paid (Đã thanh toán), Cancelled (Đã hủy)
    public string Status { get; set; } = "Pending";

    // Quan hệ với Thú cưng (Hóa đơn này xuất cho thú cưng nào)
    public int PetId { get; set; }
    public Pet? Pet { get; set; }

    // Danh sách các mục chi tiết trong hóa đơn (Thuốc, Dịch vụ...)
    public List<InvoiceItem> Items { get; set; } = [];

    // Quan hệ 1-1 với thông tin Thanh toán (Payment)
    public Payment? Payment { get; set; }
}