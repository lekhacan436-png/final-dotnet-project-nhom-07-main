using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens; // --- THÊM MỚI ---
using System.IdentityModel.Tokens.Jwt; // --- THÊM MỚI ---
using System.Security.Claims; // --- THÊM MỚI ---
using System.Text; // --- THÊM MỚI ---

namespace YourProject.Controllers
{
    /// <summary>
    /// Quản lý xác thực và phân quyền cho dự án Vet Clinic
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
        public class AuthController : ControllerBase
    {
        // 1. Khai báo IConfiguration để đọc SecretKey từ file appsettings.json
        private readonly IConfiguration _configuration;

        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        /// <summary> Đăng ký tài khoản người dùng mới </summary>
        [HttpPost("register")]
                public IActionResult Register([FromBody] AuthRequest request) => Ok();

        /// <summary> Đăng nhập hệ thống để nhận về mã JWT Token </summary>
        [HttpPost("login")]
                public IActionResult Login([FromBody] AuthRequest request) 
        {
            // 1. Kiểm tra tài khoản mẫu của bạn
            if (request.Email == "lekhacan436@gmail.com" && request.Password == "LEKHACan2006") 
            {
                // --- ĐOẠN CODE SỬA LỖI: TẠO TOKEN THẬT TỪ CẤU HÌNH ---
                var jwtSettings = _configuration.GetSection("JwtSettings");
                var secretKey = jwtSettings["SecretKey"] ?? "Key_Mac_Dinh_Sieu_Bao_Mat_Nhom_07_3";
                
                // Phải dùng UTF8 để khớp với cấu hình trong Program.cs
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

                // Tạo danh sách thông tin định danh (Claims) cho Token
                var claims = new List<Claim>
                {
                    new Claim(JwtRegisteredClaimNames.Sub, request.Email),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(ClaimTypes.Email, request.Email),
                    new Claim(ClaimTypes.Role, "Admin") // Gán quyền Admin mặc định để test
                };

                // Cấu hình thông số tạo Token
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = DateTime.UtcNow.AddDays(7), // Token có hạn 7 ngày
                    Issuer = jwtSettings["Issuer"],
                    Audience = jwtSettings["Audience"],
                    SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature)
                };

                var tokenHandler = new JwtSecurityTokenHandler();
                var securityToken = tokenHandler.CreateToken(tokenDescriptor);
                
                // Đây là mã Token "xịn" đã được ký bằng SecretKey chính xác
                var token = tokenHandler.WriteToken(securityToken); 
                // ---------------------------------------------------
                
                return Ok(new { token = token }); 
            }
            return Unauthorized("Sai tài khoản hoặc mật khẩu");
        }

        /// <summary> Đổi mật khẩu người dùng </summary>
        [HttpPost("change-password")]
                public IActionResult ChangePassword([FromBody] AuthRequest request) => Ok();

        /// <summary> Yêu cầu khôi phục mật khẩu qua Email </summary>
        [HttpPost("forgot-password")]
                public IActionResult ForgotPassword([FromBody] ForgotPasswordRequest request) => Ok();

        /// <summary> Đăng xuất và hủy bỏ Token </summary>
        [HttpPost("logout")]
                public IActionResult Logout() => Ok();
    }

    public class AuthRequest
    {
        public required string Email { get; set; }
        public required string Password { get; set; }
    }

    public class ForgotPasswordRequest
    {
        public required string Email { get; set; }
    }
}