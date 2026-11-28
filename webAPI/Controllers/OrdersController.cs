using AutoMapper;
using DTO;
using Entity;
using MailKit.Search;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;
using Service;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace webAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrdersService orderService;
        private readonly IMapper mapper;
        public OrdersController(IOrdersService orderService,IMapper mapper)
        {
            this.orderService = orderService;
            this.mapper = mapper;
        }
        // GET: api/<OrdersController>
        [HttpGet]
        public async Task<IEnumerable<OrderDTOGet>> Get()
        {
            IEnumerable < Order > orders= await orderService.GetAllOrders();
            IEnumerable<OrderDTOGet> ordersdto = mapper.Map<IEnumerable<OrderDTOGet>>(orders);
            return ordersdto;
        }

        // GET api/<OrdersController>/5
        [HttpGet("{id}")]
        public async Task<OrderDTOGet> Get(int id)
        {
            Order order=await orderService.GetOrderById(id);
            OrderDTOGet ordersdto = mapper.Map<OrderDTOGet>(order);
            return ordersdto;
        }

        // POST api/<OrdersController>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] OrderDTOGet orderdto)
        {
            Order order = mapper.Map<Order>(orderdto);
            var createdOrder = await orderService.AddOrder(order);
            return CreatedAtAction(nameof(Get), new { id = createdOrder.Id }, createdOrder);
        }

        // PUT api/<OrdersController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<OrdersController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
