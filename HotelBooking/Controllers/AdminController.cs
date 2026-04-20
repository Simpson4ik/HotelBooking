using HotelBooking.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace HotelBooking.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private IHotelRepository repository;

        public AdminController(IHotelRepository repo)
        {
            repository = repo;
        }

        public IActionResult Index() => View(repository.Rooms.ToList());

        public IActionResult Details(int id)
        {
            var room = repository.Rooms.FirstOrDefault(r => r.RoomID == id);
            if (room == null) return NotFound();
            return View(room);
        }

        public IActionResult Create() => View("Edit", new Room());

        public IActionResult Edit(int id)
        {
            var room = repository.Rooms.FirstOrDefault(r => r.RoomID == id);
            if (room == null) return NotFound();
            return View(room);
        }

        [HttpPost]
        public IActionResult Edit(Room room)
        {
            if (ModelState.IsValid)
            {
                if (room.RoomID == 0)
                    repository.CreateRoom(room);
                else
                    repository.SaveRoom(room);

                TempData["message"] = $"Номер {room.Name} було успішно збережено.";
                return RedirectToAction("Index");
            }
            else
            {
                return View(room);
            }
        }

        public IActionResult Delete(int id)
        {
            var room = repository.Rooms.FirstOrDefault(r => r.RoomID == id);
            if (room == null) return NotFound();
            return View(room);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var room = repository.Rooms.FirstOrDefault(r => r.RoomID == id);
            if (room != null)
            {
                repository.DeleteRoom(room);
                TempData["message"] = $"Номер {room.Name} було видалено.";
            }
            return RedirectToAction("Index");
        }
    }
}