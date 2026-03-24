using Microsoft.AspNetCore.Mvc;
using HotelBooking.Models;
using HotelBooking.Infrastructure;
using HotelBooking.ViewModels;
using System.Linq;

namespace HotelBooking.Controllers
{
    public class CartController : Controller
    {
        private IHotelRepository repository;

        public CartController(IHotelRepository repo)
        {
            repository = repo;
        }

        public IActionResult Index(string returnUrl)
        {
            var cart = HttpContext.Session.GetJson<BookingCart>("cart") ?? new BookingCart();
            return View(new CartIndexViewModel { Cart = cart, ReturnUrl = returnUrl });
        }

        [HttpPost]
        public IActionResult AddToCart(int roomId, string returnUrl)
        {
            Room? room = repository.Rooms.FirstOrDefault(r => r.RoomID == roomId);
            if (room != null)
            {
                var cart = HttpContext.Session.GetJson<BookingCart>("cart") ?? new BookingCart();
                cart.AddItem(room, 1);
                HttpContext.Session.SetJson("cart", cart); 
            }
            return RedirectToAction("Index", new { returnUrl });
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int roomId, string returnUrl)
        {
            Room? room = repository.Rooms.FirstOrDefault(r => r.RoomID == roomId);
            if (room != null)
            {
                var cart = HttpContext.Session.GetJson<BookingCart>("cart") ?? new BookingCart();
                cart.RemoveLine(room);
                HttpContext.Session.SetJson("cart", cart);
            }
            return RedirectToAction("Index", new { returnUrl });
        }
    }
}