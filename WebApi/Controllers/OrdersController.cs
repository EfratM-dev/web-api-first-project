using AutoMapper;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Services;
using DTOs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        IOrdersService ordersService;
        IProductsService productsService;
        IMapper mapper;
        public OrdersController(IOrdersService ordersService, IProductsService productsService,IMapper mapper)
        {
            this.ordersService = ordersService;
            this.productsService = productsService;
            this.mapper = mapper;
        }

        // GET api/<OrdersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ToOrderDTO>> Get(int id)
        {
            Order order = await ordersService.GetById(id);
            if (order != null)
            {
                return Ok(mapper.Map<ToOrderDTO>(order));
            }
            return NoContent();
        }

        // POST api/<OrdersController>
        [HttpPost]
        public async Task<ActionResult<ToOrderDTO>> Post([FromBody] FromOrderDTO orderDTO)
        {
            //decimal orderSum = 0;

            //foreach (OrderItem orderItem in order.OrderItems)
            //{
            //    orderSum += orderItem.Quantity * (await productsService.GetById(orderItem.ProductId)).Price;
            //}
            //order.OrderSum = orderSum;
            Order order = await ordersService.Post(mapper.Map<Order>(orderDTO));
            Order fullOrder = await ordersService.GetById(order.Id);
            return CreatedAtAction(nameof(Get), new { Id = fullOrder.Id }, mapper.Map<ToOrderDTO>(fullOrder));
        }

    }
}
