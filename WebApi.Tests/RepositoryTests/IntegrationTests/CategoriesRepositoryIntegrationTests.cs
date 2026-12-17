using Repository;

namespace WebApi.Tests.RepositoryTests.IntegrationTests
{
    [Collection(TestCollection.Name)]
    [Trait("Category", "Integration")]
    public class CategoriesRepositoryIntegrationTests : IAsyncLifetime
    {
        private readonly TestFixture _fixture;
        private storeDBContext _dbContext = null!;
        private CategoriesRepository _categoriesRepository = null!;

        public CategoriesRepositoryIntegrationTests(TestFixture fixture)
        {
            _fixture = fixture;
        }

        public async Task InitializeAsync()
        {
            _dbContext = await _fixture.CreateTestDbContextInTransactionAsync();
            _categoriesRepository = new CategoriesRepository(_dbContext);
        }

        public async Task DisposeAsync() => await _dbContext.DisposeAsync();

        // Get

        [Fact]
        public async Task Get_CategoriesExist_ReturnsAllCategories()
        {
            // Arrange
            var catalog = await TestFixture.SeedCatalogAsync(_dbContext);

            // Act
            var result = await _categoriesRepository.Get();

            // Assert
            Assert.Equal(
                catalog.Categories.Select(category => (category.Id, category.CategoryName)).OrderBy(category => category.Id),
                result.Select(category => (category.Id, category.CategoryName)).OrderBy(category => category.Id));
        }

        [Fact]
        public async Task Get_NoCategories_ReturnsEmpty()
        {
            // Act
            var result = await _categoriesRepository.Get();

            // Assert
            Assert.Empty(result);
        }
    }
}
