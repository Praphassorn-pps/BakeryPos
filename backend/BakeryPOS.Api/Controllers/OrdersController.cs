using BakeryPOS.Api.Models;
using BakeryPOS.Api.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BakeryPOS.Api.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderRepository _orderRepository;
        public OrdersController(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        // GET: /api/orders
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _orderRepository.GetAllAsync();
            return Ok(orders);
        }

        // GET: /api/orders/{id}
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> Get(int id)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null) return NotFound();
            return Ok(order);
        }

        // POST: /api/orders
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] Order order)
        {
            await _orderRepository.AddAsync(order);
            return Ok(order);
        }

        // PUT: /api/orders/{id}
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] Order order)
        {
            order.Id = id;
            await _orderRepository.UpdateAsync(order);
            return Ok(order);
        }

        // DELETE: /api/orders/{id}
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            await _orderRepository.DeleteAsync(id);
            return Ok();
        }
    }
}
