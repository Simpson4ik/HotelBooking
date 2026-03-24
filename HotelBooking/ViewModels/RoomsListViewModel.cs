using System.Collections.Generic;
using HotelBooking.Models;

namespace HotelBooking.ViewModels
{
    public class RoomsListViewModel
    {
        public IEnumerable<Room> Rooms { get; set; } = Enumerable.Empty<Room>();
        public PagingInfo PagingInfo { get; set; } = new();
        public string? CurrentCategory { get; set; }
    }
}