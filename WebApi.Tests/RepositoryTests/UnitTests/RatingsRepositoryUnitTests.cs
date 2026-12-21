using Microsoft.EntityFrameworkCore;
using Moq;
using Repository;

namespace WebApi.Tests.RepositoryTests.UnitTests
{
    [Collection(TestCollection.Name)]
    public class RatingsRepositoryUnitTests
    {
        private readonly Mock<storeDBContext> _mockContext;
        private readonly RatingsRepository _ratingsRepository;

        public RatingsRepositoryUnitTests(TestFixture fixture)
        {
            _mockContext = fixture.CreateMockContext();
            _ratingsRepository = new RatingsRepository(_mockContext.Object);
        }

        // Insert

        [Fact]
        public async Task Insert_ValidRating_AddsRatingAndSavesChanges()
        {
            // Arrange
            var rating = TestFixture.CreateRating();

            // Act
            await _ratingsRepository.Insert(rating);

            // Assert
            _mockContext.Verify(context => context.AddAsync(rating, It.IsAny<CancellationToken>()), Times.Once);
            _mockContext.Verify(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Insert_SaveChangesFails_ThrowsDbUpdateException()
        {
            // Arrange
            _mockContext
                .Setup(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new DbUpdateException("save failed"));

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => _ratingsRepository.Insert(TestFixture.CreateRating()));
        }
    }
}
