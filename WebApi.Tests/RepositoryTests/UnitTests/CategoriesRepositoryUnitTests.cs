using Entities;
using Moq;
using Moq.EntityFrameworkCore;
using Repository;

namespace WebApi.Tests.RepositoryTests.UnitTests
{
    [Collection(TestCollection.Name)]
    public class CategoriesRepositoryUnitTests
    {
        private readonly TestFixture _fixture;
        private readonly Mock<storeDBContext> _mockContext;
        private readonly CategoriesRepository _categoriesRepository;

        public CategoriesRepositoryUnitTests(TestFixture fixture)
        {
            _fixture = fixture;
            _mockContext = fixture.CreateMockContext();
            _categoriesRepository = new CategoriesRepository(_mockContext.Object);
        }

        // Get

        [Fact]
        public async Task Get_CategoriesExist_ReturnsAllCategories()
        {
            // Act
            var result = await _categoriesRepository.Get();

            // Assert
            Assert.Equal(_fixture.Categories, result);
        }

        [Fact]
        public async Task Get_NoCategories_ReturnsEmpty()
        {
            // Arrange
            _mockContext.Setup(context => context.Categories).ReturnsDbSet(new List<Category>());

            // Act
            var result = await _categoriesRepository.Get();

            // Assert
            Assert.Empty(result);
        }
    }
}
