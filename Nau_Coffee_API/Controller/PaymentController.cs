using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nau_Coffee_API.Dtos;
using Nau_Coffee_API.Services;

namespace Nau_Coffee_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly PayPalService _paypalService;
        private readonly DonHangService _donHangService;

        public PaymentController(PayPalService paypalService, DonHangService donHangService)
        {
            _paypalService = paypalService;
            _donHangService = donHangService;
        }

        // 👉 Gọi từ Flutter/web để tạo đơn hàng và lấy URL thanh toán
        [HttpPost("create-paypal-order")]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDTO dto)
        {
            var approvalUrl = await _paypalService.CreateOrderAsync(dto.Amount, dto.ReturnUrl, dto.CancelUrl);
            if (approvalUrl == null)
                return BadRequest(new { message = "Không thể tạo đơn hàng" });

            return Ok(new { url = approvalUrl });
        }

        // ✅ Sửa lại: PayPal redirect về -> Frontend gọi lại POST này để lưu đơn hàng
        [HttpPost("paypal-success")]
        public async Task<IActionResult> PaypalSuccess([FromBody] PaypalSuccessDTO dto)
        {
            var success = await _paypalService.CaptureOrderAsync(dto.Token);

            if (success)
            {
                var donHangDto = new DonHangCheckoutDTO
                {
                    NguoiDungId = dto.UserId,
                    DiaChiGiaoHang = dto.Address,
                    GhiChu = dto.Note,
                    PhuongThucThanhToan = dto.PaymentMethod
                };

                var checkout = await _donHangService.CheckoutDonHangAsync(donHangDto);

                if (checkout)
                    return Ok(new { message = "✅ Thanh toán và lưu đơn hàng thành công" });
                else
                    return BadRequest(new { message = "❌ Thanh toán thành công nhưng lưu đơn hàng thất bại" });
            }
            else
            {
                return BadRequest(new { message = "❌ Thanh toán thất bại" });
            }
        }

        // 👉 Nếu muốn capture thủ công (ít dùng)
        [HttpPost("capture-paypal-order")]
        public async Task<IActionResult> CaptureOrder([FromBody] CaptureOrderDTO dto)
        {
            var success = await _paypalService.CaptureOrderAsync(dto.Token);
            if (success)
                return Ok(new { message = "Thanh toán thành công" });
            else
                return BadRequest(new { message = "Thanh toán thất bại" });
        }

        // 👉 Giao diện đơn giản để test
        [HttpGet("success")]
        public IActionResult PaymentSuccess()
        {
            return Content("✅ Thanh toán thành công!", "text/html");
        }

        [HttpGet("fail")]
        public IActionResult PaymentFail()
        {
            return Content("❌ Thanh toán thất bại!", "text/html");
        }
    }

    // DTOs
    public class CaptureOrderDTO
    {
        public string Token { get; set; }
    }

    public class CreateOrderDTO
    {
        public decimal Amount { get; set; }
        public string ReturnUrl { get; set; }
        public string CancelUrl { get; set; }
    }

    public class PaypalSuccessDTO
    {
        public string Token { get; set; }
        public int UserId { get; set; }
        public string Address { get; set; }
        public string Note { get; set; }
        public string PaymentMethod { get; set; }
    }
}
