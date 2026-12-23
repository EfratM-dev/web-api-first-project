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
        IMapper mapper;
        public OrdersController(IOrdersService ordersService,IMapper mapper)
        {
            this.ordersService = ordersService;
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
            
                Order order = mapper.Map<Order>(orderDTO);
                if(await ordersService.IsValidateOrderSum(order))
                {
                    order = await ordersService.Post(order);
                    return CreatedAtAction(nameof(Get), new { Id = order.Id }, mapper.Map<ToOrderDTO>(order));
                }
                
                return BadRequest("The order sum does not match to the data. try ordering again.");
                
           
          
        }

    }
}
