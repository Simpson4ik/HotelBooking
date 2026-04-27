using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace HotelBooking.Hubs
{
    public class RoomHub : Hub
    {
        public async Task SendRoomStatusUpdate(int roomId, bool isAvailable)
        {
            await Clients.All.SendAsync("ReceiveRoomUpdate", roomId, isAvailable);
        }
    }
}