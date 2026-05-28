using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using QL_KCB.Application.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace QL_KCB.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string body, IEnumerable<string>? attachmentPaths = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(toEmail))
                {
                    _logger.LogWarning("Bỏ qua gửi email vì địa chỉ người nhận rỗng.");
                    return false;
                }

                string smtpHost = _configuration["SmtpSettings:Host"] ?? "";
                int smtpPort = int.TryParse(_configuration["SmtpSettings:Port"], out var port) ? port : 587;
                string smtpEmail = _configuration["SmtpSettings:Email"] ?? "";
                string smtpPassword = _configuration["SmtpSettings:Password"] ?? "";

                if (string.IsNullOrWhiteSpace(smtpHost) || string.IsNullOrWhiteSpace(smtpEmail))
                {
                    _logger.LogWarning("Chưa cấu hình SMTP, không thể gửi email.");
                    return false;
                }

                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress(smtpEmail, "Phòng Khám Đa Khoa");
                    mail.To.Add(toEmail.Trim());
                    mail.Subject = subject;
                    mail.Body = body;
                    mail.IsBodyHtml = true;

                    if (attachmentPaths != null)
                    {
                        foreach (string attachmentPath in attachmentPaths)
                        {
                            if (!string.IsNullOrWhiteSpace(attachmentPath) && File.Exists(attachmentPath))
                            {
                                mail.Attachments.Add(new Attachment(attachmentPath));
                            }
                        }
                    }

                    using (SmtpClient smtp = new SmtpClient(smtpHost, smtpPort))
                    {
                        smtp.UseDefaultCredentials = false;
                        smtp.Credentials = new NetworkCredential(smtpEmail, smtpPassword);
                        smtp.EnableSsl = true;
                        smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                        await smtp.SendMailAsync(mail);
                    }
                }
                _logger.LogInformation($"Gửi email thành công tới {toEmail.Trim()} - {subject}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Lỗi gửi email tới {toEmail}");
                return false;
            }
        }

        public async Task<bool> SendInvoiceEmailAsync(string toEmail, string patientName, string maHD, decimal tongTien, string pdfPath)
        {
            string subject = $"Hóa đơn điện tử - Mã hóa đơn: {maHD}";
            string body = $@"
                <div style='font-family: Arial, sans-serif; padding: 20px; color: #333;'>
                    <h2 style='color: #007bff; margin-top: 0;'>Hóa đơn thanh toán</h2>
                    <p>Xin chào <strong>{patientName}</strong>,</p>
                    <p>Phòng khám gửi bạn hóa đơn điện tử cho giao dịch <strong>{maHD}</strong>.</p>
                    <p>Tổng thanh toán: <strong style='color:#d9534f;'>{tongTien:N0} VNĐ</strong></p>
                    <p>Vui lòng xem file PDF đính kèm để biết chi tiết.</p>
                    <hr style='border-top: 1px solid #eee; margin: 20px 0;' />
                    <p style='font-size: 12px; color: #777;'>Email này được gửi tự động từ hệ thống Quản lý Phòng Khám.</p>
                </div>";

            return await SendEmailAsync(toEmail, subject, body, new[] { pdfPath });
        }
    }
}
