using Microsoft.AspNetCore.Mvc;
using Services;
using Entities;
using DTOs;
using AutoMapper;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class UsersController : ControllerBase
    {
        private IUsersService usersService;
        IConfiguration configuration;
        ILogger<UsersController> logger;
        IPasswordsService passwordsService;
        IMapper mapper;
        public UsersController(IUsersService usersService, IConfiguration configuration, ILogger<UsersController> logger, IMapper mapper, IPasswordsService passwordsService)
        {
            this.usersService = usersService;
            this.configuration = configuration;
            this.logger = logger;
            this.passwordsService = passwordsService;
            this.mapper = mapper;
        }

        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ToUserDTO>> Get(int id)
        {
            User user = await usersService.GetById(id);
            if (user != null)
            {
                return Ok(mapper.Map<ToUserDTO>(user));
            }
            return NoContent();
            
        }
        
        // POST api/<UsersController>
        [HttpPost]
        public async Task<ActionResult<ToUserDTO>> Post([FromBody] FromUserDTO userDTO)
        {
            int passwordStrength = passwordsService.Post(userDTO.Password);

            if (passwordStrength < int.Parse(configuration["passwordStrength"]))
            {
                return BadRequest("not a strong password");
            }
            try
            {
                User user = mapper.Map<User>(userDTO);
                user = await usersService.Post(mapper.Map<User>(user));
                return CreatedAtAction(nameof(Get), new { Id = user.Id }, mapper.Map<ToUserDTO>(user));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost("login")]
        public async Task<ActionResult<ToUserDTO>> Login([FromBody] LoginUserDTO loginUserDTO)
        {
           User user = await usersService.Login(mapper.Map<LoginUser>(loginUserDTO));
           if (user != null)
           {
               logger.LogInformation($"User {user.Id} logged in successfully");
               return Ok(mapper.Map<ToUserDTO>(user));
           } 
           return NoContent();
        }



        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] FromUserDTO userDTO)
        {

            int passwordStrength = passwordsService.Post(userDTO.Password);

            if (passwordStrength < int.Parse(configuration["passwordStrength"]))
            {
                return BadRequest("not a strong password");
            }
            try
            {
                User userToUpdate = mapper.Map<User>(userDTO);
                await usersService.Put(id, userToUpdate);
                return Ok();
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

    }
}
