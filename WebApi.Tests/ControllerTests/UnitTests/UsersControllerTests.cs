using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Services;
using WebApi.Controllers;

namespace WebApi.Tests.ControllerTests.UnitTests
{
    [Collection(TestCollection.Name)]
    public class UsersControllerTests
    {
        private const string WeakPasswordMessage = "not a strong password";
        private const string EmailExistsMessage = "Email already exist";

        private readonly TestFixture _fixture;
        private readonly Mock<IUsersService> _mockUsersService;
        private readonly Mock<IPasswordsService> _mockPasswordsService;
        private readonly Mock<IMapper> _mockMapper;
        private readonly UsersController _usersController;

        public UsersControllerTests(TestFixture fixture)
        {
            _fixture = fixture;
            _mockUsersService = fixture.CreateMockUsersService();
            _mockPasswordsService = TestFixture.CreateMockPasswordsService();
            _mockMapper = new Mock<IMapper>();
            _usersController = new UsersController(
                _mockUsersService.Object,
                TestFixture.CreateConfiguration(),
                NullLogger<UsersController>.Instance,
                _mockMapper.Object,
                _mockPasswordsService.Object);
        }

        // Sets up the two mappings Post and Put use: request DTO -> User, and User -> User.
        private User SetupMapFromUserDto(FromUserDTO fromUserDto)
        {
            var user = TestFixture.CreateUser(email: fromUserDto.Email, password: fromUserDto.Password);
            _mockMapper.Setup(mapper => mapper.Map<User>(fromUserDto)).Returns(user);
            _mockMapper.Setup(mapper => mapper.Map<User>(user)).Returns(user);
            return user;
        }

        private ToUserDTO SetupMapToUserDto(User user)
        {
            var toUserDto = TestFixture.ToUserDto(user);
            _mockMapper.Setup(mapper => mapper.Map<ToUserDTO>(user)).Returns(toUserDto);
            return toUserDto;
        }

        // Get

        [Fact]
        public async Task Get_ExistingId_ReturnsOkWithUser()
        {
            // Arrange
            var expectedDto = SetupMapToUserDto(_fixture.Miriam);

            // Act
            var result = await _usersController.Get(_fixture.Miriam.Id);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(expectedDto, okResult.Value);
        }

        [Fact]
        public async Task Get_NonExistingId_ReturnsNoContent()
        {
            // Act
            var result = await _usersController.Get(TestFixture.NonExistingId);

            // Assert
            Assert.IsType<NoContentResult>(result.Result);
        }

        // Post

        [Fact]
        public async Task Post_ValidUser_ReturnsCreatedAtGet()
        {
            // Arrange
            var fromUserDto = TestFixture.CreateFromUserDto();
            var user = SetupMapFromUserDto(fromUserDto);
            var expectedDto = SetupMapToUserDto(user);

            // Act
            var result = await _usersController.Post(fromUserDto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(UsersController.Get), createdResult.ActionName);
            Assert.Equal(expectedDto, createdResult.Value);
            _mockUsersService.Verify(service => service.Post(user), Times.Once);
        }

        [Fact]
        public async Task Post_WeakPassword_ReturnsBadRequestAndDoesNotSave()
        {
            // Arrange
            var fromUserDto = TestFixture.CreateFromUserDto(password: TestFixture.WeakPassword);

            // Act
            var result = await _usersController.Post(fromUserDto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal(WeakPasswordMessage, badRequestResult.Value);
            _mockUsersService.Verify(service => service.Post(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task Post_EmailAlreadyExists_ReturnsBadRequestWithMessage()
        {
            // Arrange
            var fromUserDto = TestFixture.CreateFromUserDto(email: _fixture.Miriam.Email);
            var user = SetupMapFromUserDto(fromUserDto);
            _mockUsersService.Setup(service => service.Post(user)).ThrowsAsync(new Exception(EmailExistsMessage));

            // Act
            var result = await _usersController.Post(fromUserDto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal(EmailExistsMessage, badRequestResult.Value);
        }

        // Login

        [Fact]
        public async Task Login_ValidCredentials_ReturnsOkWithUser()
        {
            // Arrange
            var loginUserDto = new LoginUserDTO(_fixture.Sara.Email, _fixture.Sara.Password);
            var loginUser = new LoginUser { Email = loginUserDto.Email, Password = loginUserDto.Password };
            _mockMapper.Setup(mapper => mapper.Map<LoginUser>(loginUserDto)).Returns(loginUser);
            var expectedDto = SetupMapToUserDto(_fixture.Sara);

            // Act
            var result = await _usersController.Login(loginUserDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(expectedDto, okResult.Value);
        }

        [Fact]
        public async Task Login_WrongPassword_ReturnsNoContent()
        {
            // Arrange
            var loginUserDto = new LoginUserDTO(_fixture.Sara.Email, "wrongPassword");
            var loginUser = new LoginUser { Email = loginUserDto.Email, Password = loginUserDto.Password };
            _mockMapper.Setup(mapper => mapper.Map<LoginUser>(loginUserDto)).Returns(loginUser);

            // Act
            var result = await _usersController.Login(loginUserDto);

            // Assert
            Assert.IsType<NoContentResult>(result.Result);
        }

        // Put

        [Fact]
        public async Task Put_ValidUser_ReturnsOkAndUpdates()
        {
            // Arrange
            var fromUserDto = TestFixture.CreateFromUserDto(email: "updated@example.com");
            var user = SetupMapFromUserDto(fromUserDto);

            // Act
            var result = await _usersController.Put(_fixture.Miriam.Id, fromUserDto);

            // Assert
            Assert.IsType<OkResult>(result);
            _mockUsersService.Verify(service => service.Put(_fixture.Miriam.Id, user), Times.Once);
        }

        [Fact]
        public async Task Put_WeakPassword_ReturnsBadRequestAndDoesNotUpdate()
        {
            // Arrange
            var fromUserDto = TestFixture.CreateFromUserDto(password: TestFixture.WeakPassword);

            // Act
            var result = await _usersController.Put(_fixture.Miriam.Id, fromUserDto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(WeakPasswordMessage, badRequestResult.Value);
            _mockUsersService.Verify(service => service.Put(It.IsAny<int>(), It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task Put_EmailUsedByAnotherUser_ReturnsBadRequestWithMessage()
        {
            // Arrange
            var fromUserDto = TestFixture.CreateFromUserDto(email: _fixture.Sara.Email);
            var user = SetupMapFromUserDto(fromUserDto);
            _mockUsersService
                .Setup(service => service.Put(_fixture.Miriam.Id, user))
                .ThrowsAsync(new Exception(EmailExistsMessage));

            // Act
            var result = await _usersController.Put(_fixture.Miriam.Id, fromUserDto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(EmailExistsMessage, badRequestResult.Value);
        }
    }
}
