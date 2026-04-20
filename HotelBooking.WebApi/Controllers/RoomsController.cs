using Microsoft.AspNetCore.Mvc;
using HotelBooking.Data;

namespace HotelBooking.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomsController : ControllerBase
    {
        private readonly IHotelRepository _repository;

        public RoomsController(IHotelRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var rooms = _repository.Rooms.ToList();
            return Ok(rooms); 
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var room = _repository.Rooms.FirstOrDefault(r => r.RoomID == id);

            if (room == null)
            {
                return NotFound(); 
            }
            return Ok(room);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Room room)
        {
            if (ModelState.IsValid)
            {
                _repository.CreateRoom(room);
                return CreatedAtAction(nameof(GetById), new { id = room.RoomID }, room);
            }
            return BadRequest(ModelState); 
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Room room)
        {
            if (id != room.RoomID)
            {
                return BadRequest("ID в URL не співпадає з ID у тілі запиту.");
            }

            if (ModelState.IsValid)
            {
                _repository.SaveRoom(room);
                return NoContent(); 
            }
            return BadRequest(ModelState);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var room = _repository.Rooms.FirstOrDefault(r => r.RoomID == id);

            if (room == null)
            {
                return NotFound();
            }

            _repository.DeleteRoom(room);
            return NoContent(); 
        }
    }
}