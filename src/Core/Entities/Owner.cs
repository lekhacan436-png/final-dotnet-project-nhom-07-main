namespace Core.Entities;

/// <summary>
/// Thông tin chủ sở hữu của thú cưng (Khách hàng)
/// </summary>
public class Owner : BaseEntity
{
    /// <summary> Họ và tên đầy đủ của chủ nuôi </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary> Số điện thoại liên lạc </summary>
    public string PhoneNumber { get; set; } = string.Empty;

    /// <summary> Địa chỉ liên hệ </summary>
    public string? Address { get; set; }

    /// <summary> Email liên lạc (nếu có) </summary>
    public string? Email { get; set; }

    /// <summary> 
    /// Danh sách các thú cưng thuộc sở hữu của người này.
    /// Thiết lập quan hệ 1-N (Một chủ nuôi - Nhiều thú cưng)
    /// </summary>
    public List<Pet> Pets { get; set; } = [];
}