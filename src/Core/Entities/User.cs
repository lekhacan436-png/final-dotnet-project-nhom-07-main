namespace Core.Entities;
public class User {
    public int Id { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public required string FullName { get; set; }
    public string Role { get; set; } = "User"; // Admin hoặc User
    public List<Pet> Pets { get; set; } = []; // 1-N: Chủ sở hữu thú cưng
}