using Microsoft.AspNetCore.Mvc;
using Services;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PasswordsController : ControllerBase
    {
        IPasswordsService passwordsService;
        IConfiguration configuration;
        public PasswordsController(IPasswordsService passwordsService, IConfiguration configuration)
        {
            this.passwordsService = passwordsService;
            this.configuration = configuration;
        }

        // POST api/<PasswordController>
        [HttpPost]
        public ActionResult<int> Post([FromBody] string password)
        {
            return Ok(passwordsService.Post(password));        
        }
    }
}
