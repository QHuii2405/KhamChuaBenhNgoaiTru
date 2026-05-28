using System.Collections.Generic;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services
{
    public interface IEmailService
    {
        Task<bool> SendEmailAsync(string toEmail, string subject, string body, IEnumerable<string>? attachmentPaths = null);
        Task<bool> SendInvoiceEmailAsync(string toEmail, string patientName, string maHD, decimal tongTien, string pdfPath);
    }
}
