using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using QL_KCB.Application.DTOs;
using QL_KCB.Application.Services.BenhNhanPortal;
using QL_KCB.Web.Payments;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace QL_KCB.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ThanhToanOnlineApiController : ControllerBase
    {
        private readonly IBenhNhanPortalService _portalService;
        private readonly IConfiguration _configuration;

        public ThanhToanOnlineApiController(IBenhNhanPortalService portalService, IConfiguration configuration)
        {
            _portalService = portalService;
            _configuration = configuration;
        }

        [Authorize(Roles = "Patient")]
        [HttpPost("vnpay-url")]
        public async Task<IActionResult> TaoUrlVnPay([FromBody] TaoThanhToanOnlineDTO request)
        {
            var maBN = GetCurrentMaBN();
            if (maBN == null) return Forbid();

            var hoaDon = await _portalService.GetHoaDonChoThanhToanAsync(maBN, request.MaHD);
            if (hoaDon == null)
            {
                return BadRequest(new TaoThanhToanOnlineResultDTO { Success = false, Message = "Hóa đơn không hợp lệ hoặc đã thanh toán." });
            }

            var baseUrl = _configuration["Payment:VnPay:Url"];
            var tmnCode = _configuration["Payment:VnPay:TmnCode"];
            var hashSecret = _configuration["Payment:VnPay:HashSecret"];
            if (string.IsNullOrWhiteSpace(baseUrl) || string.IsNullOrWhiteSpace(tmnCode) || string.IsNullOrWhiteSpace(hashSecret))
            {
                return BadRequest(new TaoThanhToanOnlineResultDTO { Success = false, Message = "Chưa cấu hình VNPAY trong appsettings." });
            }

            var returnUrl = !string.IsNullOrWhiteSpace(request.ReturnUrl)
                ? request.ReturnUrl
                : _configuration["Payment:VnPay:ReturnUrl"] ?? $"{Request.Scheme}://{Request.Host}/api/ThanhToanOnlineApi/vnpay-return";
            var orderCode = $"{hoaDon.MaHD}_{DateTime.Now.Ticks}";
            var amount = ((long)(hoaDon.TongTienBenhNhanTra * 100)).ToString();

            var vnpay = new VnPayLibrary();
            vnpay.AddRequestData("vnp_Version", VnPayLibrary.Version);
            vnpay.AddRequestData("vnp_Command", "pay");
            vnpay.AddRequestData("vnp_TmnCode", tmnCode);
            vnpay.AddRequestData("vnp_Amount", amount);
            vnpay.AddRequestData("vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss"));
            vnpay.AddRequestData("vnp_CurrCode", "VND");
            vnpay.AddRequestData("vnp_IpAddr", GetClientIp());
            vnpay.AddRequestData("vnp_Locale", "vn");
            vnpay.AddRequestData("vnp_OrderInfo", $"ThanhToanHoaDon_{hoaDon.MaHD}");
            vnpay.AddRequestData("vnp_OrderType", "other");
            vnpay.AddRequestData("vnp_ReturnUrl", returnUrl);
            vnpay.AddRequestData("vnp_TxnRef", orderCode);

            return Ok(new TaoThanhToanOnlineResultDTO
            {
                Success = true,
                Message = "Tạo URL thanh toán thành công.",
                PaymentUrl = vnpay.CreateRequestUrl(baseUrl, hashSecret),
                Provider = "VNPAY",
                OrderCode = orderCode
            });
        }

        [HttpGet("vnpay-return")]
        public async Task<IActionResult> VnPayReturn()
        {
            var hashSecret = _configuration["Payment:VnPay:HashSecret"];
            if (string.IsNullOrWhiteSpace(hashSecret))
            {
                return BadRequest("Chưa cấu hình VNPAY.");
            }

            var vnpay = new VnPayLibrary();
            foreach (var item in Request.Query)
            {
                if (item.Key.StartsWith("vnp_", StringComparison.OrdinalIgnoreCase))
                {
                    vnpay.AddResponseData(item.Key, item.Value.ToString());
                }
            }

            var secureHash = Request.Query["vnp_SecureHash"].ToString();
            if (!vnpay.ValidateSignature(secureHash, hashSecret))
            {
                return BadRequest("Sai chữ ký xác thực VNPAY.");
            }

            var txnRef = vnpay.GetResponseData("vnp_TxnRef");
            var responseCode = vnpay.GetResponseData("vnp_ResponseCode");
            var maHDText = txnRef.Split('_').FirstOrDefault();
            if (!int.TryParse(maHDText, out var maHD))
            {
                return BadRequest("Mã hóa đơn không hợp lệ.");
            }

            if (responseCode == "00")
            {
                var maBN = await _portalService.GetMaBenhNhanTheoHoaDonAsync(maHD);
                if (maBN == null)
                {
                    return NotFound("Không tìm thấy hóa đơn.");
                }

                var result = await _portalService.XacNhanThanhToanOnlineAsync(maBN, maHD, "VNPAY");
                return Content(result.Success ? $"Thanh toán thành công hóa đơn #{maHD}." : result.Message, "text/plain; charset=utf-8");
            }

            return Content($"Giao dịch không thành công. Mã phản hồi VNPAY: {responseCode}", "text/plain; charset=utf-8");
        }

        [Authorize(Roles = "Patient")]
        [HttpPost("mock-success/{maHD:int}")]
        public async Task<IActionResult> MockSuccess(int maHD)
        {
            var maBN = GetCurrentMaBN();
            if (maBN == null) return Forbid();

            var result = await _portalService.XacNhanThanhToanOnlineAsync(maBN, maHD, "Thẻ");
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [Authorize(Roles = "Patient")]
        [HttpPost("payos-qr")]
        public async Task<IActionResult> TaoQRPayOS([FromBody] TaoThanhToanOnlineDTO request)
        {
            var maBN = GetCurrentMaBN();
            if (maBN == null) return Forbid();

            var hoaDon = await _portalService.GetHoaDonChoThanhToanAsync(maBN, request.MaHD);
            if (hoaDon == null)
            {
                return BadRequest(new TaoThanhToanOnlineResultDTO { Success = false, Message = "Hóa đơn không hợp lệ hoặc đã thanh toán." });
            }

            var clientId = _configuration["PayOS:ClientId"];
            var apiKey = _configuration["PayOS:ApiKey"];
            var checksumKey = _configuration["PayOS:ChecksumKey"];
            if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(apiKey) || string.IsNullOrWhiteSpace(checksumKey))
            {
                return BadRequest(new TaoThanhToanOnlineResultDTO { Success = false, Message = "Chưa cấu hình PayOS trong appsettings." });
            }

            try
            {
                int tongTienInt = (int)hoaDon.TongTienBenhNhanTra;
                long orderCode = long.Parse($"{request.MaHD}{DateTime.Now:HHmmss}");
                string returnUrl = request.ReturnUrl ?? $"{Request.Scheme}://{Request.Host}/";
                string cancelUrl = returnUrl;
                string description = $"Thanh toan HD {request.MaHD}";

                string signatureData = $"amount={tongTienInt}&cancelUrl={cancelUrl}&description={description}&orderCode={orderCode}&returnUrl={returnUrl}";
                string signature = "";
                using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(checksumKey)))
                {
                    byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(signatureData));
                    signature = BitConverter.ToString(hash).Replace("-", "").ToLower();
                }

                var requestData = new
                {
                    orderCode = orderCode,
                    amount = tongTienInt,
                    description = description,
                    items = new[] { new { name = "Phi tien ich dat lich", quantity = 1, price = tongTienInt } },
                    returnUrl = returnUrl,
                    cancelUrl = cancelUrl,
                    signature = signature
                };

                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(10);
                    client.DefaultRequestHeaders.Add("x-client-id", clientId);
                    client.DefaultRequestHeaders.Add("x-api-key", apiKey);

                    string jsonBody = JsonSerializer.Serialize(requestData);
                    var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                    var response = await client.PostAsync("https://api-merchant.payos.vn/v2/payment-requests", content);
                    string responseString = await response.Content.ReadAsStringAsync();

                    var resJson = JsonNode.Parse(responseString);
                    if (resJson?["code"]?.ToString() == "00")
                    {
                        return Ok(new TaoThanhToanOnlineResultDTO
                        {
                            Success = true,
                            Message = "Tạo mã QR thành công.",
                            PaymentUrl = resJson["data"]?["qrCode"]?.ToString(),
                            OrderCode = orderCode.ToString(),
                            Provider = "PAYOS"
                        });
                    }
                    return BadRequest(new TaoThanhToanOnlineResultDTO { Success = false, Message = resJson?["desc"]?.ToString() ?? "Lỗi từ PayOS" });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new TaoThanhToanOnlineResultDTO { Success = false, Message = "Lỗi khi tạo mã QR: " + ex.Message });
            }
        }

        private string? GetCurrentMaBN()
        {
            var maBN = User.FindFirstValue("maBN");
            return string.IsNullOrWhiteSpace(maBN) ? null : maBN;
        }

        private string GetClientIp()
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.MapToIPv4().ToString();
            return string.IsNullOrWhiteSpace(ip) ? "127.0.0.1" : ip;
        }
    }
}
