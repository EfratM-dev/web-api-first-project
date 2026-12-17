using Services;

namespace WebApi.Tests.ServiceTests.UnitTests
{
    [Collection(TestCollection.Name)]
    public class PasswordsServiceTests
    {
        private const int WeakestScore = 0;
        private const int StrongestScore = 4;

        private readonly PasswordsService _passwordsService = new();

        // Strong passwords

        [Theory]
        [InlineData("kX9#qT2!vLm8@Zr5")]
        [InlineData("Purple-Elephant-Dances-42!")]
        [InlineData(TestFixture.StrongPassword)]
        public void Post_StrongPassword_ReturnsAtLeastRequiredStrength(string password)
        {
            // Act
            var score = _passwordsService.Post(password);

            // Assert
            Assert.InRange(score, TestFixture.RequiredPasswordStrength, StrongestScore);
        }

        // Weak passwords

        [Theory]
        [InlineData("123")]
        [InlineData("password")]
        [InlineData("qwerty")]
        [InlineData("aaaaaa")]
        [InlineData(TestFixture.WeakPassword)]
        public void Post_WeakPassword_ReturnsBelowRequiredStrength(string password)
        {
            // Act
            var score = _passwordsService.Post(password);

            // Assert
            Assert.InRange(score, WeakestScore, TestFixture.RequiredPasswordStrength - 1);
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void Post_EmptyPassword_ReturnsWeakestScore(string? password)
        {
            // Act
            var score = _passwordsService.Post(password!);

            // Assert
            Assert.Equal(WeakestScore, score);
        }
    }
}
