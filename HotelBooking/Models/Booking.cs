using System;
using System.ComponentModel.DataAnnotations;

namespace HotelBooking.Models
{
    public class Booking
    {
        public int BookingID { get; set; }

        [Required(ErrorMessage = "Введіть імя гостя")]
        public string GuestName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вкажіть дату заїзду")]
        public DateTime CheckInDate { get; set; }

        [Required(ErrorMessage = "Вкажіть дату виїзду")]
        public DateTime CheckOutDate { get; set; }

        [Required(ErrorMessage = "Оберіть номер для бронювання")]
        public int RoomID { get; set; }

        public Room? Room { get; set; }
    }
}