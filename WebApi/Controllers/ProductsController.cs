using Microsoft.AspNetCore.Mvc;
using Entities;
using Services;
using AutoMapper;
using DTOs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        // GET: api/<ProductsController>

        IProductsService productsService;
        IMapper mapper;
        public ProductsController(IProductsService productsService, IMapper mapper)
        {
            this.productsService = productsService;
            this.mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> Get(string? name, int? maxPrice, int? minPrice, string? desc, [FromQuery] int?[] categoryIds)
        {
            IEnumerable<Product> products = await productsService.Get(name, maxPrice, minPrice, desc, categoryIds);
            return products == null? NoContent(): Ok(mapper.Map<IEnumerable<ProductDTO>>(products));
        }

        // GET api/<ProductsController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDTO>> Get(int id)
        {
            Product product = await productsService.GetById(id);
            if (product != null)
            {
                return Ok(mapper.Map<ProductDTO>(product));
            }
            return NoContent();
        }
    }
}
