using Microsoft.AspNetCore.Mvc;
using Nau_Coffee_API.Dtos;
using Nau_Coffee_API.Services;

namespace Nau_Coffee_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DonHangController : ControllerBase
    {
        private readonly DonHangService _donHangService;

        public DonHangController(DonHangService donHangService)
        {
            _donHangService = donHangService;
        }

        [HttpPost("Checkout")]
        public async Task<IActionResult> Checkout([FromBody] DonHangCheckoutDTO dto)
        {
            var success = await _donHangService.CheckoutDonHangAsync(dto);
            if (success)
                return Ok(new { message = "Đặt hàng thành công" });

            return BadRequest(new { message = "Giỏ hàng trống hoặc lỗi xử lý" });
        }
        [HttpGet("user/{nguoiDungId}")]
        public async Task<IActionResult> GetDonHangsByNguoiDung(int nguoiDungId)
        {
            var result = await _donHangService.GetDonHangsByNguoiDungAsync(nguoiDungId);
            return Ok(result);
        }

    }
}   
//    [Route("api/[controller]")]
//    [ApiController]
//    public class PaymentController : ControllerBase
//    {
//        private readonly PayPalService _paypalService;

//        public PaymentController(PayPalService paypalService)
//        {
//            _paypalService = paypalService;
//        }

//        [HttpPost("create-paypal-order")]
//        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDTO dto)
//        {
//            var approvalUrl = await _paypalService.CreateOrderAsync(dto.Amount, dto.ReturnUrl, dto.CancelUrl);

//            if (approvalUrl == null)
//                return BadRequest(new { message = "Không thể tạo đơn hàng" });

//            return Ok(new { url = approvalUrl });
//        }
//        [HttpGet("paypal-success")]
//        public async Task<IActionResult> PaypalSuccess([FromQuery] string token, [FromQuery] string returnUrl, [FromQuery] string cancelUrl)
//        {
//            var success = await _paypalService.CaptureOrderAsync(token);

//            if (success)
//                return Redirect(returnUrl);  // redirect về Flutter/web app của bạn sau khi thanh toán thành công
//            else
//                return Redirect(cancelUrl);  // redirect về trang thất bại
//        }

//        [HttpPost("capture-paypal-order")]
//        public async Task<IActionResult> CaptureOrder([FromBody] CaptureOrderDTO dto)
//        {
//            var success = await _paypalService.CaptureOrderAsync(dto.Token);
//            if (success)
//                return Ok(new { message = "Thanh toán thành công" });
//            else
//                return BadRequest(new { message = "Thanh toán thất bại" });
//        }

//    }

//}
//public class CaptureOrderDTO
//{
//    public string Token { get; set; }
//}

//public class CreateOrderDTO
//    {
//        public decimal Amount { get; set; }
//        public string ReturnUrl { get; set; }
//        public string CancelUrl { get; set; }
//    }

