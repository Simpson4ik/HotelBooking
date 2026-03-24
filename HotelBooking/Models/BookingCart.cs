using System.Collections.Generic;
using System.Linq;

namespace HotelBooking.Models
{
    public class BookingCart
    {
        public List<CartLine> Lines { get; set; } = new List<CartLine>();

        public virtual void AddItem(Room room, int quantity)
        {
            CartLine? line = Lines.Where(r => r.Room.RoomID == room.RoomID).FirstOrDefault();

            if (line == null)
            {
                Lines.Add(new CartLine { Room = room, Quantity = quantity });
            }
            else
            {
                line.Quantity += quantity;
            }
        }

        public virtual void RemoveLine(Room room) => Lines.RemoveAll(l => l.Room.RoomID == room.RoomID);

        public decimal ComputeTotalValue() => Lines.Sum(e => e.Room.PricePerNight * e.Quantity);

        public virtual void Clear() => Lines.Clear();
    }

    public class CartLine
    {
        public int CartLineID { get; set; }
        public Room Room { get; set; } = new();
        public int Quantity { get; set; } 
    }
}