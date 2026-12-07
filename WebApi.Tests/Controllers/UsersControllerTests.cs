using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Services;
using WebApi.Controllers;

namespace WebApi.Tests.Controllers
{
    public class UsersControllerTests
    {
        private const int RequiredPasswordStrength = 3;
        private const int StrongPasswordScore = 3;
        private const string WeakPasswordMessage = "not a strong password";

        private readonly Mock<IUsersService> _usersServiceMock = new();
        private readonly Mock<IPasswordsService> _passwordsServiceMock = new();
        private readonly Mock<IMapper> _mapperMock = new();
        private readonly UsersController _controller;

        public UsersControllerTests()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["passwordStrength"] = RequiredPasswordStrength.ToString()
                })
                .Build();

            _controller = new UsersController(
                _usersServiceMock.Object,
                configuration,
                NullLogger<UsersController>.Instance,
                _mapperMock.Object,
                _passwordsServiceMock.Object);
        }

        // ---------- GET api/Users/{id} ----------

        [Fact]
        public async Task Get_UserFound_ReturnsOkWithMappedUser()
        {
            User user = CreateUser(id: 1);
            ToUserDTO expectedDto = CreateToUserDto(id: 1);
            _usersServiceMock.Setup(s => s.GetById(1)).ReturnsAsync(user);
            _mapperMock.Setup(m => m.Map<ToUserDTO>(user)).Returns(expectedDto);

            ActionResult<ToUserDTO> result = await _controller.Get(1);

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Same(expectedDto, ok.Value);
        }

        [Fact]
        public async Task Get_UserNotFound_ReturnsNoContent()
        {
            _usersServiceMock.Setup(s => s.GetById(99)).ReturnsAsync((User)null!);

            ActionResult<ToUserDTO> result = await _controller.Get(99);

            Assert.IsType<NoContentResult>(result.Result);
        }

        // ---------- POST api/Users ----------

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        public async Task Post_WeakPassword_ReturnsBadRequestAndDoesNotCreateUser(int passwordScore)
        {
            FromUserDTO userDto = CreateFromUserDto();
            _passwordsServiceMock.Setup(p => p.Post(userDto.Password)).Returns(passwordScore);

            ActionResult<ToUserDTO> result = await _controller.Post(userDto);

            BadRequestObjectResult badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal(WeakPasswordMessage, badRequest.Value);
            _usersServiceMock.Verify(s => s.Post(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task Post_StrongPassword_ReturnsCreatedAtGet()
        {
            FromUserDTO userDto = CreateFromUserDto();
            User savedUser = CreateUser(id: 7);
            ToUserDTO expectedDto = CreateToUserDto(id: 7);
            _passwordsServiceMock.Setup(p => p.Post(userDto.Password)).Returns(StrongPasswordScore);
            _mapperMock.Setup(m => m.Map<User>(It.IsAny<object>())).Returns(CreateUser(id: 0));
            _usersServiceMock.Setup(s => s.Post(It.IsAny<User>())).ReturnsAsync(savedUser);
            _mapperMock.Setup(m => m.Map<ToUserDTO>(savedUser)).Returns(expectedDto);

            ActionResult<ToUserDTO> result = await _controller.Post(userDto);

            CreatedAtActionResult created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(UsersController.Get), created.ActionName);
            Assert.Equal(7, created.RouteValues!["id"]);
            Assert.Same(expectedDto, created.Value);
        }

        [Fact]
        public async Task Post_ServiceThrows_ReturnsBadRequestWithMessage()
        {
            FromUserDTO userDto = CreateFromUserDto();
            _passwordsServiceMock.Setup(p => p.Post(userDto.Password)).Returns(StrongPasswordScore);
            _mapperMock.Setup(m => m.Map<User>(It.IsAny<object>())).Returns(CreateUser(id: 0));
            _usersServiceMock.Setup(s => s.Post(It.IsAny<User>()))
                .ThrowsAsync(new Exception("Email already exist"));

            ActionResult<ToUserDTO> result = await _controller.Post(userDto);

            BadRequestObjectResult badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal("Email already exist", badRequest.Value);
        }

        // ---------- POST api/Users/login ----------

        [Fact]
        public async Task Login_ValidCredentials_ReturnsOkWithMappedUser()
        {
            LoginUserDTO loginDto = new("efrat@test.com", "Str0ng!Passw0rd");
            LoginUser loginUser = new() { Email = loginDto.Email, Password = loginDto.Password };
            User user = CreateUser(id: 1);
            ToUserDTO expectedDto = CreateToUserDto(id: 1);
            _mapperMock.Setup(m => m.Map<LoginUser>(loginDto)).Returns(loginUser);
            _usersServiceMock.Setup(s => s.Login(loginUser)).ReturnsAsync(user);
            _mapperMock.Setup(m => m.Map<ToUserDTO>(user)).Returns(expectedDto);

            ActionResult<ToUserDTO> result = await _controller.Login(loginDto);

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Same(expectedDto, ok.Value);
        }

        [Fact]
        public async Task Login_InvalidCredentials_ReturnsNoContent()
        {
            LoginUserDTO loginDto = new("efrat@test.com", "wrong");
            _mapperMock.Setup(m => m.Map<LoginUser>(loginDto)).Returns(new LoginUser());
            _usersServiceMock.Setup(s => s.Login(It.IsAny<LoginUser>())).ReturnsAsync((User)null!);

            ActionResult<ToUserDTO> result = await _controller.Login(loginDto);

            Assert.IsType<NoContentResult>(result.Result);
        }

        // ---------- PUT api/Users/{id} ----------

        [Theory]
        [InlineData(0)]
        [InlineData(2)]
        public async Task Put_WeakPassword_ReturnsBadRequestAndDoesNotUpdate(int passwordScore)
        {
            FromUserDTO userDto = CreateFromUserDto();
            _passwordsServiceMock.Setup(p => p.Post(userDto.Password)).Returns(passwordScore);

            IActionResult result = await _controller.Put(1, userDto);

            BadRequestObjectResult badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(WeakPasswordMessage, badRequest.Value);
            _usersServiceMock.Verify(s => s.Put(It.IsAny<int>(), It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task Put_ValidUser_ReturnsOkAndUpdatesUserWithRouteId()
        {
            FromUserDTO userDto = CreateFromUserDto();
            User userToUpdate = CreateUser(id: 0);
            _passwordsServiceMock.Setup(p => p.Post(userDto.Password)).Returns(StrongPasswordScore);
            _mapperMock.Setup(m => m.Map<User>(userDto)).Returns(userToUpdate);

            IActionResult result = await _controller.Put(5, userDto);

            Assert.IsType<OkResult>(result);
            _usersServiceMock.Verify(s => s.Put(5, userToUpdate), Times.Once);
        }

        [Fact]
        public async Task Put_ServiceThrows_ReturnsBadRequestWithMessage()
        {
            FromUserDTO userDto = CreateFromUserDto();
            _passwordsServiceMock.Setup(p => p.Post(userDto.Password)).Returns(StrongPasswordScore);
            _mapperMock.Setup(m => m.Map<User>(userDto)).Returns(CreateUser(id: 0));
            _usersServiceMock.Setup(s => s.Put(5, It.IsAny<User>()))
                .ThrowsAsync(new Exception("Email already exist"));

            IActionResult result = await _controller.Put(5, userDto);

            BadRequestObjectResult badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Email already exist", badRequest.Value);
        }

        // ---------- Test data ----------

        private static FromUserDTO CreateFromUserDto() =>
            new("efrat@test.com", "Efrat", "Medan", "Str0ng!Passw0rd");

        private static User CreateUser(int id) =>
            new() { Id = id, Email = "efrat@test.com", FirstName = "Efrat", LastName = "Medan", Password = "Str0ng!Passw0rd" };

        private static ToUserDTO CreateToUserDto(int id) =>
            new(id, "efrat@test.com", "Efrat", "Medan");
    }
}
