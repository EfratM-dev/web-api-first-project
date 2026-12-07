using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using Services;
using WebApi.Controllers;

namespace WebApi.Tests.Controllers
{
    public class PasswordsControllerTests
    {
        private readonly Mock<IPasswordsService> _passwordsServiceMock = new();
        private readonly PasswordsController _controller;

        public PasswordsControllerTests()
        {
            IConfiguration configuration = new ConfigurationBuilder().Build();
            _controller = new PasswordsController(_passwordsServiceMock.Object, configuration);
        }

        // ---------- POST api/Passwords ----------

        [Theory]
        [InlineData("123", 0)]
        [InlineData("password1", 2)]
        [InlineData("Str0ng!Passw0rd#2026", 4)]
        public void Post_ReturnsOkWithScoreFromService(string password, int expectedScore)
        {
            _passwordsServiceMock.Setup(p => p.Post(password)).Returns(expectedScore);

            ActionResult<int> result = _controller.Post(password);

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(expectedScore, ok.Value);
        }

        [Fact]
        public void Post_PassesPasswordToService()
        {
            const string password = "MyPassword";

            _controller.Post(password);

            _passwordsServiceMock.Verify(p => p.Post(password), Times.Once);
        }
    }
}
