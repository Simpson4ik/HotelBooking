using System.Linq;

namespace HotelBooking.Models
{
    public interface IHotelRepository
    {
        IQueryable<Room> Rooms { get; }
        IQueryable<Booking> Bookings { get; } 
        void SaveRoom(Room r);
        void CreateRoom(Room r);
        void DeleteRoom(Room r);

        void SaveBooking(Booking b);
        void CreateBooking(Booking b);
        void DeleteBooking(Booking b);
    }
}