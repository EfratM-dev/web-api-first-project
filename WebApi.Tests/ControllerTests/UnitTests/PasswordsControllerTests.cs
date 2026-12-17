using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using WebApi.Controllers;

namespace WebApi.Tests.ControllerTests.UnitTests
{
    [Collection(TestCollection.Name)]
    public class PasswordsControllerTests
    {
        private readonly Mock<IPasswordsService> _mockPasswordsService;
        private readonly PasswordsController _passwordsController;

        public PasswordsControllerTests()
        {
            _mockPasswordsService = TestFixture.CreateMockPasswordsService();
            _passwordsController = new PasswordsController(_mockPasswordsService.Object, TestFixture.CreateConfiguration());
        }

        // Post

        [Fact]
        public void Post_StrongPassword_ReturnsOkWithItsScore()
        {
            // Act
            var result = _passwordsController.Post(TestFixture.StrongPassword);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(TestFixture.RequiredPasswordStrength + 1, okResult.Value);
            _mockPasswordsService.Verify(service => service.Post(TestFixture.StrongPassword), Times.Once);
        }

        [Fact]
        public void Post_WeakPassword_ReturnsOkWithItsLowScore()
        {
            // Act: the controller only reports the score; rejecting weak passwords is up to the caller.
            var result = _passwordsController.Post(TestFixture.WeakPassword);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(TestFixture.RequiredPasswordStrength - 1, okResult.Value);
            _mockPasswordsService.Verify(service => service.Post(TestFixture.WeakPassword), Times.Once);
        }

        [Fact]
        public void Post_EmptyPassword_ReturnsOkWithWeakestScore()
        {
            // Arrange
            _mockPasswordsService.Setup(service => service.Post(string.Empty)).Returns(0);

            // Act
            var result = _passwordsController.Post(string.Empty);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(0, okResult.Value);
        }
    }
}
