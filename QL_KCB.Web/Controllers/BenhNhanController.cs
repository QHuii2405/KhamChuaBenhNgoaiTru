using Microsoft.AspNetCore.Mvc;
using QL_KCB.Application.Services;
using System.Threading.Tasks;

namespace QL_KCB.Web.Controllers
{
    public class BenhNhanController : Controller
    {
        private readonly IBenhNhanService _benhNhanService;

        public BenhNhanController(IBenhNhanService benhNhanService)
        {
            _benhNhanService = benhNhanService;
        }

        public async Task<IActionResult> Index()
        {
            var danhSach = await _benhNhanService.GetAllBenhNhanAsync();
            return View(danhSach);
        }
    }
}
