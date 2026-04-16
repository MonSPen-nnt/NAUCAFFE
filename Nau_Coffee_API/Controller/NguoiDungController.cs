using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nau_Coffee_API.Models;
using Nau_Coffee_API.Services;
using System.Security.Claims;

namespace Nau_Coffee_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NguoiDungController : ControllerBase
    {
        private readonly CoffeeAppDb6Context _context;
        private readonly EmailService _emailService;

        private static readonly Dictionary<string, (string otp, DateTime expires)> otpStore = new();

        public NguoiDungController(CoffeeAppDb6Context context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        [HttpPost("dangky")]
        public async Task<IActionResult> DangKy([FromBody] NguoiDung user)
        {
            if (await _context.NguoiDungs.AnyAsync(u => u.Email == user.Email))
                return BadRequest("Email đã được sử dụng.");

            _context.NguoiDungs.Add(user);
            await _context.SaveChangesAsync();
            return Ok("Đăng ký thành công.");
        }

        [HttpPost("dangnhap")]
        public async Task<IActionResult> DangNhap([FromBody] DangNhapDTO dto)
        {
            var user = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.Email == dto.Email && u.MatKhau == dto.MatKhau);
            if (user == null)
                return Unauthorized("Sai email hoặc mật khẩu.");

            var otp = new Random().Next(1000, 9999).ToString();
            var options = new List<string>
            {
                otp,
                new Random().Next(1000, 9999).ToString(),
                new Random().Next(1000, 9999).ToString(),
                new Random().Next(1000, 9999).ToString()
            };
            options = options.OrderBy(x => Guid.NewGuid()).ToList();

            otpStore[dto.Email] = (otp, DateTime.UtcNow.AddMinutes(5));
            await _emailService.SendEmailAsync(dto.Email, "Xác thực đăng nhập", $"Mã xác thực đăng nhập của bạn là: {otp}");

            return Ok(new
            {
                message = "Mã xác thực đã được gửi qua email.",
                email = dto.Email,
                vaiTro = user.VaiTro,
                otpOptions = options
            });

        }

        [HttpPost("xac-thuc-dang-nhap")]
        public async Task<IActionResult> XacThucDangNhap([FromBody] XacThucDangNhapDto dto)
        {
            if (!otpStore.TryGetValue(dto.Email, out var data))
                return BadRequest("Không có mã xác thực.");

            if (DateTime.UtcNow > data.expires)
                return BadRequest("Mã xác thực đã hết hạn.");

            if (dto.SelectedOtp != data.otp)
                return Unauthorized("Mã xác thực không đúng.");

            var user = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null)
                return NotFound("Người dùng không tồn tại.");

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.Email ?? ""),
        new Claim(ClaimTypes.Role, user.VaiTro ?? "user")
    };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
            otpStore.Remove(dto.Email);

            return Ok(new
            {
                message = "Đăng nhập thành công.",
                id = user.Id,
                hoTen = user.HoTen,
                email = user.Email,
                soDienThoai = user.SoDienThoai, // ✅ dòng này quan trọng
                vaiTro = user.VaiTro,
                anhDaiDien = string.IsNullOrEmpty(user.HinhAnh)
        ? null
        : $"{Request.Scheme}://{Request.Host}{user.HinhAnh}" // hoặc để nguyên nếu đã là full URL
            });
        }
        [HttpPost("dangxuat")]
        public IActionResult DangXuat()
        {
            // Không cần làm gì nếu dùng JWT
            return Ok(new { message = "Đăng xuất thành công (client tự xóa token)." });
        }



        [HttpGet("admin-only")]
        [Authorize(Roles = "admin")]
        public IActionResult AdminOnly() => Ok("Chào Admin!");

        [HttpGet("user-only")]
        [Authorize(Roles = "user")]
        public IActionResult UserOnly() => Ok("Chào người dùng!");

        [HttpPost("quen-mat-khau")]
        public async Task<IActionResult> QuenMatKhau([FromBody] QuenMatKhauDto dto)
        {
            var user = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null)
                return NotFound("Không tìm thấy người dùng với email này.");

            var otp = new Random().Next(100000, 999999).ToString();
            otpStore[dto.Email] = (otp, DateTime.UtcNow.AddMinutes(5));
            await _emailService.SendEmailAsync(dto.Email, "OTP khôi phục mật khẩu", $"Mã OTP của bạn là: {otp}");
            return Ok("Đã gửi mã OTP đến email.");
        }

        [HttpPost("xac-thuc-otp-email")]
        public IActionResult XacThucOTPEmail([FromBody] XacNhanOTPEmailDto dto)
        {
            if (!otpStore.TryGetValue(dto.Email, out var data))
                return BadRequest("Không tìm thấy mã OTP.");
            if (DateTime.UtcNow > data.expires)
                return BadRequest("Mã OTP đã hết hạn.");
            if (dto.OTP != data.otp)
                return BadRequest("Mã OTP không chính xác.");

            return Ok("Xác thực OTP thành công.");
        }

        [HttpPost("dat-lai-mat-khau-email")]
        public async Task<IActionResult> DatLaiMatKhauEmail([FromBody] DatLaiMatKhauEmailDto dto)
        {
            var user = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null)
                return NotFound("Không tìm thấy người dùng.");

            user.MatKhau = dto.MatKhauMoi;
            await _context.SaveChangesAsync();

            otpStore.Remove(dto.Email);
            return Ok("Đặt lại mật khẩu thành công.");
        }
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.NguoiDungs
                .Select(u => new
                {
                    u.Id,
                    u.HoTen,
                    u.Email,
                    u.SoDienThoai,
                    u.VaiTro,
                    u.MatKhau
                })
                .ToListAsync();

            return Ok(users);
        }
        [HttpGet("nguoi-dung/{id}")]
        [Authorize] // Tùy bạn, nếu không cần bảo vệ thì có thể bỏ
        public async Task<IActionResult> GetNguoiDungTheoId(int id)
        {
            var user = await _context.NguoiDungs
                .Where(u => u.Id == id)
                .Select(u => new
                {
                    u.Id,
                    u.HoTen,
                    u.Email,
                    u.SoDienThoai,
                    u.VaiTro,
                    AnhDaiDien = u.HinhAnh,

                    u.NgayTao
                })
                .FirstOrDefaultAsync();

            if (user == null)
                return NotFound("Không tìm thấy người dùng.");

            return Ok(user);
        }
        [HttpPut("cap-nhat-thong-tin-public")]
        public async Task<IActionResult> CapNhatThongTinPublic(
       [FromBody] CapNhatThongTinDto dto)
        {
            var user = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null) return NotFound("Không tìm thấy người dùng.");

            // Ví dụ: xác nhận mật khẩu cũ cho chắc
            if (user.MatKhau != dto.MatKhauCu)
                return Unauthorized("Mật khẩu không đúng.");

            user.HoTen = dto.HoTen?.Trim();
            user.SoDienThoai = dto.SoDienThoai?.Trim();
            if (!string.IsNullOrWhiteSpace(dto.AnhDaiDien))
            {
                user.HinhAnh = dto.AnhDaiDien.Trim();
            }
            await _context.SaveChangesAsync();
            return Ok("Cập nhật thành công (public).");
        }

        [HttpPut("doi-mat-khau-public")]
        public async Task<IActionResult> DoiMatKhauPublic([FromBody] DoiMatKhauPublicDto dto)
        {
            var user = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null)
                return NotFound("Không tìm thấy người dùng.");

            if (user.MatKhau != dto.MatKhauCu)          // xác minh mật khẩu cũ
                return Unauthorized("Mật khẩu cũ không đúng.");

            if (dto.MatKhauMoi.Length < 6)
                return BadRequest("Mật khẩu mới phải ≥ 6 ký tự.");

            user.MatKhau = dto.MatKhauMoi.Trim();
            await _context.SaveChangesAsync();

            return Ok("Đổi mật khẩu thành công.");
        }
        [HttpPost("upload-avatar")]
        public async Task<IActionResult> UploadAvatar([FromForm] UploadAvatarDto dto)
        {
            if (dto.File == null || dto.File.Length == 0)
                return BadRequest(new { message = "Vui lòng chọn ảnh." });

            // Kiểm tra định dạng hợp lệ
            var ext = Path.GetExtension(dto.File.FileName).ToLower();
            var allowedExts = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };
            if (!allowedExts.Contains(ext))
                return BadRequest(new { message = "Định dạng ảnh không hợp lệ." });

            // Tạo tên file ngẫu nhiên
            var fileName = $"{Guid.NewGuid()}{ext}";
            var folder = Path.Combine("wwwroot", "avatars");
            Directory.CreateDirectory(folder); // Tạo thư mục nếu chưa có

            var filePath = Path.Combine(folder, fileName);
            await using var stream = System.IO.File.Create(filePath);
            await dto.File.CopyToAsync(stream);

            // Tìm user
            var user = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null)
                return NotFound(new { message = "Không tìm thấy người dùng." });

            // Cập nhật ảnh đại diện trong DB
            var relativeUrl = $"/avatars/{fileName}";
            var fullUrl = $"{Request.Scheme}://{Request.Host}{relativeUrl}"; // ✅ Trả URL đầy đủ

            user.HinhAnh = relativeUrl; // Lưu URL tương đối vào DB
            await _context.SaveChangesAsync();

            // Trả dữ liệu cho client (Flutter)
            return Ok(new
            {
                message = "Upload thành công",
                user = new
                {
                    user.Id,
                    user.HoTen,
                    user.Email,
                    user.SoDienThoai,
                    user.VaiTro,
                    anhDaiDien = fullUrl  // ✅ Trả về URL đầy đủ
                }
            });
        }




        public class UploadAvatarDto
        {
            public IFormFile File { get; set; } = null!;
            public string Email { get; set; } = string.Empty;
        }

        public class DangNhapDTO
        {
            public string Email { get; set; } = null!;
            public string MatKhau { get; set; } = null!;
        }

        public class QuenMatKhauDto
        {
            public string Email { get; set; } = null!;
        }

        public class XacNhanOTPEmailDto
        {
            public string OTP { get; set; } = null!;
            public string Email { get; set; } = null!;
        }

        public class DatLaiMatKhauEmailDto
        {
            public string Email { get; set; } = null!;
            public string MatKhauMoi { get; set; } = null!;
        }

        public class XacThucDangNhapDto
        {
            public string Email { get; set; } = null!;
            public string SelectedOtp { get; set; } = null!;
        }
        public class CapNhatThongTinDto
        {
            public string? AnhDaiDien { get; set; }
            public string HoTen { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string SoDienThoai { get; set; } = string.Empty;
            public string MatKhauCu { get; set; } = string.Empty;
        }
        public class DoiMatKhauDto
        {
            public string MatKhauCu { get; set; } = null!;
            public string MatKhauMoi { get; set; } = null!;
        }
        public class DoiMatKhauPublicDto
        {
            public string Email { get; set; } = string.Empty;
            public string MatKhauCu { get; set; } = string.Empty;
            public string MatKhauMoi { get; set; } = string.Empty;
        }
        

    }
}
