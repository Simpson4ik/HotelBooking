using Microsoft.AspNetCore.Mvc;
using HotelBooking.Data;
using Microsoft.AspNetCore.Authorization;

namespace HotelBooking.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BookingsController : ControllerBase
    {
        private readonly IHotelRepository _repository;

        public BookingsController(IHotelRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var bookings = _repository.Bookings.ToList();
            return Ok(bookings);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var booking = _repository.Bookings.FirstOrDefault(b => b.BookingID == id);

            if (booking == null)
            {
                return NotFound();
            }
            return Ok(booking);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Booking booking)
        {
            if (ModelState.IsValid)
            {
                _repository.CreateBooking(booking);
                return CreatedAtAction(nameof(GetById), new { id = booking.BookingID }, booking);
            }
            return BadRequest(ModelState);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Booking booking)
        {
            if (id != booking.BookingID)
            {
                return BadRequest("ID в URL не співпадає з ID у тілі запиту.");
            }

            if (ModelState.IsValid)
            {
                _repository.SaveBooking(booking);
                return NoContent();
            }
            return BadRequest(ModelState);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var booking = _repository.Bookings.FirstOrDefault(b => b.BookingID == id);

            if (booking == null)
            {
                return NotFound();
            }

            _repository.DeleteBooking(booking);
            return NoContent();
        }
    }
}