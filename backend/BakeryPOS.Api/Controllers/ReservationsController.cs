using BakeryPOS.Api.Models;
using BakeryPOS.Api.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BakeryPOS.Api.Controllers
{
    [ApiController]
    [Route("api/reservations")]
    public class ReservationsController : ControllerBase
    {
        private readonly IReservationRepository _reservationRepository;
        public ReservationsController(IReservationRepository reservationRepository)
        {
            _reservationRepository = reservationRepository;
        }

        // GET: /api/reservations
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll()
        {
            var reservations = await _reservationRepository.GetAllAsync();
            return Ok(reservations);
        }

        // GET: /api/reservations/{id}
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> Get(int id)
        {
            var reservation = await _reservationRepository.GetByIdAsync(id);
            if (reservation == null) return NotFound();
            return Ok(reservation);
        }

        // POST: /api/reservations
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] Reservation reservation)
        {
            await _reservationRepository.AddAsync(reservation);
            return Ok(reservation);
        }

        // PUT: /api/reservations/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] Reservation reservation)
        {
            reservation.Id = id;
            await _reservationRepository.UpdateAsync(reservation);
            return Ok(reservation);
        }

        // DELETE: /api/reservations/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await _reservationRepository.DeleteAsync(id);
            return Ok();
        }
    }
}
