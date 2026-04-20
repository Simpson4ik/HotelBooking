using HotelBooking.Data;

namespace HotelBooking.ViewModels
{
    public class CartIndexViewModel
    {
        public BookingCart Cart { get; set; } = new BookingCart();
        public string ReturnUrl { get; set; } = "/";
    }
}