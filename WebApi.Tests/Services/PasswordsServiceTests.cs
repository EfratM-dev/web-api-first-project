using Services;

namespace WebApi.Tests.Services
{
    // PasswordsService has no dependencies, so these tests use the real zxcvbn library.
    public class PasswordsServiceTests
    {
        private const int RequiredPasswordStrength = 3;

        private readonly PasswordsService _service = new();

        [Theory]
        [InlineData("123")]
        [InlineData("password")]
        [InlineData("qwerty123")]
        public void Post_WeakPassword_ReturnsScoreBelowRequiredStrength(string password)
        {
            int score = _service.Post(password);

            Assert.True(score < RequiredPasswordStrength, $"Expected a score below {RequiredPasswordStrength} but got {score}.");
        }

        [Theory]
        [InlineData("kT9#vQ!2mZ$pL7&wXr")]
        [InlineData("correct-horse-battery-staple-violin")]
        public void Post_StrongPassword_ReturnsScoreAtLeastRequiredStrength(string password)
        {
            int score = _service.Post(password);

            Assert.True(score >= RequiredPasswordStrength, $"Expected a score of at least {RequiredPasswordStrength} but got {score}.");
        }

        [Theory]
        [InlineData("a")]
        [InlineData("kT9#vQ!2mZ$pL7&wXr")]
        public void Post_AnyPassword_ReturnsScoreBetweenZeroAndFour(string password)
        {
            int score = _service.Post(password);

            Assert.InRange(score, 0, 4);
        }

        [Fact]
        public void Post_EmptyPassword_ReturnsWeakestScore()
        {
            int score = _service.Post("");

            Assert.Equal(0, score);
        }
    }
}
