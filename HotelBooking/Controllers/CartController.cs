using Microsoft.AspNetCore.Mvc;
using HotelBooking.Data;
using HotelBooking.Infrastructure;
using HotelBooking.ViewModels;
using System.Linq;
using Microsoft.AspNetCore.SignalR;
using HotelBooking.Hubs;
using System.Threading.Tasks;

namespace HotelBooking.Controllers
{
    public class CartController : Controller
    {
        private IHotelRepository repository;
        private readonly IHubContext<RoomHub> _hubContext;

        public CartController(IHotelRepository repo, IHubContext<RoomHub> hubContext)
        {
            repository = repo;
            _hubContext = hubContext;
        }

        public IActionResult Index(string returnUrl)
        {
            var cart = HttpContext.Session.GetJson<BookingCart>("cart") ?? new BookingCart();
            return View(new CartIndexViewModel { Cart = cart, ReturnUrl = returnUrl });
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int roomId, string returnUrl)
        {
            Room? room = repository.Rooms.FirstOrDefault(r => r.RoomID == roomId);
            if (room != null)
            {
                var cart = HttpContext.Session.GetJson<BookingCart>("cart") ?? new BookingCart();
                cart.AddItem(room, 1);
                HttpContext.Session.SetJson("cart", cart);
                await _hubContext.Clients.All.SendAsync("ReceiveRoomUpdate", roomId, false);
            }
            return RedirectToAction("Index", new { returnUrl });
        }

        [HttpPost]
        public async Task<IActionResult> RemoveFromCart(int roomId, string returnUrl)
        {
            Room? room = repository.Rooms.FirstOrDefault(r => r.RoomID == roomId);
            if (room != null)
            {
                var cart = HttpContext.Session.GetJson<BookingCart>("cart") ?? new BookingCart();
                cart.RemoveLine(room);
                HttpContext.Session.SetJson("cart", cart);
                await _hubContext.Clients.All.SendAsync("ReceiveRoomUpdate", roomId, true);
            }
            return RedirectToAction("Index", new { returnUrl });
        }
    }
}