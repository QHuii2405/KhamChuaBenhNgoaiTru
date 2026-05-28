using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace QL_KCB.Web.Hubs
{
    public class ClinicHub : Hub
    {
        // Hàm này để mốt Client thích thì gọi lên Server (ít dùng hơn)
        public async Task HelloServer(string message)
        {
            await Clients.All.SendAsync("nhanThongBaoTuServer", "Server đã nhận: " + message);
        }
    }
}
