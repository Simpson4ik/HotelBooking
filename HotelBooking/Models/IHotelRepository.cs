namespace HotelBooking.Models
{
    public interface IHotelRepository
    {
        IQueryable<Room> Rooms { get; }
    }
}