namespace HotelBooking.Models
{
    public class EFHotelRepository : IHotelRepository
    {
        private readonly HotelDbContext _context;

        public EFHotelRepository(HotelDbContext context)
        {
            _context = context;
        }

        public IQueryable<Room> Rooms => _context.Rooms;
    }
}