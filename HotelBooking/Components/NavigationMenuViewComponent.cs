using Microsoft.AspNetCore.Mvc;
using HotelBooking.Models;
using System.Linq;

namespace HotelBooking.Components
{
    public class NavigationMenuViewComponent : ViewComponent
    {
        private IHotelRepository repository;

        public NavigationMenuViewComponent(IHotelRepository repo)
        {
            repository = repo;
        }

        public IViewComponentResult Invoke()
        {
            ViewBag.SelectedCategory = RouteData?.Values["category"];
            var categories = repository.Rooms
                .Select(x => x.Category)
                .Distinct()
                .OrderBy(x => x);

            return View(categories);
        }
    }
}