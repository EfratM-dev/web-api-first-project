using Entities;
using Moq;
using Repository;
using Services;

namespace WebApi.Tests.ServiceTests.UnitTests
{
    [Collection(TestCollection.Name)]
    public class RatingsServiceTests
    {
        private readonly Mock<IRatingsRepository> _mockRatingsRepository;
        private readonly RatingsService _ratingsService;

        public RatingsServiceTests()
        {
            _mockRatingsRepository = new Mock<IRatingsRepository>();
            _ratingsService = new RatingsService(_mockRatingsRepository.Object);
        }

        // Insert

        [Fact]
        public async Task Insert_ValidRating_PassesRatingToRepository()
        {
            // Arrange
            var rating = TestFixture.CreateRating();

            // Act
            await _ratingsService.Insert(rating);

            // Assert
            _mockRatingsRepository.Verify(repository => repository.Insert(rating), Times.Once);
        }

        [Fact]
        public async Task Insert_RepositoryThrows_PropagatesException()
        {
            // Arrange
            _mockRatingsRepository
                .Setup(repository => repository.Insert(It.IsAny<Rating>()))
                .ThrowsAsync(new InvalidOperationException("database is unavailable"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _ratingsService.Insert(TestFixture.CreateRating()));
            Assert.Equal("database is unavailable", exception.Message);
        }
    }
}
