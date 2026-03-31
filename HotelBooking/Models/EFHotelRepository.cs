using System.Linq;

namespace HotelBooking.Models
{
    public class EFHotelRepository : IHotelRepository
    {
        private HotelDbContext context;

        public EFHotelRepository(HotelDbContext ctx)
        {
            context = ctx;
        }

        public IQueryable<Room> Rooms => context.Rooms;
        public IQueryable<Booking> Bookings => context.Bookings;

        public void CreateRoom(Room r)
        {
            context.Add(r);
            context.SaveChanges();
        }

        public void DeleteRoom(Room r)
        {
            context.Remove(r);
            context.SaveChanges();
        }

        public void SaveRoom(Room r)
        {
            context.SaveChanges();
        }

        public void CreateBooking(Booking b)
        {
            context.Add(b);
            context.SaveChanges();
        }

        public void DeleteBooking(Booking b)
        {
            context.Remove(b);
            context.SaveChanges();
        }

        public void SaveBooking(Booking b)
        {
            context.SaveChanges();
        }
    }
}