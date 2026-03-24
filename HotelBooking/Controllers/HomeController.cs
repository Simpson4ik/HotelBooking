using Microsoft.AspNetCore.Mvc;
using HotelBooking.Models;
using HotelBooking.ViewModels;
using System.Linq;

namespace HotelBooking.Controllers
{
    public class HomeController : Controller
    {
        private IHotelRepository repository;
        public int PageSize = 2; 

        public HomeController(IHotelRepository repo)
        {
            repository = repo;
        }

        public IActionResult Index(string? category, int roomPage = 1)
            => View(new RoomsListViewModel
            {
                Rooms = repository.Rooms
                    .Where(r => category == null || r.Category == category)
                    .OrderBy(r => r.RoomID)
                    .Skip((roomPage - 1) * PageSize)
                    .Take(PageSize),
                PagingInfo = new PagingInfo
                {
                    CurrentPage = roomPage,
                    ItemsPerPage = PageSize,
                    TotalItems = category == null
                        ? repository.Rooms.Count()
                        : repository.Rooms.Where(e => e.Category == category).Count()
                },
                CurrentCategory = category 
            });
    }
}