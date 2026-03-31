using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBooking.Models
{
    public class Room
    {
        public int RoomID { get; set; }

        [Required(ErrorMessage = "Введіть назву номера")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вкажіть категорію номера")]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Додайте опис номера")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вкажіть ціну за ніч")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Ціна повинна бути більшою за нуль")]
        [Column(TypeName = "decimal(8, 2)")]
        public decimal PricePerNight { get; set; }

        public ICollection<Booking>? Bookings { get; set; }
    }
}