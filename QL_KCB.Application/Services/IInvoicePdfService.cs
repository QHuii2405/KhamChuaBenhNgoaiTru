using QL_KCB.Application.DTOs;
using System.Threading.Tasks;

namespace QL_KCB.Application.Services
{
    public interface IInvoicePdfService
    {
        Task<string> CreateInvoicePdfAsync(InvoicePdfDataDTO data);
    }
}
