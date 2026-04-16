using System.Net.Http.Headers;
using System.Text.Json;
using System.Text;
using System.Linq;

namespace Nau_Coffee_API.Services
{
    public class PayPalService
    {
        private readonly IConfiguration _config;
        private readonly HttpClient _client;

        public PayPalService(IConfiguration config)
        {
            _config = config;
            _client = new HttpClient();
        }

        private async Task<string> GetAccessTokenAsync()
        {
            var clientId = _config["PayPal:ClientId"];
            var secret = _config["PayPal:Secret"];

            if (string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(secret))
                throw new Exception("⚠️ PayPal ClientId hoặc Secret bị thiếu trong appsettings.json");

            var base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{clientId}:{secret}"));

            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", base64);

            var body = new StringContent("grant_type=client_credentials", Encoding.UTF8, "application/x-www-form-urlencoded");
            var res = await _client.PostAsync("https://api-m.sandbox.paypal.com/v1/oauth2/token", body);
            var json = await res.Content.ReadAsStringAsync();

            Console.WriteLine("🟢 PayPal AccessToken Response: " + json);

            var jsonObj = JsonDocument.Parse(json).RootElement;

            if (!jsonObj.TryGetProperty("access_token", out var tokenElement))
                throw new Exception("❌ Không tìm thấy access_token trong phản hồi PayPal: " + json);

            return tokenElement.GetString();
        }

        public async Task<string?> CreateOrderAsync(decimal amount, string returnUrl, string cancelUrl)
        {
            var token = await GetAccessTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var data = new
            {
                intent = "CAPTURE",
                purchase_units = new[]
                {
                    new
                    {
                        amount = new
                        {
                            currency_code = "USD",
                            value = amount.ToString("F2")
                        }
                    }
                },
                application_context = new
                {
                    return_url = returnUrl,
                    cancel_url = cancelUrl
                }
            };

            var content = new StringContent(JsonSerializer.Serialize(data), Encoding.UTF8, "application/json");
            var response = await _client.PostAsync("https://api-m.sandbox.paypal.com/v2/checkout/orders", content);
            var resJson = await response.Content.ReadAsStringAsync();

            Console.WriteLine("🟢 PayPal Order Response: " + resJson);

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine("❌ Tạo đơn hàng PayPal thất bại: " + response.StatusCode);
                return null;
            }

            var jsonObj = JsonDocument.Parse(resJson).RootElement;

            var linkElement = jsonObj.GetProperty("links")
                .EnumerateArray()
                .FirstOrDefault(x => x.GetProperty("rel").GetString() == "approve");

            if (linkElement.ValueKind == JsonValueKind.Undefined)
            {
                Console.WriteLine("❌ Không tìm thấy approval URL trong phản hồi");
                return null;
            }

            return linkElement.GetProperty("href").GetString();
        }

        public async Task<bool> CaptureOrderAsync(string token)
        {
            var accessToken = await GetAccessTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var response = await _client.PostAsync($"https://api-m.sandbox.paypal.com/v2/checkout/orders/{token}/capture", null);
            var resJson = await response.Content.ReadAsStringAsync();

            Console.WriteLine("🟢 PayPal Capture Response: " + resJson);

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine("❌ Capture thất bại: " + response.StatusCode);
                return false;
            }

            var jsonObj = JsonDocument.Parse(resJson).RootElement;
            var status = jsonObj.GetProperty("status").GetString();

            return status == "COMPLETED";
        }
    }
}
