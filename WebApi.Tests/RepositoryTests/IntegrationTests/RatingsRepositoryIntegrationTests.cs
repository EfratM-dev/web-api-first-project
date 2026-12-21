using Entities;
using Microsoft.EntityFrameworkCore;
using Repository;

namespace WebApi.Tests.RepositoryTests.IntegrationTests
{
    [Collection(TestCollection.Name)]
    [Trait("Category", "Integration")]
    public class RatingsRepositoryIntegrationTests : IAsyncLifetime
    {
        private const int PathMaxLength = 50;

        private readonly TestFixture _fixture;
        private storeDBContext _dbContext = null!;
        private RatingsRepository _ratingsRepository = null!;

        public RatingsRepositoryIntegrationTests(TestFixture fixture)
        {
            _fixture = fixture;
        }

        public async Task InitializeAsync()
        {
            _dbContext = await _fixture.CreateTestDbContextInTransactionAsync();
            _ratingsRepository = new RatingsRepository(_dbContext);
        }

        public async Task DisposeAsync() => await _dbContext.DisposeAsync();

        // Insert

        [Fact]
        public async Task Insert_ValidRating_SavesRatingToDatabase()
        {
            // Arrange
            var rating = TestFixture.CreateRating();

            // Act
            await _ratingsRepository.Insert(rating);

            // Assert
            _dbContext.ChangeTracker.Clear();
            var savedRating = await _dbContext.Set<Rating>().SingleAsync();
            Assert.True(savedRating.Id > 0);
            Assert.Equal(rating.Host, savedRating.Host);
            Assert.Equal(rating.Method, savedRating.Method.Trim());   // the column is fixed-length, so SQL Server pads it with spaces
            Assert.Equal(rating.Path, savedRating.Path);
            Assert.Equal(rating.Referer, savedRating.Referer);
            Assert.Equal(rating.UserAgent, savedRating.UserAgent);
            Assert.Equal(rating.RecordDate, savedRating.RecordDate);
        }

        [Fact]
        public async Task Insert_PathLongerThanColumn_ThrowsDbUpdateException()
        {
            // Arrange
            var rating = TestFixture.CreateRating(path: "/api/" + new string('a', PathMaxLength));

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => _ratingsRepository.Insert(rating));
        }
    }
}
